using System.Diagnostics;
using AOC_23;

Stopwatch sw = Stopwatch.StartNew();
Solver s = GetSolver(2);
Console.WriteLine(s.Solve());
Console.WriteLine($"Solved in: {sw.Elapsed.Milliseconds} ms");

Solver GetSolver(int index) {
	Solver.SolverSettings settings = new Solver.SolverSettings(index, Solver.SolveType.Solve, Solver.Version.B, true, true);
	
	switch (index) {
		case 1:
			return new Trebuchet(settings);
		case 2:
			return new CubesInTheBag(settings);
		default:
			Console.WriteLine($"ERROR: Could not find solver for {index}");
			return null;
	}
}