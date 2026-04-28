#pragma once
#include <string>
#include <vector>

class Input
{
public:
    enum Config
    {
        Test_A,
        Test_B,
        Live
    };
    
    Input(int index, Config cfg);
    ~Input();
    
    std::string GetData(unsigned int i);
    size_t GetDataSize() const;
    
private:
    std::vector<std::string> data;
    
    std::string dataPath;

    static std::string GetDataPath(int index, Config cfg);
    static std::vector<std::string> ReadData(std::string path);
};
