using System;
using System.Collections.Generic;

namespace AdventOfCode
{
    public class TheLowPointOfYourCode : IProblemSolver
    {
        private byte[,] grid;
        public TheLowPointOfYourCode(string[] input)
        {
            grid = new byte[input[0].Length, input.Length];
            for (int iy = 0; iy < input.Length; iy++) {
                for (int ix = 0; ix < input[iy].Length; ix++) {
                    grid[ix, iy] = (byte)(input[iy][ix] - '0');
                    if (grid[ix, iy] > 9) {
                        Console.WriteLine($"Wrong value error [{ix}, {iy}] = {input[iy][ix]}");
                    }
                }
            }
        }
        
        public string Execute()
        {
            uint lowSum = 0;
            for (int ix = 0; ix < grid.GetLength(0); ix++) {
                for (int iy = 0; iy < grid.GetLength(1); iy++) {
                    if (CheckTile(ix, iy)) {
                        lowSum += (uint)(grid[ix, iy] + 1);
                    }
                }
            }

            return $"the low sum in your life is {lowSum}";
        }

        //returns true if is low point
        public bool CheckTile(int ix, int iy)
        {
            if (grid[ix, iy] == 0) {
                return true;
            }

            if (grid[ix, iy] == 9) {
                return false;
            }

            if (ix + 1 < grid.GetLength(0) && grid[ix + 1, iy] < grid[ix, iy]) {
                return false;
            }
            if (ix - 1 >= 0 && grid[ix - 1, iy] < grid[ix, iy]) {
                return false;
            }
            
            if (iy + 1 < grid.GetLength(1) && grid[ix, iy + 1] < grid[ix, iy]) {
                return false;
            }

            if (iy - 1 >= 0 && grid[ix, iy - 1] < grid[ix, iy]) {
                return false;
            }

            return true;
        }
    }
    
    public class LowPointWalker : IProblemSolver
    {
        private byte[,] grid;
        private bool[,] processed;
        
        //basin size
        private List<uint> basins;
        
        public LowPointWalker(string[] input)
        {
            grid = new byte[input[0].Length, input.Length];
            processed = new bool[input[0].Length, input.Length];
            basins = new List<uint>();
            
            for (int iy = 0; iy < input.Length; iy++) {
                for (int ix = 0; ix < input[iy].Length; ix++) {
                    grid[ix, iy] = (byte)(input[iy][ix] - '0');
                    if (grid[ix, iy] > 9) {
                        Console.WriteLine($"Wrong value error [{ix}, {iy}] = {input[iy][ix]}");
                    }
                }
            }
        }
        
        public string Execute()
        {
            uint lowSum = 0;
            Coord p = Coord.Zero;
            for (p.y = 0; p.y < grid.GetLength(1); p.y++) {
                for (p.x = 0; p.x < grid.GetLength(0); p.x++) {
                    if (processed[p.x, p.y]) {
                        continue;
                    }

                    uint basin = CheckNeighbours(p);
                    if (basin != 0) {
                        basins.Add(basin);
                    }
                }
            }

            basins.Sort(BiggestOrder);
            return $"{basins[0]} x {basins[1]} x {basins[2]} = {basins[0] * basins[1] * basins[2]}";
        }
        
        public static int BiggestOrder(uint a, uint b)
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

        private uint CheckNeighbours(Coord p)
        {
            if (processed[p.x, p.y])
                return 0;
            
            processed[p.x, p.y] = true;
            if (grid[p.x, p.y] == 9) {
                return 0;
            }

            uint size = 1;
            if (p.x - 1 >= 0) {
                size += CheckNeighbours(new Coord(p.x - 1, p.y));
            }

            if (p.x + 1 < grid.GetLength(0)) {
                size += CheckNeighbours(new Coord(p.x + 1, p.y));
            }
            
            if (p.y - 1 >= 0) {
                size += CheckNeighbours(new Coord(p.x, p.y - 1));
            }
            
            if (p.y + 1 < grid.GetLength(1)) {
                size += CheckNeighbours(new Coord(p.x, p.y + 1));
            }

            return size;
        }

        private struct Coord
        {
            public int x;
            public int y;

            public Coord(int x, int y)
            {
                this.x = x;
                this.y = y;
            }

            public static Coord Zero {
                get { return new Coord(0, 0); }
            }
        }
    }
}