#pragma once
#include "Base/Solver.h"

class HistorianHysteriaSolver : public Solver
{
public:
    HistorianHysteriaSolver(const Input& input);
    
    std::string Solve() override;
protected:
    std::vector<int> _left;
    std::vector<int> _right;
};
