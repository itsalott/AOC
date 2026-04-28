using System;
using System.Collections.Generic;
using System.Linq;
using MathBuddy;
namespace AdventOfCode
{
    public class ChitonStar : IProblemSolver
    {
        private Coord start;
        private Coord end;
        
        private byte[,] grid;
        
        public ChitonStar(string[] input, int tiling = 1)
        {
            start = Coord.Zero;
            end = new Coord((input[0].Length * tiling) - 1, (input.Length * tiling) - 1);
            grid = new byte[input[0].Length * tiling, input.Length * tiling];

            for (int iy = 0; iy < grid.GetLength(1); iy++) {
                for (int ix = 0; ix < grid.GetLength(0); ix++) {
                    Coord factor = new Coord(input[0].Length, input.Length);
                    
                    if (iy >= factor.y && ix < factor.x * (tiling - 1)) {
                        //check if possible to move diagonal
                        grid[ix, iy] = grid[ix + factor.x, iy - factor.y];
                    } else if (ix >= factor.x) {
                        //check if possible to get previous
                        grid[ix, iy] = (byte)(grid[ix - factor.x, iy] + 1);
                        if (grid[ix, iy] == 10)
                            grid[ix, iy] = 1;
                    }
                    else {
                        //read input
                        grid[ix, iy] = (byte) (input[iy][ix] - '0');
                    }
                }
            }
        }

        private int GetCost(Coord pos)
        {
            return grid[pos.x, pos.y];
        }
        
        public string Execute()
        {
            PriorityQueue<Coord> frontier = new PriorityQueue<Coord>();
            frontier.Enqueue(start, 0);
            Dictionary<Coord, Coord> cameFrom = new Dictionary<Coord, Coord>();
            Dictionary<Coord, int> costs = new Dictionary<Coord, int>();
            cameFrom.Add(start, start);
            costs.Add(start, 0);

            while (frontier.Count > 0) {
                (Coord pos, int cost) current = frontier.Dequeue();

                if (current.pos == end) {
                    break;
                }

                Coord[] neighbours = GetNeighbours(current.pos);
                for (int i = 0; i < neighbours.Length; i++) {
                    int nCost = costs[current.pos] + GetCost(neighbours[i]);

                    if (!costs.ContainsKey(neighbours[i]) || nCost < costs[neighbours[i]]) {
                        costs[neighbours[i]] = nCost;
                        frontier.Enqueue(neighbours[i], nCost + HeuristicValue(neighbours[i], end));

                        if (cameFrom.ContainsKey(neighbours[i])) {
                            cameFrom[neighbours[i]] = current.pos;
                        }
                        else {
                            cameFrom.Add(neighbours[i], current.pos);
                        }
                    }
                }
                
            }
            return $"cost of shortest route are {costs[end]}";
        }

        public int HeuristicValue(Coord position, Coord goal)
        {
            return Math.Abs(goal.x - position.x) + Math.Abs(goal.y - position.y);
        }

        public Coord[] GetNeighbours(Coord p)
        {
            int n = 4;
            if (p.x == 0 || p.x == grid.GetLength(0) - 1)
                n--;
            if (p.y == 0 || p.y == grid.GetLength(1) - 1)
                n--;

            Coord[] neighbours;
            if (n == 4) {
                //add all
                neighbours = new[] {
                    p + new Coord(-1, 0),
                    p + new Coord(1, 0),
                    p + new Coord(0, -1),
                    p + new Coord(0, 1)
                };
            }
            else {
                //check for edges
                neighbours = new Coord[n];
                int i = 0;
                if (p.x > 0) {
                    neighbours[i] = p + new Coord(-1, 0);
                    i++;
                
                    //if x is start coordinate, right position can be added without check
                    if (p.x < grid.GetLength(0) - 1) {
                        neighbours[i] = p + new Coord(1, 0);
                        i++;
                    }
                }
                else {
                    neighbours[i] = p + new Coord(1, 0);
                    i++;
                }
            
                if (p.y > 0) {
                    neighbours[i] = p + new Coord(0, -1);
                    i++;
                
                    //if x is start coordinate, right position can be added without check
                    if (p.y < grid.GetLength(1) - 1) {
                        neighbours[i] = p + new Coord(0, 1);
                        i++;
                    }
                }
                else {
                    neighbours[i] = p + new Coord(0, 1);
                    i++;
                }
            }
            

            return neighbours;
        }
    }
}