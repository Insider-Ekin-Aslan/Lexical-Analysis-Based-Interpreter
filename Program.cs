using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace LexicalAnalysisBasedInterpreter
{
    class Solution
    {
        class Variable
        {
            public string variableName;
            public int value;

            public Variable(string variableName, int value)
            {
                this.variableName = variableName;
                this.value = value;
            }
        }
        class Storage
        {
            List<Variable> storage;

            public Storage()
            {
                storage = new List<Variable>();
            }

            public bool create(string variableName)
            {
                foreach(Variable v in storage)
                {
                    if (v.variableName == variableName) return false;
                }

                storage.Add(new Variable(variableName, Int32.MinValue));
                return true;
            }

            public bool set(string variableName, int value)
            {
                foreach (Variable v in storage)
                {
                    if (v.variableName == variableName)
                    {
                        v.value = value;
                        return true;
                    }
                }

                return false;
            }

            public int get(string variableName)
            {
                foreach (Variable v in storage)
                {
                    if (v.variableName == variableName)
                    {
                        return v.value;
                    }
                }

                return Int32.MinValue;
            }
        }
        static string characters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.,[]{}“”:;/()*-_!?'^+%&=<>|~ \n";
        static string[] keywords = { "int", "move", "to", "loop", "times", "out", "newline", "add", "from", "sub" };
        static char[] numbers = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
        public static void Main(string[] args)
        {
            string command = Console.ReadLine();
            Console.WriteLine("--------------------------------------------------");

            //string[] lines = File.ReadAllLines(command.Split(' ')[1] + "." + command.Split(' ')[0]);
            string[] lines = File.ReadAllLines(command.Substring(5, command.Length - 5) + "." + command.Substring(0, 4));
            string input = "";
            foreach(string line in lines)
            {
                input += line + "\n";
            }
            string output = "";

            string token = "";
            bool charIgnored = false;
            bool stringOpened = false;
            bool charValid = true;
            foreach (char c in input)
            {
                charValid = false;
                foreach (char character in characters)
                {
                    if (c == character) charValid = true;
                }

                if (!charValid)
                {
                    charIgnored = false;
                    stringOpened = false;
                    break;
                }

                if (c == '}' && charIgnored) charIgnored = false;

                if (!charIgnored)
                {
                    if (c == '“' || c == '”')
                    {
                        stringOpened = c == '“';
                        token += c;
                    }
                    else if (c == '{' && !stringOpened) charIgnored = true;
                    else if ((c == ' ' || c == '.' || c == ',' || c == '[' || c == ']') && !stringOpened)
                    {
                        if (c == '[') output += "OpenBlock\n";

                        if (token.Length != 0)
                        {
                            bool isNumber = true;
                            bool isKeyword = false;

                            foreach (string keyword in keywords)
                            {
                                if (token == keyword)
                                {
                                    isKeyword = true;
                                    break;
                                }
                            }

                            string numberCheck;
                            if (token[0] == '-') numberCheck = token.Substring(1);
                            else numberCheck = token;
                            foreach (char t in numberCheck)
                            {
                                bool isDigit = false;
                                foreach (char n in numbers)
                                {
                                    if (t == n) isDigit = true;
                                }

                                if (!isDigit) isNumber = false;
                            }

                            if (token[token.Length - 1] == '”') output += "StringConstant ";
                            else if (isNumber) output += "IntConstant ";
                            else if (isKeyword) output += "Keyword ";
                            else output += "Identifier ";

                            output += token + "\n";
                        }
                        
                        if (c == ']') output += "CloseBlock\n";
                        if (c == '.') output += "EndOfLine\n";
                        else if (c == ',') output += "Seperator\n";

                        token = "";
                    }
                    else if(c != '\n' && c != '}') token += c;
                }
            }

            if (charIgnored || stringOpened)
            {
                output += ">>>>- ERROR! Comment or string didn't terminated. (Output may look corrupted.) -<<<<";
                Console.WriteLine(">>>>- ERROR! Comment or string didn't terminated. (Output may look corrupted.) -<<<<");
            }
            else if (!charValid)
            {
                output += ">>>>- ERROR! Unrecognized character is detected. (Output may look corrupted.) -<<<<";
                Console.WriteLine(">>>>- ERROR! Unrecognized character is detected. (Output may look corrupted.) -<<<<");
            }
            else output = output.Remove(output.Length - 1);

            FileStream file = File.Create(command.Substring(5, command.Length - 5) + ".lex");
            Byte[] bytes = new UTF8Encoding(true).GetBytes(output);
            file.Write(bytes, 0, bytes.Length);
            file.Close();


            Storage storage = new Storage();

            int executionType = -1;
            int phase = 0;
            int value = Int32.MinValue;
            bool seperated = true;
            int loop = -1;
            int loopIndex = -1;

            string[] words = output.Split('\n');

            for (int i = 0; i < words.Length; i++)
            {
                // Console.WriteLine("EXCT/PHA: " + executionType + "/" + phase + " - WORD: " + words[i]);

                string word = words[i];
                string first = word.Split(' ')[0];

                if (word == "CloseBlock")
                {
                    if (--loop == 0)
                    {
                        continue;
                    }
                    else
                    {
                        i = loopIndex;
                    }
                }

                if (first == "Keyword" && executionType == -1) // Initializing Execution
                {
                    string second = word.Split(' ')[1];

                    if (second == "int")
                    {
                        executionType = 0;
                    }
                    else if (second == "move")
                    {
                        executionType = 1;
                    }
                    else if (second == "add")
                    {
                        executionType = 2;
                    }
                    else if (second == "sub")
                    {
                        executionType = 3;
                    }
                    else if (second == "out")
                    {
                        executionType = 4;
                    }
                    else if (second == "loop")
                    {
                        executionType = 5;
                    }
                    else
                    {
                        Console.WriteLine(">>>>- RUNTIME ERROR! (SYNTAX) Code could not executed. -<<<<");
                        break;
                    }
                }
                else if (executionType == 0) // DECL
                {
                    if (phase == 0)
                    {
                        if (first == "Identifier")
                        {
                            if (!storage.create(word.Split(' ')[1]))
                            {
                                Console.WriteLine(">>>>- RUNTIME ERROR! Variable name exists. -<<<<");
                                break;
                            }
                        }
                        else
                        {
                            Console.WriteLine(">>>>- RUNTIME ERROR! Could not find variable name. -<<<<");
                            break;
                        }

                        phase++;
                    }
                    else if (phase == 1)
                    {
                        if (first == "EndOfLine")
                        {
                            executionType = -1;
                            phase = 0;
                            value = Int32.MinValue;
                        }
                        else
                        {
                            Console.WriteLine(">>>>- RUNTIME ERROR! Could not find end of line. -<<<<");
                            break;
                        }
                    }
                }
                else if (executionType == 1) // ASSI
                {
                    if (phase == 0)
                    {
                        if (first == "Identifier")
                        {
                            value = storage.get(word.Split(' ')[1]);
                        }
                        else if (first == "IntConstant")
                        {
                            value = Int32.Parse(word.Split(' ')[1]);
                        }

                        if (value == Int32.MinValue)
                        {
                            Console.WriteLine(">>>>- RUNTIME ERROR! Could not find integer value. -<<<<");
                            break;
                        }

                        phase++;
                    }
                    else if (phase == 1)
                    {
                        if (word != "Keyword to")
                        {
                            Console.WriteLine(">>>>- RUNTIME ERROR! (SYNTAX) Could not find keyword 'to'. -<<<<");
                            break;
                        }

                        phase++;
                    }
                    else if (phase == 2)
                    {
                        if (first == "Identifier")
                        {
                            if (!storage.set(word.Split(' ')[1], value))
                            {
                                Console.WriteLine(">>>>- RUNTIME ERROR! Could not find variable name. -<<<<");
                                break;
                            }
                        }

                        phase++;
                    }
                    else if (phase == 3)
                    {
                        if (first == "EndOfLine")
                        {
                            executionType = -1;
                            phase = 0;
                            value = Int32.MinValue;
                        }
                        else
                        {
                            Console.WriteLine(">>>>- RUNTIME ERROR! Could not find end of line. -<<<<");
                            break;
                        }
                    }
                }
                else if (executionType == 2) // ADD
                {
                    if (phase == 0)
                    {
                        if (first == "Identifier")
                        {
                            value = storage.get(word.Split(' ')[1]);
                        }
                        else if (first == "IntConstant")
                        {
                            value = Int32.Parse(word.Split(' ')[1]);
                        }

                        if (value == Int32.MinValue)
                        {
                            Console.WriteLine(">>>>- RUNTIME ERROR! Could not find integer value. -<<<<");
                            break;
                        }

                        phase++;
                    }
                    else if (phase == 1)
                    {
                        if (word != "Keyword to")
                        {
                            Console.WriteLine(">>>>- RUNTIME ERROR! (SYNTAX) Could not find keyword 'to'. -<<<<");
                            break;
                        }

                        phase++;
                    }
                    else if (phase == 2)
                    {
                        if (first == "Identifier")
                        {
                            int storageValue = storage.get(word.Split(' ')[1]);
                            if (storageValue == Int32.MinValue)
                            {
                                Console.WriteLine(">>>>- RUNTIME ERROR! Variable did not declared or assigned value into it. -<<<<");
                                break;
                            }

                            if (!storage.set(word.Split(' ')[1], storageValue + value))
                            {
                                Console.WriteLine(">>>>- RUNTIME ERROR! Could not find variable name. -<<<<");
                                break;
                            }
                        }

                        phase++;
                    }
                    else if (phase == 3)
                    {
                        if (first == "EndOfLine")
                        {
                            executionType = -1;
                            phase = 0;
                            value = Int32.MinValue;
                        }
                        else
                        {
                            Console.WriteLine(">>>>- RUNTIME ERROR! Could not find end of line. -<<<<");
                            break;
                        }
                    }
                }
                else if (executionType == 3) // SUBT
                {
                    if (phase == 0)
                    {
                        if (first == "Identifier")
                        {
                            value = storage.get(word.Split(' ')[1]);
                        }
                        else if (first == "IntConstant")
                        {
                            value = Int32.Parse(word.Split(' ')[1]);
                        }

                        if (value == Int32.MinValue)
                        {
                            Console.WriteLine(">>>>- RUNTIME ERROR! Could not find integer value. -<<<<");
                            break;
                        }

                        phase++;
                    }
                    else if (phase == 1)
                    {
                        if (word != "Keyword from")
                        {
                            Console.WriteLine(">>>>- RUNTIME ERROR! (SYNTAX) Could not find keyword 'from'. -<<<<");
                            break;
                        }

                        phase++;
                    }
                    else if (phase == 2)
                    {
                        if (first == "Identifier")
                        {
                            int storageValue = storage.get(word.Split(' ')[1]);
                            if (storageValue == Int32.MinValue)
                            {
                                Console.WriteLine(">>>>- RUNTIME ERROR! Variable did not declared or assigned value into it. -<<<<");
                                break;
                            }

                            if (!storage.set(word.Split(' ')[1], storageValue - value))
                            {
                                Console.WriteLine(">>>>- RUNTIME ERROR! Could not find variable name. -<<<<");
                                break;
                            }
                        }

                        phase++;
                    }
                    else if (phase == 3)
                    {
                        if (first == "EndOfLine")
                        {
                            executionType = -1;
                            phase = 0;
                            value = Int32.MinValue;
                        }
                        else
                        {
                            Console.WriteLine(">>>>- RUNTIME ERROR! Could not find end of line. -<<<<");
                            break;
                        }
                    }
                }
                else if (executionType == 4) // OUTP
                {
                    if (seperated)
                    {
                        if (first == "StringConstant")
                        {
                            Console.Write(word.Substring(16, word.Length - 17));
                        }
                        else if (word == "Keyword newline")
                        {
                            Console.WriteLine();
                        }
                        else if (first == "Identifier")
                        {
                            value = storage.get(word.Split(' ')[1]);

                            if (value == Int32.MinValue)
                            {
                                Console.WriteLine(">>>>- RUNTIME ERROR! Could not find integer value. -<<<<");
                                break;
                            }
                            else
                            {
                                Console.Write(value);
                            }
                        }
                        else if (first == "IntConstant")
                        {
                            value = Int32.Parse(word.Split(' ')[1]);

                            if (value == Int32.MinValue)
                            {
                                Console.WriteLine(">>>>- RUNTIME ERROR! Could not find integer value. -<<<<");
                                break;
                            }
                            else
                            {
                                Console.WriteLine(value);
                            }
                        }
                        else
                        {
                            Console.WriteLine(">>>>- RUNTIME ERROR! Unexpected argument in output. -<<<<");
                            break;
                        }

                        seperated = false;
                    }
                    else if (word == "Seperator")
                    {
                        seperated = true;
                    }
                    else if (first == "EndOfLine")
                    {
                        executionType = -1;
                        phase = 0;
                        value = Int32.MinValue;
                        seperated = true;
                    }
                    else
                    {
                        Console.WriteLine(">>>>- RUNTIME ERROR! Missing argument in output list or could not find end of line.. -<<<<");
                        break;
                    }
                }
                else if (executionType == 5) // LOOP
                {
                    if (phase == 0)
                    {
                        if (first == "Identifier")
                        {
                            value = storage.get(word.Split(' ')[1]);
                        }
                        else if (first == "IntConstant")
                        {
                            value = Int32.Parse(word.Split(' ')[1]);
                        }

                        if (value == Int32.MinValue)
                        {
                            Console.WriteLine(">>>>- RUNTIME ERROR! Could not find integer value. -<<<<");
                            break;
                        }
                        else loop = value;

                        phase++;
                    }
                    else if (phase == 1)
                    {
                        if (word != "Keyword times")
                        {
                            Console.WriteLine(">>>>- RUNTIME ERROR! (SYNTAX) Could not find keyword 'times'. -<<<<");
                            break;
                        }

                        phase++;
                    }
                    else if (phase == 2)
                    {
                        if (word != "OpenBlock")
                        {
                            Console.WriteLine(">>>>- RUNTIME ERROR! (SYNTAX) Could not find open block. -<<<<");
                            break;
                        }

                        if (loop <= 0)
                        {
                            Console.WriteLine(">>>>- RUNTIME ERROR! Invalid loop number. -<<<<");
                            break;
                        }
                        else
                        {
                            loopIndex = i;

                            executionType = -1;
                            phase = 0;
                            value = Int32.MinValue;
                        }
                    }
                }
            }
            

            Console.ReadLine();
        }
    }
}