using System;
using System.Collections.Generic;

namespace AdventOfCode
{
    public class FoldingCode : IProblemSolver
    {
        private Input input;
        private bool print;
        
        public FoldingCode(string[] data, int foldLimit = 0, bool print = true)
        {
            input = new Input(data, foldLimit);
            this.print = print;
        }
        
        public string Execute()
        {
            for (int i = 0; i < input.folds.Count; i++) {
                input.ProcessFold(i);
            }

            if (print)
                input.PrintData();
            
            return $"{input.dots.Count} dots remaining";
        }

        private class Input
        {
            public List<Coord> dots;
            public Coord max;
            public List<(bool isX, int val)> folds;

            public Input(string[] data, int foldLimit)
            {
                dots = new List<Coord>();
                max = new Coord(int.MinValue, int.MinValue);
                folds = new List<(bool isX, int val)>();
                
                bool doFolds = false;
                for (int i = 0; i < data.Length; i++) {
                    if (string.IsNullOrWhiteSpace(data[i])) {
                        doFolds = true;
                        continue;
                    }

                    if (!doFolds) {
                        string[] vals = data[i].Split(',');
                        Coord c = new Coord(int.Parse(vals[0]), int.Parse(vals[1]));
                        dots.Add(c);
                        max.MergeMax(c);
                    }
                    else {
                        if (foldLimit <= 0 || foldLimit > 0 && folds.Count < foldLimit) {
                            folds.Add((data[i].Contains('x'), int.Parse(data[i].Split('=')[1])));
                        }
                    }
                }
            }

            public void ProcessFold(int i)
            {
                bool flipUp = folds[i].val >= (max[folds[i].isX] / 2);
                int nGridLength = flipUp ? folds[i].val : max[folds[i].isX] - folds[i].val;
                    
                for (int j = 0; j < dots.Count; j++) {
                    //dots.x >= fold pos
                    
                    if (flipUp) {
                        if (dots[j][folds[i].isX] >= folds[i].val) {
                            dots[j][folds[i].isX] = nGridLength - (dots[j][folds[i].isX] - folds[i].val);
                        }
                    }
                    else {
                        if (dots[j][folds[i].isX] < folds[i].val) {
                            dots[j][folds[i].isX] = folds[i].val - dots[j][folds[i].isX];
                        }
                        else {
                            //move up
                            dots[j][folds[i].isX] -= folds[i].val + 1;
                        }
                    }
                }

                for (int j = 0; j < dots.Count; j++) {
                    for (int k = 0; k < dots.Count; k++) {
                        if (j != k && dots[j] == dots[k]) {
                            dots.RemoveAt(j);
                            j--;
                            break;
                        }
                    }
                }
                //set max to new grid dimensions
                max[folds[i].isX] = nGridLength;
            }

            public void PrintData()
            {
                string printStr = "";
                bool[,] grid = new bool[max.x, max.y];
                for (int i = 0; i < dots.Count; i++) {
                    grid[dots[i].x, dots[i].y] = true;
                }

                for (int iy = 0; iy < grid.GetLength(1); iy++) {
                    for (int ix = 0; ix < grid.GetLength(0); ix++) {
                        if (!grid[ix, iy]) {
                            printStr += ".";
                        }
                        else {
                            printStr += "#";
                        }
                    }
                    printStr += "\n";
                }
                
                Console.Write(printStr);
            }
        }
        
        private class Coord
        {
            public int x, y;

            public int this[bool x] {
                get { return (x) ? this.x : y; }
                set {
                    if (x)
                        this.x = value;
                    else 
                        this.y = value;
                }
            }

            public Coord(int x, int y)
            {
                this.x = x;
                this.y = y;
            }

            public void MergeMax(Coord other)
            {
                x = Math.Max(x, other.x);
                y = Math.Max(y, other.y);
            }
            
            public override string ToString()
            {
                return $"{x}-{y}";
            }

            public static bool operator ==(Coord a, Coord b)
            {
                return a.x == b.x && a.y == b.y;
            }

            public static bool operator !=(Coord a, Coord b)
            {
                return !(a == b);
            }
        }
    }
}