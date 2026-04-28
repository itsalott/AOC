using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AdventOfCode
{
    public class VentGrid : IProblemSolver
    {
        private List<Line> lines;
        private Coord max;
        
        private int[][] grid;
        private List<Coord> dangerzones;

        public VentGrid(string[] input, bool considerDiagonal)
        {
            lines = new List<Line>();
            max = Coord.Zero;
            for (int i = 0; i < input.Length; i++) {
                Line l = new Line(input[i]);
                if (!considerDiagonal && !l.IsHoriVertal) {
                    continue;
                }
                
                lines.Add(l);
                max = max.GetMaxValues(lines.Last().GetMaxAABB());
            }
            
            grid = new int[max.x + 1][];
            for (int i = 0; i < grid.Length; i++) {
                grid[i] = new int[max.y + 1];
            }
        }
        
        public string Execute()
        {
            dangerzones = new List<Coord>();
            for (int i = 0; i < lines.Count; i++) {
                Coord[] c = lines[i].GetCoords();
                for (int j = 0; j < c.Length; j++) {
                    grid[c[j].x][c[j].y]++;
                    
                    if (grid[c[j].x][c[j].y] == 2) {
                        dangerzones.Add(c[j]);
                    }
                }
            }

            //PrintGrid();
            return $"found {dangerzones.Count} danger zones";
        }
        
        private void PrintGrid()
        {
            for (int iy = 0; iy < grid[0].Length; iy++) {
                string line = "";
                for (int ix = 0; ix < grid.Length; ix++) {
                    Console.Write(grid[ix][iy] + ",");
                }
                Console.WriteLine("");
            }
        }
        
        private class Line
        {
            public bool IsHoriVertal {
                get {
                    return start.x == end.x || start.y == end.y;
                }
            }
            
            Coord start;
            Coord end;

            public Coord GetMaxAABB()
            {
                return new Coord(Math.Max(start.x, end.x), Math.Max(start.y, end.y));
            }
            
            public Line(string data)
            {
                MatchCollection matches = Regex.Matches(data, "[0-9]+");
                if (matches.Count != 4) {
                    Console.WriteLine("error");
                }

                start = new Coord(int.Parse(matches[0].Value), int.Parse(matches[1].Value));
                end = new Coord(int.Parse(matches[2].Value), int.Parse(matches[3].Value));
            }

            public Coord[] GetCoords()
            {
                Coord diff = end - start;
                Coord[] coordinates = new Coord[diff.Length + 1];
                for (int i = 0; i < coordinates.Length; i++) {
                    coordinates[i] = start + diff.GetNormalized() * i;
                }

                return coordinates;
            }

            public override string ToString()
            {
                return $"{start}->{end}";
            }
        }

        private class Coord
        {
            public int x;
            public int y;

            public int Length {
                get { return Math.Max(Math.Abs(x), Math.Abs(y)); }
            }

            public Coord(int x, int y)
            {
                this.x = x;
                this.y = y;
            }

            public Coord GetMaxValues(Coord other)
            {
                return new Coord(Math.Max(x, other.x), Math.Max(y, other.y));
            }

            public Coord GetNormalized()
            {
                return new Coord(x / Length, y / Length);
            }
            
            public static Coord Zero {
                get { return new Coord(0, 0); }
            }

            public static Coord operator *(Coord l, int r)
            {
                return new Coord(l.x * r, l.y * r);
            }
            
            public static Coord operator -(Coord l, Coord r)
            {
                return new Coord(l.x - r.x, l.y - r.y);
            }
            
            public static Coord operator +(Coord l, Coord r)
            {
                return new Coord(l.x + r.x, l.y + r.y);
            }

            public override string ToString()
            {
                return $"{x},{y}";
            }
        }
    }
}