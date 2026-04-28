using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;

namespace AdventOfCode
{
    public class BinaryPowerDiagnostic : IProblemSolver
    {
        private int[] data;
        private int halfColumn;
        private ushort mask;
        public BinaryPowerDiagnostic(string[] input)
        {
            ProcessInput(input);
        }

        private void ProcessInput(string[] input)
        {
            mask = ushort.MinValue;
            //set mask to one on all values that count
            //mask will be used to be able to revert the bit number later on
            for (int i = 0; i < input[0].Length; i++) {
                mask |= (ushort)(1 << (input[0].Length - 1) - i);
            }
            
            halfColumn = input.Length / 2;
            data = new int[input[0].Length];
            //count all columns by adding ones together
            for (int y = 0; y < input.Length; y++) {
                for (int x = 0; x < input[y].Length; x++) {
                    if (input[y][x] != '0') {
                        data[x]++;
                    }
                }
            }
        }
        
        public string Execute()
        {
            ushort gamma = 0;
            ushort epsilon = 0;
            
            for (int i = 0; i < data.Length; i++) {
                if (data[i] > halfColumn) {
                    gamma += (ushort)(1 << (data.Length - 1)-i);
                }
            }

            epsilon = (ushort)(~gamma & mask);

            return $"{gamma} x {epsilon} = {gamma * epsilon}";
        }
    }
    
    public class BinaryO2Diagnostic : IProblemSolver
    {
        private string[] input;
        
        public BinaryO2Diagnostic(string[] input)
        {
            this.input = input;
        }
        
        public string Execute()
        {
            List<string> o2Data = input.ToList();
            for (int ix = 0; ix < input[0].Length; ix++) {
                if (FilterMost(o2Data, ix)) {
                    break;
                }
            }

            if (o2Data.Count != 1) {
                return "error";
            }

            ushort o2 = GetDecimal(o2Data[0]);
            
            List<string> co2Data = input.ToList();
            for (int ix = 0; ix < input[0].Length; ix++) {
                if (FilterLeast(co2Data, ix)) {
                    break;
                }
            }

            if (co2Data.Count != 1) {
                return "error";
            }

            ushort co2 = GetDecimal(co2Data[0]);
            return $"o2{o2} x co2{co2} = {o2 * co2}";
        }

        public ushort GetDecimal(string value)
        {
            ushort dec = 0;
            for (int i = 0; i < value.Length; i++) {
                if (value[i] == '1') {
                    dec += (ushort)(1 << (value.Length - 1) - i);
                }
            }

            return dec;
        }
        
        public bool FilterMost(List<string> data, int row)
        {
            int ones = 0;
            for (int i = 0; i < data.Count; i++) {
                if (data[i][row] == '1')
                    ones++;
            }

            int zeros = data.Count - ones;
            bool filterOne = ones >= zeros;
            for (int i = 0; i < data.Count; i++) {
                if ((data[i][row] == '1') != filterOne) {
                    data.RemoveAt(i);
                    i--;
                }
            }

            return data.Count == 1;
        }
        
        public bool FilterLeast(List<string> data, int row)
        {
            int ones = 0;
            for (int i = 0; i < data.Count; i++) {
                if (data[i][row] == '1')
                    ones++;
            }

            int zeros = data.Count - ones;
            bool filterOne = ones < zeros;
            for (int i = 0; i < data.Count; i++) {
                if ((data[i][row] == '1') != filterOne) {
                    data.RemoveAt(i);
                    i--;
                }
            }

            return data.Count == 1;
        }
    }
}