using System;
using System.Collections.Generic;

namespace AdventOfCode
{
    public class PolymerPairs : IProblemSolver
    {
        private int steps;
        private string polymerIn;
        private Dictionary<string, string> pairs;
        
        public PolymerPairs(string[] input, int steps)
        {
            this.steps = steps; 
            polymerIn = input[0];
            pairs = new Dictionary<string, string>();
            string[] vals;
            for (int i = 2; i < input.Length; i++) {
                vals = input[i].Split("->", StringSplitOptions.TrimEntries);
                pairs.Add(vals[0], vals[0][0] + vals[1]);
            }
        }
        
        public string Execute()
        {
            string polymerOut = polymerIn;
            for (int i = 0; i < steps; i++) {
                polymerIn = polymerOut;
                polymerOut = "";
                for (int j = 1; j < polymerIn.Length; j++) {
                    string pair = polymerIn.Substring(j - 1, 2);
                    if (pairs.ContainsKey(pair)) {
                        polymerOut += pairs[pair];
                    }
                    else {
                        Console.WriteLine($"Non match on ({pair})");
                        polymerOut += pair[0];
                    }
                }
                //add last letter to string
                polymerOut += polymerIn[^1];
            }
            
            ulong[] count = new ulong[26];
            for (int i = 0; i < polymerOut.Length; i++) {
                int charIndex = polymerOut.ToUpper()[i] - 'A';
                count[charIndex]++;
            }

            int maxI = -1, minI = -1;
            for (int i = 0; i < count.Length; i++) {
                if (count[i] == 0)
                    continue;

                if (maxI < 0 || count[maxI] < count[i]) {
                    maxI = i;
                }
                if (minI < 0 || count[minI] > count[i]) {
                    minI = i;
                }
            }
            
            return $"max({count[maxI]}) - min({count[minI]}) = {count[maxI] - count[minI]}";
        }
    }
    
    public class PolymerPairPro : IProblemSolver
    {
        private int steps;
        private char last;
        private string polymerIn;
        private Dictionary<string, Pair> pairs;

        public PolymerPairPro(string[] input, int steps)
        {
            this.steps = steps; 
            polymerIn = input[0];
            last = polymerIn[^1];
            pairs = new Dictionary<string, Pair>();
            string[] vals;
            for (int i = 2; i < input.Length; i++) {
                vals = input[i].Split("->", StringSplitOptions.TrimEntries);
                pairs.Add(vals[0], new Pair(vals[0],vals[1]));
            }
            
            //count starting values for pairs
            for (int j = 1; j < polymerIn.Length; j++) {
                string pair = polymerIn.Substring(j - 1, 2);
                if (pairs.ContainsKey(pair)) {
                    pairs[pair].count++;
                }
                else {
                    Console.WriteLine($"Non match on ({pair})");
                }
            }

            int debug = 0;
        }
        
        public string Execute()
        {
            for (int i = 0; i < steps; i++) {
                foreach (var pair in pairs) {
                    if (pair.Value.count > 0) {
                        for (int j = 0; j < pair.Value.results.Length; j++) {
                            pairs[pair.Value.results[j]].bufferValue += pair.Value.count;
                        }

                        pair.Value.count = 0;
                    }
                }
                Pair.onApply.Invoke();
            }
            
            ulong[] count = new ulong[26];
            foreach (var pair in pairs) {
                //count first characters of each pair in the list, and add last character afterwards
                count[pair.Key[0] - 'A'] += pair.Value.count;
            }
            count[last - 'A']++;

            int maxI = -1, minI = -1;
            for (int i = 0; i < count.Length; i++) {
                if (count[i] == 0)
                    continue;

                if (maxI < 0 || count[maxI] < count[i]) {
                    maxI = i;
                }
                if (minI < 0 || count[minI] > count[i]) {
                    minI = i;
                }
            }
            
            return $"max({count[maxI]}) - min({count[minI]}) = {count[maxI] - count[minI]}";
        }

        private class Pair
        {
            public delegate void ApplyTemplate();

            public static ApplyTemplate onApply;
            
            public string pattern;
            public string[] results;
            public ulong count;
            public ulong bufferValue;

            public Pair(string pattern, string result)
            {
                this.pattern = pattern;
                results = new string[2];
                results[0] = pattern[0] + result;
                results[1] = result + pattern[1];
                
                count = 0;
                bufferValue = 0;
                onApply += Apply;
            }

            public Pair(string pattern, string result, ulong count)
            {
                this.pattern = pattern;
                results = new string[2];
                results[0] = pattern[0] + result;
                results[1] = result + pattern[1];
                
                this.count = count;
                bufferValue = 0;
                onApply += Apply;
            }

            private void Apply()
            {
                count += bufferValue;
                bufferValue = 0;
            }

            public override string ToString()
            {
                return $"({count}) {pattern} -> {results[0][1]}";
            }
        }
    }
}