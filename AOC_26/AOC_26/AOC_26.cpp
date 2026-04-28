#include <iostream>
#include "Input.h"
#include "Solvers/SecretEntrance.h"

class Solver;

int main(int argc, char* argv[])
{
    Input* i = new Input(1, Input::Live);
    Solver* solver = new SecretEntrance(i, 50, true);

    std::cout << solver->Solve();
    
    return 0;
}
