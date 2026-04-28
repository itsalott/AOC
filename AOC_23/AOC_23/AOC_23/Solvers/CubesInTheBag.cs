using System.Text.RegularExpressions;

namespace AOC_23;

public class CubesInTheBag : Solver {
	private readonly uint[] MAX_VALS = { 12, 13, 14 };
	private readonly string[] COL_REX = { "[0-9]+ [r|R]ed", "[0-9]+ [g|G]reen", "[0-9]+ [b|B]lue" };
	
	private const string GAME_REX = "[G|g]ame [0-9]+";
	private const string NUM_REX = "[0-9]+";
	
	public CubesInTheBag(SolverSettings settings) : base(settings) { }
	
	private uint sum;
	
	protected override string SolveProblem() {
		sum = 0;
		if (settings.version == Version.A) {
			for (int i = 0; i < input.Length; i++) {
				if (GameValid(input[i], out uint id))
				{
					sum += id;
				}
			}
		}
		else {
			for (int i = 0; i < input.Length; i++) {
				sum += PowerOfMinGameValue(input[i]);
			}
		}
		
		return sum.ToString();
	}
	
	private uint GetNum(string data) {
		return uint.Parse(Regex.Match(data, NUM_REX).ToString());
	}

#region ASide
	private bool GameValid(string gameData, out uint index) {
		string[] input = gameData.Split(';');
		string game = Regex.Match(input[0], GAME_REX).ToString();
		index = GetNum(game);
		
		if (settings.print)
			Console.Out.Write($"game {index}\n\t");
		
		for (int i = 0; i < input.Length; i++) {
			if (!ColorInRange(Color.red, input[i]) ||
			    !ColorInRange(Color.green, input[i]) ||
			    !ColorInRange(Color.blue, input[i])) {
				
				index = 0;
				if (settings.print)
					Console.Out.Write("\n\tfailed\n\n");
				
				return false;
			}
			
			if (settings.print)
				Console.Out.Write($";\n\t");
		}
		
		if (settings.print)
			Console.Out.Write("passed\n\n");
		return true;
	}
	
	private bool ColorInRange(Color c, string data) {
		MatchCollection mc = Regex.Matches(data, COL_REX[(int)c]);
		uint value = 0;
		for (int i = 0; i < mc.Count; i++) {
			value += GetNum(mc[i].ToString());
		}
		
		if (settings.print) {
			string log = $"{c}: {value}";
			if (c != Color.blue) {
				log += ", ";
			}
			Console.Out.Write(log);
		}
		
		return value <= MAX_VALS[(int)c];
	}
#endregion
#region BSide

	private uint PowerOfMinGameValue(string gameData) {
		string[] input = gameData.Split(';');
		string game = Regex.Match(input[0], GAME_REX).ToString();
		
		if (settings.print)
			Console.Out.Write($"game {GetNum(game)}\n");
		
		//max val of the minvals
		uint maxR = 0;
		uint maxG = 0;
		uint maxB = 0;
		uint val = 0;
		for (int i = 0; i < input.Length; i++) {
			val = GetMinCount(Color.red, input[i]);
			if (val >= maxR)
				maxR = val;
			val = GetMinCount(Color.green, input[i]);
			if (val >= maxG)
				maxG = val;
			val = GetMinCount(Color.blue, input[i]);
			if (val >= maxB)
				maxB = val;
		}
		
		Console.Out.Write($"\tr:{maxR},\n\tg:{maxG},\n\tb:{maxB},\n\tprod:{maxR * maxG * maxB}.\n");
		return maxR * maxG * maxB;
	}

	private uint GetMinCount(Color c, string data) {
		MatchCollection mc = Regex.Matches(data, COL_REX[(int)c]);
		if (mc.Count == 0) {
			return 0;
		}
		uint min = uint.MaxValue;
		uint num;
		
		for (int i = 0; i < mc.Count; i++) {
			num = GetNum(mc[i].ToString());
			if (num < min) {
				min = num;
			}
		}
		
		return min;
	}
#endregion

	private enum Color {
		red = 0,
		green = 1,
		blue = 2
	}
}