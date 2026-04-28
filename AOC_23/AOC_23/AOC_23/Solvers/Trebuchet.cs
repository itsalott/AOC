#define PRINT

using System.Text.RegularExpressions;
namespace AOC_23;

public class Trebuchet : Solver {
	private const string NUM_RX = "[0-9]";
	private readonly string[] LITERALS = new[] {"", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
	public Trebuchet(SolverSettings settings) : base(settings) { }
	
	protected override string SolveProblem() {
		long total = 0;
		long a;
		
		for (int i = 0; i < input.Length; i++) {
			a = ProcessLine(input[i]);
			
			if(settings.print)
				Console.Out.WriteLine($"answer for line {i + 1} is {a}");
			
			total += a;
		}

		return total.ToString();
	}

	private long ProcessLine(string data) {
		//numeral values
		MatchCollection col = Regex.Matches(data, NUM_RX);
		
		string first = "";
		string second = "";
		int start = data.Length - 1;
		int end = 0;

		if (col.Count > 0) {
			first = col[0].ToString();
			start = col[0].Index;
			second = col[^1].ToString();
			end = col[^1].Index;
		}
		
		//literals
		if (settings.version == Version.B) {
			if (HasLiteralFWD(data.Substring(0, start), out int value)) {
				first = value.ToString();
			}

			if (HasLiteralBWD(data.Substring(end + 1), out value)) {
				second = value.ToString();
			}
		}

		return long.Parse(first + second);
	}

	private bool HasLiteralFWD(string data, out int value) {
		int[] litCount = new int[LITERALS.Length];
		
		for (int i = 0; i < data.Length; i++) {
			for (int j = 1; j < LITERALS.Length; j++) {
				if (data[i] == LITERALS[j][litCount[j]]) {
					litCount[j]++;

					if (litCount[j] >= LITERALS[j].Length) {
						value = j;
						return true;
					}
				}
				else if (data[i] == LITERALS[j][0]) {
					litCount[j] = 1;
				}
				else {
					litCount[j] = 0;
				}
			}
		}
		
		value = 0;
		return false;
	}
	
	private bool HasLiteralBWD(string data, out int value) {
		int[] litCount = new int[LITERALS.Length];
		string[] litBug = new string[LITERALS.Length];

		char input, liter;
		for (int i = data.Length - 1; i >= 0; i--) {
			input = data[i];
			
			for (int j = 1; j < LITERALS.Length; j++) {
				liter = LITERALS[j][^(litCount[j] + 1)];
				if (data[i] == LITERALS[j][^(litCount[j] + 1)]) {
					litCount[j]++;
					litBug[j] += liter;

					if (litCount[j] >= LITERALS[j].Length) {
						value = j;
						return true;
					}
				}
				else if (data[i] == LITERALS[j][^1]) {
					litCount[j] = 1;
				}
				else {
					litCount[j] = 0;
				}
			}
		}
		
		value = 0;
		return false;
	}
}