#include <iostream>
#include <vector>
#include <string>
#include <memory>
#include <stdexcept>

using namespace std;

bool try_parse(string* input, int* out) {
    if (!input || !out) {
        return false;
    }

    try {
        *out = stoi(*input);
        return true;
    }
    catch (const invalid_argument&) {
        return false;
    }
    catch (const out_of_range&) {
        return false;
    }
}

int main() {  
    cout << "this is my solution for leetcode problem \"1. Two Sum\"\n(read more: https://leetcode.com/problems/two-sum/description/)\n" << endl;
    cout << "reading input array, type \"done\" to exit loop\n" << endl;
    
    vector<int> nums;
    
    string input;
    int parsed = 0;
    bool sucessful_parse = false;

    while (getline(cin, input)) {
        sucessful_parse = try_parse(&input, &parsed);
        
        if (sucessful_parse) {
            nums.push_back(parsed);
        }
        else if (input == "done") {
            break;
        }
    }

    cout << parsed << endl;

    return 0;
}