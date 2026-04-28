namespace AdventOfCode
{
    class SonarSweeper : IProblemSolver
    {
        string[] input;
        int increasedValues;
        int gl;

        public SonarSweeper(string[] input, int groupLenght = 1)
        {
            increasedValues = 0;
            this.input = input;
            gl = groupLenght;
        }

        public string Execute() {
            for (int i = gl; i < input.Length; i++) {
                ushort sumA = 0;
                ushort sumB = 0;
                for (int g = -gl; g < 1; g++) {
                    if (g == -gl) {
                        sumA += ushort.Parse(input[i + g]);
                    } else if(g < 0) {
                        sumA += ushort.Parse(input[i + g]);
                        sumB += ushort.Parse(input[i + g]);
                    } else {
                        sumB += ushort.Parse(input[i + g]);
                    }
                }

                if (sumB > sumA) {
                    increasedValues++;
                }
            }
            return increasedValues.ToString();
        }
    }
}