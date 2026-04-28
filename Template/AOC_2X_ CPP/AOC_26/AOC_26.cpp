#include <iostream>

#include "Input.h"
#include "Solvers/HistorianHysteriaSolver.h"

int main(int argc, char* argv[])
{
    Input i(1, Input::Test_A);
    Solver* solver = new HistorianHysteriaSolver(i);

    std::cout << solver->Solve();
    
    return 0;
}


