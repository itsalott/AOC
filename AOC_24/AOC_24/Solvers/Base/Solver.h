#pragma once
#include "../../Input.h"
#include <string>

class Solver
{
public:
    Solver(Input inp);

    virtual ~Solver();

    virtual std::string Solve() = 0;

protected:
    std::string GetInput(int lineId) const;
    
private:
    Input* input;
};
