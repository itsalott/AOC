using System;
using System.Collections.Generic;

namespace AdventOfCode
{
    public class CrabSubs : IProblemSolver
    {
        protected List<(ushort val, byte amount)> crabs; //amount of crabs indexed by position
        public CrabSubs(string input)
        {
            
            string[] strIn = input.Split(',');
            
            //count crabs dictionary for speed
            Dictionary<ushort, byte> table = new Dictionary<ushort, byte>();
            for (int i = 0; i < strIn.Length; i++) {
                
                ushort v = ushort.Parse(strIn[i]);
                if (table.ContainsKey(v)) {
                    if (table[v] == byte.MaxValue) {
                        Console.WriteLine("byte overload");
                    }
                    table[v]++;
                }
                else {
                    table.Add(v, 1);
                }
            }

            crabs = ToSortedList(table);
        }

        protected virtual List<(ushort val, byte amount)> ToSortedList(Dictionary<ushort, byte> table)
        {
            List<(ushort val, byte amount)> op = new List<(ushort val, byte amount)>(table.Count);
            foreach (var kvPair in table) {
                op.Add((kvPair.Key, kvPair.Value));
            }
            
            op.Sort(CompareValues);
            return op;
        }

        private static int CompareValues((ushort val, byte amount) a, (ushort val, byte amount) b)
        {
            if (a.amount > b.amount) {
                return -1;
            } else if (b.amount > a.amount) {
                return 1;
            }
            else {
                return 0;
            }
        }

        public virtual string Execute()
        {
            int moves = 0;
            (ushort pos, uint fuel) min = (0, uint.MaxValue);
            for (ushort i = 0; i < crabs.Count; i++) {
                uint fuel = CalculateFuel(crabs[i].val);
                if (fuel < min.fuel) {
                    min = (crabs[i].val, fuel);
                    moves++;
                }
            }

            return $"position {min.pos} with {min.fuel} fuel in {moves} moves";
        }

        public virtual uint CalculateFuel(ushort goal)
        {
            uint fuel = 0;
            foreach (var crabs in crabs) {
                fuel += (uint)Math.Abs(crabs.val - goal) * crabs.amount;
            }

            return fuel;
        }
    }
    
    public class Crabs2 : CrabSubs
    {
        private ushort min = UInt16.MaxValue;
        private ushort max = UInt16.MinValue;
        public Crabs2(string input) : base(input) { }
        
        protected override List<(ushort val, byte amount)> ToSortedList(Dictionary<ushort, byte> table)
        {
            //verion 2 doesn't sort, because this awnser might lie on an in between value, so sorting doesn't help :(
            //however I am lazy, so the dictionary is still converted
            List<(ushort val, byte amount)> op = new List<(ushort val, byte amount)>(table.Count);
            foreach (var kvPair in table) {
                if (kvPair.Key < min) {
                    min = kvPair.Key;
                }

                if (kvPair.Key > max) {
                    max = kvPair.Key;
                }
                op.Add((kvPair.Key, kvPair.Value));
            }
            return op;
        }
        
        public override string Execute()
        {
            int moves = 0;
            (ushort pos, uint fuel) min = (0, uint.MaxValue);
            for (ushort i = this.min; i < max + 1; i++) {
                uint fuel = CalculateFuel(i);
                if (fuel < min.fuel) {
                    min = (i, fuel);
                    moves++;
                }
            }

            return $"position {min.pos} with {min.fuel} fuel in {moves} moves";
        }
        
        public override uint CalculateFuel(ushort goal)
        {
            uint fuel = 0;
            foreach (var crab in crabs) {
                uint l = (uint)Math.Abs(crab.val - goal);
                if (l <= 1) {
                    fuel += l * crab.amount;
                }
                else {
                    fuel += (uint)((l + 1) * (l/2f)) * crab.amount;
                }
            }

            return fuel;
        }
    }
}