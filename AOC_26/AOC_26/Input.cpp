#include "Input.h"
#include <iostream>
#include <direct.h>
#include <fstream>
#include <sstream>
#include <iomanip>

using namespace std;

Input::Input(int index, Config cfg)
{
    dataPath = GetDataPath(index, cfg);
    data = ReadData(dataPath);

    cout << "found file, it includes: " << data.size() << " data entries\n";
}

Input::~Input()
{
    data.clear();
}

std::string Input::GetData(unsigned int i) {
    return this->data[i];
}

size_t Input::GetDataSize() const {
    return data.size();
}

std::vector<std::string> Input::ReadData(std::string path)
{
    //opens file
    ifstream file(path);
    std::vector<string> data;
    
    if (!file.is_open())
    {
        cerr << "Failed to open file" << path << "!\n";
        return data;
    }
    
    std::string line;
    while(getline(file, line))
    {
        data.push_back(line);
    }
    
    file.close();
    return data;
}

std::string Input::GetDataPath(int index, Config cfg)
{
    //retrieve project directory
    std::string path = _getcwd(NULL, 0);
    if (path.empty())
    {
        cerr << "Error retrieving project root";
        return "";
    }

    //add input folder
    path += "/Input/";

    //add problem index
    std::stringstream ss;
    ss << std::setw(2) << std::setfill('0') << index;

    //add configuration
    path += ss.str();
    switch (cfg)
    {
    case Test_A:
        path += "ta";
        break;
    case Test_B:
        path += "tb";
        break;
    case Live:
        break;
    }

    //add extension
    path += ".txt";

    return path;
}

