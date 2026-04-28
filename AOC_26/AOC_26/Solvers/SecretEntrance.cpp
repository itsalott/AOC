#include "SecretEntrance.h"

#include <iostream>
#define PRINT

SecretEntrance::SecretEntrance(Input* inp, int dialStart, bool countPasses) : Solver(inp) {
    this->dialStart = dialStart;
    dial = dialStart;
    this->countPasses = countPasses;
}

std::string SecretEntrance::Solve() {
#ifdef PRINT
    std::cout << "Solve, dial start: " << dialStart << '\n';
    std::cout << "Input of size: " << input->GetDataSize() << '\n';
#endif
    
    unsigned int zeroCount = 0;
    int step;
    int correctedStep;
    int increment;
    bool ticked;
    for (size_t i = 0; i < input->GetDataSize(); i++) {
        ticked = false;
        step = GetStep(i);
        increment = 0;

        if (abs(step) > modulo) {
            increment += abs(step) / modulo;
            correctedStep = step % modulo;
        } else {
            correctedStep = step;
        }

        int n = dial + correctedStep;
                
        if (n >= modulo || n < 0) {
            if (dial != 0 && countPasses) {
                increment++;
                ticked = true;
            }
            
            n = (dial + modulo + correctedStep) % modulo;
        }
        else if (n == 0) {
            increment++;
            ticked = true;
            n = 0;
        }

#ifdef PRINT
        std::cout << "start:\t " << dial << " \tmove:\t " << step << " \tincrement:\t " << increment << '\n';
#endif

        dial = n;
        zeroCount += increment;
    }
    
    return std::to_string(zeroCount);
}

int SecretEntrance::GetStep(const unsigned i) const {
    const std::string input = this->input->GetData(i);

    const int sign = input[0] == 'L'? -1 : 1;
    const int val = std::stoi(input.substr(1));

    return val * sign;
}
