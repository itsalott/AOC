using System;
using System.Collections.Generic;

namespace AdventOfCode
{
    public class OctoFlasher : IProblemSolver
    {
        private byte[,] octos;
        private uint nSteps;
        
        public OctoFlasher(string[] input, uint nSteps = 100)
        {
            octos = new byte[input.Length, input[0].Length];
            this.nSteps = nSteps;
            
            for (int iy = 0; iy < input.Length; iy++) {
                for (int ix = 0; ix < input[iy].Length; ix++) {
                    octos[ix, iy] = (byte)(input[iy][ix] - '0');
                }
            }
        }
        
        public string Execute()
        {
            uint flashes = 0;
            for (int i = 0; i < nSteps; i++) {
                flashes += DoStep();
                PrintGrid();
                Console.WriteLine($"step {i}\n");
            }

            return $"{flashes} flashes in {nSteps} steps";
        }

        public void PrintGrid()
        {
            string output = "";
            Coord c = Coord.Zero;
            for (c.y = 0; c.y < octos.GetLength(1); c.y++) {
                output = "";
                for (c.x = 0; c.x < octos.GetLength(1); c.x++) {
                    output += octos[c.x, c.y].ToString() + ",";
                }
                Console.WriteLine(output);
            }
        }

        public uint DoStep()
        {
            uint count = 0;
            Coord c = Coord.Zero;
            List<Coord> flashes = new List<Coord>();
            for (c.y = 0; c.y < octos.GetLength(1); c.y++) {
                for (c.x = 0; c.x < octos.GetLength(1); c.x++) {
                    octos[c.x, c.y]++;
                    if (octos[c.x, c.y] == 10) {
                        flashes.Add(c);
                    }
                }
            }

            while (flashes.Count > 0) {
                DoFlash(flashes);
                count++;
            }

            return count;
        }

        private void DoFlash(List<Coord> flashes)
        {
            Coord p = flashes[0];
            octos[p.x, p.y] = 0;
            //add neighbours to flash list if flashin
            for (int y = -1; y <= 1; y++) {
                for (int x = -1; x <= 1; x++) {
                    Coord np = p + new Coord(x, y);
                    if (np.x < 0 || np.x >= octos.GetLength(0)
                        || np.y < 0 || np.y >= octos.GetLength(1)
                        || np == p)
                    {
                        continue;
                    }

                    if (octos[np.x, np.y] != 0) {
                        octos[np.x, np.y]++;
                        if (octos[np.x, np.y] == 10) {
                            flashes.Add(np);
                        }
                    }
                }
            }
            
            //remove this from flash list
            flashes.RemoveAt(0);
        }

        private struct Coord
        {
            public short x, y;

            public Coord(short x, short y)
            {
                this.x = x;
                this.y = y;
            }
            public Coord(int x, int y)
            {
                this.x = (short)x;
                this.y = (short)y;
            }

            public static Coord operator +(Coord lhs, Coord rhs)
            {
                return new Coord(lhs.x + rhs.x, lhs.y + rhs.y);
            }
            
            public static Coord operator -(Coord lhs, Coord rhs)
            {
                return new Coord(lhs.x - rhs.x, lhs.y - rhs.y);
            }
            
            public static bool operator ==(Coord lhs, Coord rhs)
            {
                return lhs.x == rhs.x && lhs.y == rhs.y;
            }
            
            public static bool operator !=(Coord lhs, Coord rhs)
            {
                return !(lhs == rhs);
            }

            public static Coord Zero {
                get { return new Coord(0, 0); }
            }

            public override string ToString()
            {
                return $"{x}, {y}";
            }
        } 
    }
    
    public class SimultaniousOctoFlasher : IProblemSolver
    {
        private byte[,] octos;
        private uint nSteps;
        
        public SimultaniousOctoFlasher(string[] input)
        {
            octos = new byte[input.Length, input[0].Length];
            for (int iy = 0; iy < input.Length; iy++) {
                for (int ix = 0; ix < input[iy].Length; ix++) {
                    octos[ix, iy] = (byte)(input[iy][ix] - '0');
                }
            }
        }
        
        public string Execute()
        {
            uint steps = 0;
            while (DoStep() != 100) {
                steps++;
                
                PrintGrid();
                Console.WriteLine($"step {steps}\n");
            }

            return $"{steps + 1} untill all octo's flash";
        }

        public void PrintGrid()
        {
            string output = "";
            Coord c = Coord.Zero;
            for (c.y = 0; c.y < octos.GetLength(1); c.y++) {
                output = "";
                for (c.x = 0; c.x < octos.GetLength(1); c.x++) {
                    output += octos[c.x, c.y].ToString() + ",";
                }
                Console.WriteLine(output);
            }
        }

        public uint DoStep()
        {
            uint count = 0;
            Coord c = Coord.Zero;
            List<Coord> flashes = new List<Coord>();
            for (c.y = 0; c.y < octos.GetLength(1); c.y++) {
                for (c.x = 0; c.x < octos.GetLength(1); c.x++) {
                    octos[c.x, c.y]++;
                    if (octos[c.x, c.y] == 10) {
                        flashes.Add(c);
                    }
                }
            }

            while (flashes.Count > 0) {
                DoFlash(flashes);
                count++;
            }

            return count;
        }

        private void DoFlash(List<Coord> flashes)
        {
            Coord p = flashes[0];
            octos[p.x, p.y] = 0;
            //add neighbours to flash list if flashin
            for (int y = -1; y <= 1; y++) {
                for (int x = -1; x <= 1; x++) {
                    Coord np = p + new Coord(x, y);
                    if (np.x < 0 || np.x >= octos.GetLength(0)
                        || np.y < 0 || np.y >= octos.GetLength(1)
                        || np == p)
                    {
                        continue;
                    }

                    if (octos[np.x, np.y] != 0) {
                        octos[np.x, np.y]++;
                        if (octos[np.x, np.y] == 10) {
                            flashes.Add(np);
                        }
                    }
                }
            }
            
            //remove this from flash list
            flashes.RemoveAt(0);
        }

        private struct Coord
        {
            public short x, y;

            public Coord(short x, short y)
            {
                this.x = x;
                this.y = y;
            }
            public Coord(int x, int y)
            {
                this.x = (short)x;
                this.y = (short)y;
            }

            public static Coord operator +(Coord lhs, Coord rhs)
            {
                return new Coord(lhs.x + rhs.x, lhs.y + rhs.y);
            }
            
            public static Coord operator -(Coord lhs, Coord rhs)
            {
                return new Coord(lhs.x - rhs.x, lhs.y - rhs.y);
            }
            
            public static bool operator ==(Coord lhs, Coord rhs)
            {
                return lhs.x == rhs.x && lhs.y == rhs.y;
            }
            
            public static bool operator !=(Coord lhs, Coord rhs)
            {
                return !(lhs == rhs);
            }

            public static Coord Zero {
                get { return new Coord(0, 0); }
            }

            public override string ToString()
            {
                return $"{x}, {y}";
            }
        } 
    }
}