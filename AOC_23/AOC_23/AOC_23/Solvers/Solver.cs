namespace AOC_23;
using TextCopy;

public abstract class Solver {
	private const string INPUT_FOLDER = "/Input/";

	protected SolverSettings settings;
	
	protected string[] input;
	
	public Solver(SolverSettings settings) {
		this.settings = settings;
		
		input = ReadInput(settings.index);
	}

	private string[] ReadInput(int index) {
		string path = Environment.CurrentDirectory + INPUT_FOLDER;
		string postfix = "";
		if (settings.type == SolveType.Calibrate) {
			postfix = "t" + ((settings.version == Version.A) ? "a" : "b");
		}
		
		return File.ReadAllLines(path + index.ToString("00") + postfix + ".txt");
	}

	public string Solve() {
		string answer = SolveProblem();
		if (settings.clipboard) {
			ClipboardService.SetText(answer);
		}

		return answer;
	}
	
	protected abstract string SolveProblem();

	public struct SolverSettings(int index, SolveType type, Version version, bool print, bool clipboard) {
		public int index = index; 
		public SolveType type = type;
		public Version version = version;
		public bool print = print;
		public bool clipboard = clipboard;
	}

	public enum SolveType {
		Calibrate,
		Solve
	}

	public enum Version {
		A,
		B
	}
}