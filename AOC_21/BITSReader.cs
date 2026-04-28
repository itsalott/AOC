using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace AdventOfCode
{
    public class BITSReader : IProblemSolver
    {
        //this starts with index at LEAST significant bit
        private BitArray bits;
        public BITSReader(string input)
        {
            bits = ParseInput(input);
        }

        private BitArray ParseInput(string hexa)
        {
            if (hexa.Length % 2 != 0) {
                //if input is uneven ad zero's to the end of the message
                //these will be discarded, but each 2 hexas, form one byte,
                //so even will be easier to parse
                hexa += "0";
            }

            //parse hex into byte array
            int n = hexa.Length / 2;
            byte[] bytes = new byte[n];
            for (int i = n - 1; i >= 0; i--) {
                bytes[(n - 1) - i] = byte.Parse(hexa.Substring(i * 2, 2), NumberStyles.HexNumber);
            }

            return new BitArray(bytes);
        }
        
        public string Execute()
        {
            List<Packet> packets = new List<Packet>();
            ReadingPhase p = ReadingPhase.Version;
            int cursor = 0; //what bit index are we currently reading
            Packet current = new Packet();
            while (cursor < bits.Length) {
                switch (p) {
                    case ReadingPhase.Version:
                        //read 3 bits, back to forth for version
                        current.version = ReadBitNumber(cursor, 3);
                        //move cursor by 3 bits
                        cursor += 3;
                        //next up is type phase
                        p = ReadingPhase.Type;
                        break;
                    case ReadingPhase.Type:
                        //read 3 bits, back to forth for version
                        current.type = ReadBitNumber(cursor, 3);
                        //move cursor by 3 bits
                        cursor += 3;
                        //next up is type phase
                        if (current.IsOperator) {
                            p = ReadingPhase.OperatorLengthType;
                        }
                        else {
                            p = ReadingPhase.SignedDigit;
                        }
                        break;
                    case ReadingPhase.SignedDigit:
                        
                        break;
                }
            } 
            return "output";
        }

        public byte ReadBitNumber(int cursor, int count)
        {
            byte value = 0;
            for (int i = cursor + (count - 1); i >= cursor; i--) {
                if (bits[i]) {
                    value += (byte)(1 << i);    
                }
            }

            return value;
        }

        private class Packet
        {
            public bool IsOperator {
                get { return version != 4; }
            }
            
            public byte version;
            public byte type;

            public Packet()
            {
                version = 0;
                type = 0;
            }
            
        }

        private enum ReadingPhase
        {
            Version = 0,
            Type = 1,
            SignedDigit = 2,
            OperatorLengthType = 3,
            OperatorLength = 4,
        }
    }
}