using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode
{
    public class SignalCounter : IProblemSolver
    {
        //  # - segment
        //  *1 = 2
        //  *7 = 3
        //  *4 = 4
        //   2 = 5
        //   3 = 5
        //   5 = 5
        //   0 = 6
        //   6 = 6
        //   9 = 6
        //  *8 = 7

        //get problem to solve:
        // 1 + 7 = a (upper line)
        // 1 + 3 = matching line c-f (other 5's dont have that)
        // of all 6's there's one without the c line that's 6 
        // number without overlap of ~(1 & 4) with lenght 6 is a 0
        // 9 is remainder of length 6
        // a 6 number containing the whole of 4 is a 9
        // a 1 is contained in 0 and 9, but not in 6
        // a 1 is contained in 3, but no other 5 numbers
        // a 4 does not fit in a 0, but a one does
        // a 1 fits in a 3, but not in 5 or 2
        // 4 - 1 is the corner of 5


        private List<Signal> signals;

        public SignalCounter(string[] signalInput)
        {
            signals = new List<Signal>();
            for (int i = 0; i < signalInput.Length; i++) {
                signals.Add(GetSignal(signalInput[i]));
            }
        }

        protected virtual Signal GetSignal(string input)
        {

            string[] data = input.Split('|');
            return new Signal(data[1].Split(' ', StringSplitOptions.RemoveEmptyEntries));
            //only count output for now
            //return new Signal(data[0].Split(' ', StringSplitOptions.TrimEntries),
            data[1].Split(' ', StringSplitOptions.TrimEntries);
        }

        public string Execute()
        {
            int count = 0;
            for (int i = 0; i < signals.Count; i++) {
                count += signals[i].NValid();
            }

            return $"counted {count} valid numbers";
        }

        public struct Signal
        {
            public int NValid()
            {
                int n = 0;
                for (int i = 0; i < output.Length; i++) {
                    if (output[i].Length <= 4 || output[i].Length == 7)
                        n++;
                }

                return n;
            }

            public string[] input;
            public string[] output;

            public Signal(string[] output)
            {
                input = null;
                this.output = output;
            }

            public Signal(string[] input, string[] output)
            {
                this.input = input;
                this.output = output;
            }
        }
    }
    
    public class SignalDecoder : IProblemSolver
    {
        //  # - segment
        //  *1 = 2
        //  *7 = 3
        //  *4 = 4
        //   2 = 5
        //   3 = 5
        //   5 = 5
        //   0 = 6
        //   6 = 6
        //   9 = 6
        //  *8 = 7

        private List<Signal> signals;

        public SignalDecoder(string[] signalInput)
        {
            signals = new List<Signal>();
            for (int i = 0; i < signalInput.Length; i++) {
                signals.Add(GetSignal(signalInput[i]));
            }
        }

        protected virtual Signal GetSignal(string input)
        {

            string[] data = input.Split('|');
            return new Signal(data[0].Split(' ', StringSplitOptions.RemoveEmptyEntries),
                             data[1].Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }

        public string Execute()
        {
            long count = 0;
            for (int i = 0; i < signals.Count; i++) {
                count += signals[i].value;
            }

            return $"counted {count} valid numbers";
        }

        public class Signal
        {
            public int NValid()
            {
                int n = 0;
                for (int i = 0; i < output.Length; i++) {
                    if (output[i].Length <= 4 || output[i].Length == 7)
                        n++;
                }

                return n;
            }

            public string[] input;
            public string[] output;

            private string[] numbers;
            public int value;

            public Signal(string[] inp, string[] outp)
            {
                numbers = new string[10];

                this.input = inp;
                this.output = outp;
                
                SortArray(this.input);
                SortArray(this.output);
                
                GetKnownValues(input);
                GetKnownValues(output);
                
                GetUnkownValues(input);
                GetUnkownValues(output);

                for (int i = 0; i < output.Length; i++) {
                    for (int j = 0; j < numbers.Length; j++) {
                        if (this.output[i] == numbers[j]) {
                            int factor = (int)Math.Pow(10, 3 - i);
                            value += j * factor;
                        }
                    }
                }

                int sheboopie = 0;
            }

            private void GetKnownValues(string[] input)
            {
                for (int i = 0; i < input.Length; i++) {
                    if (input[i].Length == 2) {
                        numbers[1] = input[i];
                    } else if (input[i].Length == 4) {
                        numbers[4] = input[i];
                    } else if (input[i].Length == 3) {
                        numbers[7] = input[i];
                    } else if (input[i].Length == 7) {
                        numbers[8] = input[i];
                    }
                }
            }
            
            private void GetUnkownValues(string[] input)
            {
                for (int i = 0; i < input.Length; i++) {
                    if (input[i].Length == 5) {
                        if (ContainsValues(input[i], numbers[1])) {                                     //case 3
                           numbers[3] = input[i];
                        } else if (ContainsValues(input[i], Subtract(numbers[4], numbers[1]))) {   //case 5
                            numbers[5] = input[i];
                        } else {                                                                           //case 2
                            numbers[2] = input[i];
                        }
                       
                    } else if (input[i].Length == 6) {
                        if (!ContainsValues(input[i], numbers[4])
                            && ContainsValues(input[i], numbers[1])) {                                 //case 0
                            numbers[0] = input[i];
                        } else if (!ContainsValues(input[i], numbers[1])) {                            //case 6
                            numbers[6] = input[i];
                        } else if (ContainsValues(input[i], numbers[4])) {                             //case 9
                            numbers[9] = input[i];
                        }
                    }
                }
            }
            
            public void SortArray(string[] array)
            {
                for (int i = 0; i < array.Length; i++) {
                    array[i] = new string(array[i].OrderBy(c => c).ToArray());
                }
            }

            /// <summary>
            /// abc - bc = a
            /// </summary>
            public static string Subtract(string a, string b)
            {
                string output = "";
                for (int ia = 0; ia < a.Length; ia++) {
                    if (!b.Contains(a[ia])) {
                        output += a[ia];
                    }
                }

                return output;
            }

            public static bool ContainsValues(string a, string b)
            {
                //abc
                //bc
                bool found = false;
                for (int i = 0; i < b.Length; i++) {
                    found = false;
                    for (int j = 0; j < a.Length; j++) {
                        if (a[j] == b[i]) {
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                        return false;
                }

                return true;
            }
        }
    }
}
