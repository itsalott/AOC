#include "Solver.h"

Solver::Solver(Input* inp)
{
    this->input = inp;
}

Solver::~Solver()
{
    delete(input);
}

std::string Solver::GetInput(int lineId) const
{
    return input->GetData(lineId);
}

