using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text.RegularExpressions;

namespace AdventOfCode.Input
{
    public class Bingo : IProblemSolver
    {
        private ushort[] draws;
        private Board[] boards;
        private int n;
        private List<int> completedBoards;
        
        /// <param name="n">find the nth board that wins (1 = first).</param>
        public Bingo(string[] input, int n = 1)
        {
            this.n = n;
            completedBoards = new List<int>();
            string[] drawInput = input[0].Split(',');
            draws = new ushort[drawInput.Length];
            for (int i = 0; i < drawInput.Length; i++) {
                draws[i] = ushort.Parse(drawInput[i]);
            }

            int boards = (input.Length - 1) / 6;
            this.boards = new Board[boards];
            for (int i = 0; i < boards; i++) {
                //each 6 rows (one empty and six with values) plus one (the input and empty line)
                int start = i * 6 + 2;
                this.boards[i] = new Board(input[new Range(start, start + 5)]);
            }
        }
        
        public virtual string Execute()
        {
            for (int i = 0; i < draws.Length; i++) {
                for (int j = 0; j < boards.Length; j++) {
                    if (boards[j].SetValue(draws[i])) {
                        if (!completedBoards.Contains(j)) {
                            completedBoards.Add(j);
                        }

                        if (completedBoards.Count == n) {
                            ushort sum = boards[j].GetUnmarkedSum();
                            return $"board: {j}: sum {sum} x draw {draws[i]} = {sum * draws[i]}";    
                        }
                    }
                }
            }
            return "error";
        }

        private class Board
        {
            private ushort[,] values;
            private bool[,] checks;

            public Board(string[] input)
            {
                values = new ushort[5, 5];
                checks = new bool[5, 5];
                if (input.Length != 5) {
                    Console.WriteLine($"Too much input on board ({input.Length})");
                }

                for (int iy = 0; iy < input.Length; iy++) {
                    MatchCollection matches = Regex.Matches(input[iy], "[0-9]+");
                    for (int ix = 0; ix < matches.Count; ix++) {
                        values[ix, iy] = ushort.Parse(matches[ix].Value);
                    }
                }
            }

            public bool SetValue(ushort value)
            {
                for (int iy = 0; iy < 5; iy++) {
                    for (int ix = 0; ix < 5; ix++) {
                        if (values[ix, iy] == value) {
                            checks[ix, iy] = true;
                            //for now assuming one occurance per board, otherwise return true only here
                            if (HasWon(ix, iy)) {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }

            //changed x and changed y
            public bool HasWon(int cx, int cy)
            {
                bool found = true;
                for (int ix = 0; ix < 5; ix++) {
                    if (!checks[ix, cy]) {
                        found = false;
                        break;
                    }
                }

                if (found) {
                    return true;
                }
                else {
                    found = true;
                }
                
                for (int iy = 0; iy < 5; iy++) {
                    if (!checks[cx, iy]) {
                        found = false;
                        break;
                    }
                }

                return found;
            }

            public ushort GetUnmarkedSum()
            {
                ushort sum = 0;
                for (int iy = 0; iy < 5; iy++) {
                    for (int ix = 0; ix < 5; ix++) {
                        if (!checks[ix, iy])
                            sum += values[ix, iy];
                    }
                }

                return sum;
            }
        }
    }
}