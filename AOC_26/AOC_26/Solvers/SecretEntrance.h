#pragma once
#include "Base/Solver.h"

class SecretEntrance : public Solver
{
public:
    SecretEntrance(Input* inp, int dialStart, bool countPasses);

    std::string Solve() override;
    
private:
    // total available positions on the dial (0 through 99)
    const int modulo = 100;

    int dialStart;
    int dial;
    bool countPasses;

    int GetStep(unsigned int i) const;
};
