using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode
{
    public class TheBracketsCorrupt : IProblemSolver
    {
        private Stack<char> brackets;
        private List<string> corrupt;
        private string[] input;
        private Dictionary<char, uint> scoreTable;

        public TheBracketsCorrupt(string[] input)
        {
            this.input = input;
            brackets = new Stack<char>();
            corrupt = new List<string>();
            
            scoreTable = new Dictionary<char, uint>();
            scoreTable.Add(')', 3);
            scoreTable.Add(']', 57);
            scoreTable.Add('}', 1197);
            scoreTable.Add('>', 25137);
        }
        
        public string Execute()
        {
            ulong score = 0;
            for (int line = 0; line < input.Length; line++) {
                brackets.Clear();
                corrupt.Add("");
                for (int i = 0; i < input[line].Length; i++) {
                    if (IsOpen(input[line][i])) {
                        brackets.Push(input[line][i]);
                    }
                    else {
                        char lb = brackets.Pop();
                        if (isMatch(lb, input[line][i])) {
                            //remove, brackets match
                        }
                        else {
                            //mismatching bracket
                            score += scoreTable[input[line][i]]; 
                            corrupt[corrupt.Count - 1] += input[line][i];
                        }
                    }
                }
                //stack here is the list of incompletes
            }

            return $"mismatch score: {score}";
        }

        public bool isMatch(char a, char b)
        {
            switch (a) {
                case '(':
                    return b == ')';
                case '[':
                    return b == ']';
                case '{':
                    return b == '}';
                case '<':
                    return b == '>';
                default:
                    Console.WriteLine($"Error on {a} - {b}");
                    return false;
            }
        }
        
        public bool IsOpen(char c)
        {
            return (c == '(' || c == '[' || c == '{' || c == '<');
        }
    }
    
    public class TheBracketIncomplete : IProblemSolver
    {
        private Stack<char> brackets;
        private string[] input;
        private Dictionary<char, uint> scoreTable;
        private List<ulong> scores;

        public TheBracketIncomplete(string[] input)
        {
            this.input = input;
            brackets = new Stack<char>();
            scores = new List<ulong>();
            
            scoreTable = new Dictionary<char, uint>();
            scoreTable.Add('(', 1);
            scoreTable.Add('[', 2);
            scoreTable.Add('{', 3);
            scoreTable.Add('<', 4);
        }
        
        public string Execute()
        {
            ulong score;
            bool corrupt = false;
            for (int line = 0; line < input.Length; line++) {
                corrupt = false;
                score = 0;
                brackets.Clear();
                for (int i = 0; i < input[line].Length; i++) {
                    if (IsOpen(input[line][i])) {
                        brackets.Push(input[line][i]);
                    }
                    else {
                        char lb = brackets.Pop();
                        if (isMatch(lb, input[line][i])) {
                            //remove, brackets match
                        }
                        else {
                            //corrupt
                            corrupt = true;
                            break;
                        }
                    }
                }

                if (corrupt) {
                    continue;
                }
                //stack here is the list of incompletes
                int c = brackets.Count;
                for (int i = 0; i < c; i++) {
                    score *= 5;
                    score += scoreTable[brackets.Pop()];
                }
                scores.Add(score);
            }

            scores.Sort(BiggestOrder);

            int mid = (scores.Count / 2);
            return $"middle score: {scores[mid]}";
        }
        
        public static int BiggestOrder(ulong a, ulong b)
        {
            if (b > a) {
                return 1;
            }
            else if (a > b) {
                return -1;
            }
            else {
                return 0;
            }
        }

        public bool isMatch(char a, char b)
        {
            switch (a) {
                case '(':
                    return b == ')';
                case '[':
                    return b == ']';
                case '{':
                    return b == '}';
                case '<':
                    return b == '>';
                default:
                    Console.WriteLine($"Error on {a} - {b}");
                    return false;
            }
        }
        
        public bool IsOpen(char c)
        {
            return (c == '(' || c == '[' || c == '{' || c == '<');
        }
    }
}