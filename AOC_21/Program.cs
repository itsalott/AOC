using System;
using System.IO;
using AdventOfCode.Input;

namespace AdventOfCode
{
    public static class Program
    {
        public static IProblemSolver solver;

        private static string inputPath;
        static void Main(string[] args)
        {
            //set path to input
            inputPath = Directory.GetCurrentDirectory() + "../../../../Input/";
            
            Console.WriteLine(Day16a());
        }
        
        #region Day 16
        public static string Day16a()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "D2FE28"
            };
            
            //testinput
            string[] input = testinput;//GetInput(16);
            solver = new BITSReader(input[0]);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        #endregion
        
        #region Day 15
        public static string Day15a()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "1163751742",
                "1381373672",
                "2136511328",
                "3694931569",
                "7463417111",
                "1319128137",
                "1359912421",
                "3125421639",
                "1293138521",
                "2311944581"
            };
            
            //testinput
            string[] input = GetInput(15);
            solver = new ChitonStar(input);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        
        public static string Day15b()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "1163751742",
                "1381373672",
                "2136511328",
                "3694931569",
                "7463417111",
                "1319128137",
                "1359912421",
                "3125421639",
                "1293138521",
                "2311944581"
            };
            
            //testinput
            string[] input = GetInput(15);
            solver = new ChitonStar(input, 5);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        #endregion
        

        #region day 14
        
        public static string Day14a()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "NNCB",
                "",
                "CH -> B",
                "HH -> N",
                "CB -> H",
                "NH -> C",
                "HB -> C",
                "HC -> B",
                "HN -> C",
                "NN -> C",
                "BH -> H",
                "NC -> B",
                "NB -> B",
                "BN -> B",
                "BB -> N",
                "BC -> B",
                "CC -> N",
                "CN -> C"
            };
            
            //testinput
            string[] input = GetInput(14);
            solver = new PolymerPairs(input, 10);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        
        public static string Day14b()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "NNCB",
                "",
                "CH -> B",
                "HH -> N",
                "CB -> H",
                "NH -> C",
                "HB -> C",
                "HC -> B",
                "HN -> C",
                "NN -> C",
                "BH -> H",
                "NC -> B",
                "NB -> B",
                "BN -> B",
                "BB -> N",
                "BC -> B",
                "CC -> N",
                "CN -> C"
            };
            
            //testinput
            string[] input = GetInput(14);
            solver = new PolymerPairPro(input, 40);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        #endregion
        
        #region Day 13
        public static string Day13a()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "6,10",
                "0,14",
                "9,10",
                "0,3",
                "10,4",
                "4,11",
                "6,0",
                "6,12",
                "4,1",
                "0,13",
                "10,12",
                "3,4",
                "3,0",
                "8,4",
                "1,10",
                "2,14",
                "8,10",
                "9,0",
                "",
                "fold along y=7",
                "fold along x=5"
            };
            
            //testinput
            string[] input = GetInput(13);
            solver = new FoldingCode(input, 1);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        
        public static string Day13b()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "6,10",
                "0,14",
                "9,10",
                "0,3",
                "10,4",
                "4,11",
                "6,0",
                "6,12",
                "4,1",
                "0,13",
                "10,12",
                "3,4",
                "3,0",
                "8,4",
                "1,10",
                "2,14",
                "8,10",
                "9,0",
                "",
                "fold along y=7",
                "fold along x=5"
            };
            
            //testinput
            string[] input = GetInput(13);
            solver = new FoldingCode(input, 0, true);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        
        #endregion
        
        #region Day 12
        
        public static string Day12a()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "start-A",
                "start-b",
                "A-c",
                "A-b",
                "b-d",
                "A-end",
                "b-end"
            };
            string[] testinput2 = new[] {
                "dc-end",
                "HN-start",
                "start-kj",
                "dc-start",
                "dc-HN",
                "LN-dc",
                "HN-end",
                "kj-sa",
                "kj-HN",
                "kj-dc"
            };
            
            string[] testinput3 = new[] {
                "fs-end",
                "he-DX",
                "fs-he",
                "start-DX",
                "pj-DX",
                "end-zg",
                "zg-sl",
                "zg-pj",
                "pj-he",
                "RW-he",
                "fs-DX",
                "pj-RW",
                "zg-RW",
                "start-pj",
                "he-WI",
                "zg-he",
                "pj-fs",
                "start-RW"
            };
            
            //testinput
            string[] input = GetInput(12);
            solver = new SubPathfinder(input, 1);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        
        public static string Day12b()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "start-A",
                "start-b",
                "A-c",
                "A-b",
                "b-d",
                "A-end",
                "b-end"
            };
            string[] testinput2 = new[] {
                "dc-end",
                "HN-start",
                "start-kj",
                "dc-start",
                "dc-HN",
                "LN-dc",
                "HN-end",
                "kj-sa",
                "kj-HN",
                "kj-dc"
            };
            
            string[] testinput3 = new[] {
                "fs-end",
                "he-DX",
                "fs-he",
                "start-DX",
                "pj-DX",
                "end-zg",
                "zg-sl",
                "zg-pj",
                "pj-he",
                "RW-he",
                "fs-DX",
                "pj-RW",
                "zg-RW",
                "start-pj",
                "he-WI",
                "zg-he",
                "pj-fs",
                "start-RW"
            };
            
            //testinput
            string[] input = GetInput(12);
            solver = new SubPathfinder(input, 2);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }

        #endregion

        #region day 11

        public static string Day11a()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "5483143223",
                "2745854711",
                "5264556173",
                "6141336146",
                "6357385478",
                "4167524645",
                "2176841721",
                "6882881134",
                "4846848554",
                "5283751526"
            };
            
            //testinput
            string[] input = GetInput(11);
            solver = new OctoFlasher(input, 100);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        
        public static string Day11b()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "5483143223",
                "2745854711",
                "5264556173",
                "6141336146",
                "6357385478",
                "4167524645",
                "2176841721",
                "6882881134",
                "4846848554",
                "5283751526"
            };
            
            //testinput
            string[] input = GetInput(11);
            solver = new SimultaniousOctoFlasher(input);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        #endregion
        
        #region day 10

        public static string Day10a()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "[({(<(())[]>[[{[]{<()<>>",
                "[(()[<>])]({[<{<<[]>>(",
                "{([(<{}[<>[]}>{[]{[(<()>",
                "(((({<>}<{<{<>}{[]{[]{}",
                "[[<[([]))<([[{}[[()]]]",
                "[{[{({}]{}}([{[{{{}}([]",
                "{<[[]]>}<{[{[{[]{()[[[]",
                "[<(<(<(<{}))><([]([]()",
                "<{([([[(<>()){}]>(<<{{",
                "<{([{{}}[<[[[<>{}]]]>[]]"
            };
            
            //testinput
            string[] input = GetInput(10);
            solver = new TheBracketsCorrupt(input);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        
        public static string Day10b()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "[({(<(())[]>[[{[]{<()<>>",
                "[(()[<>])]({[<{<<[]>>(",
                "{([(<{}[<>[]}>{[]{[(<()>",
                "(((({<>}<{<{<>}{[]{[]{}",
                "[[<[([]))<([[{}[[()]]]",
                "[{[{({}]{}}([{[{{{}}([]",
                "{<[[]]>}<{[{[{[]{()[[[]",
                "[<(<(<(<{}))><([]([]()",
                "<{([([[(<>()){}]>(<<{{",
                "<{([{{}}[<[[[<>{}]]]>[]]"
            };
            
            //testinput
            string[] input = GetInput(10);
            solver = new TheBracketIncomplete(input);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        

        #endregion
        
        #region Day 9
        public static string Day9a()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "2199943210",
                "3987894921",
                "9856789892",
                "8767896789",
                "9899965678"
            };
            
            //testinput
            string[] input = GetInput(9);
            solver = new TheLowPointOfYourCode(input);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        
        public static string Day9b()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "2199943210",
                "3987894921",
                "9856789892",
                "8767896789",
                "9899965678"
            };
            
            //testinput
            string[] input = GetInput(9);
            solver = new LowPointWalker(input);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        
        #endregion
        
        #region Day 8
        
        public static string Day8a()
        {
            DateTime s = DateTime.Now;
            
            
            //"    |",
            // (0)abdefg, (1)be, (2)abcdf, (3)bcdef, (4)bceg, (5)cdefg, (6)acdefg, (7)bde, (8)abcdefg, (9)bcdefg, 
            //d-a
            string[] testinput = new[] {
                "be cfbegad cbdgef fgaecd cgeb fdcge agebfd fecdb fabcd edb | fdgacbe cefdb cefbgd gcbe",
                "edbfga begcd cbg gc gcadebf fbgde acbgfd abcde gfcbed gfec | fcgedb cgb dgebacf gc",
                "fgaebd cg bdaec gdafb agbcfd gdcbef bgcad gfac gcb cdgabef | cg cg fdcagb cbg",
                "fbegcd cbd adcefb dageb afcb bc aefdc ecdab fgdeca fcdbega | efabcd cedba gadfec cb",
                "aecbfdg fbg gf bafeg dbefa fcge gcbea fcaegb dgceab fcbdga | gecf egdcabf bgf bfgea",
                "fgeab ca afcebg bdacfeg cfaedg gcfdb baec bfadeg bafgc acf | gebdcfa ecba ca fadegcb",
                "dbcfg fgd bdegcaf fgec aegbdf ecdfab fbedc dacgb gdcebf gf | cefg dcbef fcge gbcadfe",
                "bdfegc cbegaf gecbf dfcage bdacg ed bedf ced adcbefg gebcd | ed bcgafe cdgba cbgef",
                "egadfb cdbfeg cegd fecab cgb gbdefca cg fgcdab egfdb bfceg | gbdfcae bgc cg cgb",
                "gcafb gcf dcaebfg ecagb gf abcdeg gaef cafbge fdbac fegbdc | fgae cfgab fg bagce"
            };
            
            //testinput
            string[] input = GetInput(8);
            solver = new SignalCounter(input);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        
        public static string Day8b()
        {
            DateTime s = DateTime.Now;
            
            //"    |",
            // (0)abdefg, (1)be, (2)abcdf, (3)bcdef, (4)bceg, (5)cdefg, (6)acdefg, (7)bde, (8)abcdefg, (9)bcdefg, 
            //d-a
            string[] testinput = new[] {
                "be cfbegad cbdgef fgaecd cgeb fdcge agebfd fecdb fabcd edb | fdgacbe cefdb cefbgd gcbe",
                "edbfga begcd cbg gc gcadebf fbgde acbgfd abcde gfcbed gfec | fcgedb cgb dgebacf gc",
                "fgaebd cg bdaec gdafb agbcfd gdcbef bgcad gfac gcb cdgabef | cg cg fdcagb cbg",
                "fbegcd cbd adcefb dageb afcb bc aefdc ecdab fgdeca fcdbega | efabcd cedba gadfec cb",
                "aecbfdg fbg gf bafeg dbefa fcge gcbea fcaegb dgceab fcbdga | gecf egdcabf bgf bfgea",
                "fgeab ca afcebg bdacfeg cfaedg gcfdb baec bfadeg bafgc acf | gebdcfa ecba ca fadegcb",
                "dbcfg fgd bdegcaf fgec aegbdf ecdfab fbedc dacgb gdcebf gf | cefg dcbef fcge gbcadfe",
                "bdfegc cbegaf gecbf dfcage bdacg ed bedf ced adcbefg gebcd | ed bcgafe cdgba cbgef",
                "egadfb cdbfeg cegd fecab cgb gbdefca cg fgcdab egfdb bfceg | gbdfcae bgc cg cgb",
                "gcafb gcf dcaebfg ecagb gf abcdeg gaef cafbge fdbac fegbdc | fgae cfgab fg bagce"
            };
            
            //testinput
            string[] input = GetInput(8);
            solver = new SignalDecoder(input);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        

        #endregion
        
        #region Day 7
        public static string Day7a()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "16,1,2,0,4,2,7,1,2,14",
            };
            
            //testinput
            string[] input = GetInput(7);
            if (input.Length > 1 || input.Length == 0) {
                Console.WriteLine("Wrong input error: crabs");
            }
            solver = new CrabSubs(input[0]);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        
        public static string Day7b()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "16,1,2,0,4,2,7,1,2,14",
            };
            //testinput
            //GetInput(6)
            string[] input = GetInput(7);
            if (input.Length > 1 || input.Length == 0) {
                Console.WriteLine("Wrong input error: crabs");
            }
            solver = new Crabs2(input[0]);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        #endregion

        #region Day 6

        public static string Day6()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "3,4,3,1,2",
            };
            //testinput
            //GetInput(6)
            string[] input = GetInput(6);
            if (input.Length > 1 || input.Length == 0) {
                Console.WriteLine("Wrong input error: fishes");
            }

            solver = new FuckingFish2(input[0], 256);

            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }

        #endregion

        #region Day 5
        public static string Day5a()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "0,9 -> 5,9",
                "0,9 -> 5,9",
                "0,9 -> 5,9",
                "8,0 -> 0,8",
                "9,4 -> 3,4",
                "2,2 -> 2,1",
                "7,0 -> 7,4",
                "6,4 -> 2,0",
                "0,9 -> 2,9",
                "3,4 -> 1,4",
                "0,0 -> 8,8",
                "5,5 -> 8,2",
            };
            //testinput
            //GetInput(5)
            solver = new VentGrid(GetInput(5), false);
            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }

        public static string Day5b()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "0,9 -> 5,9",
                "8,0 -> 0,8",
                "9,4 -> 3,4",
                "2,2 -> 2,1",
                "7,0 -> 7,4",
                "6,4 -> 2,0",
                "0,9 -> 2,9",
                "3,4 -> 1,4",
                "0,0 -> 8,8",
                "5,5 -> 8,2",
            };
            //testinput
            //GetInput(5)
            solver = new VentGrid(GetInput(5), true);

            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }

        #endregion

        #region Day 4

        public static string Day4a()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "7,4,9,5,11,17,23,2,0,14,21,24,10,16,13,6,15,25,12,22,18,20,8,19,3,26,1",
                "",
                "22 13 17 11  0",
                "8  2 23  4 24",
                "21  9 14 16  7",
                "6 10  3 18  5",
                "1 12 20 15 19",
                "",
                "3 15  0  2 22",
                "9 18 13 17  5",
                "19  8  7 25 23",
                "20 11 10 24  4",
                "14 21 16 12  6",
                "",
                "14 21 17 24  4",
                "10 16 15  9 19",
                "18  8 23 26 20",
                "22 11 13  6  5",
                "2  0 12  3  7"
            };
            solver = new Bingo(GetInput(4), 1);

            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }

        public static string Day4b()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "7,4,9,5,11,17,23,2,0,14,21,24,10,16,13,6,15,25,12,22,18,20,8,19,3,26,1",
                "",
                "22 13 17 11  0",
                "8  2 23  4 24",
                "21  9 14 16  7",
                "6 10  3 18  5",
                "1 12 20 15 19",
                "",
                "3 15  0  2 22",
                "9 18 13 17  5",
                "19  8  7 25 23",
                "20 11 10 24  4",
                "14 21 16 12  6",
                "",
                "14 21 17 24  4",
                "10 16 15  9 19",
                "18  8 23 26 20",
                "22 11 13  6  5",
                "2  0 12  3  7"
            };
            //GetInput(4)
            //testinput
            solver = new Bingo(GetInput(4), 100);


            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }

        #endregion
        
        #region Day 3
        public static string Day3a()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "00100", "11110", "10110", "10111", "10101", "01111", "00111", "11100", "10000", "11001", "00010",
                "01010"
            };
            solver = new BinaryPowerDiagnostic(GetInput(3));

            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }

        public static string Day3b()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testinput = new[] {
                "00100", "11110", "10110", "10111", "10101", "01111", "00111", "11100", "10000", "11001", "00010",
                "01010"
            };
            solver = new BinaryO2Diagnostic(GetInput(3)); //testinput);


            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }

        #endregion
        
        #region Day 2
        public static string Day2a()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            solver = new Diver(GetInput(2));

            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        
        public static string Day2b()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            string[] testInput = new[] {"forward 5", "down 5", "forward 8", "up 3", "down 8", "forward 2"};
            solver = new SteeredDiver(GetInput(2));

            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        #endregion
        
        #region Day 1
        public static string Day1a(){
            DateTime s = DateTime.Now;
            //get problem to solve:
            solver = new SonarSweeper(GetInput(1), 1);

            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }

        public static string Day1b()
        {
            DateTime s = DateTime.Now;
            //get problem to solve:
            solver = new SonarSweeper(GetInput(1), 3);

            
            string solution = solver.Execute();
            DateTime e = DateTime.Now;

            return $"problem solved {solution} in ({e - s})";
        }
        #endregion
        
        public static string[] GetInput(int day)
        {
            string path = inputPath + $"Input-{day.ToString("00")}.txt";
            Console.WriteLine($"loading input from: {path}.");
            
            return File.ReadAllLines(path);
        }
    }
}