#include <iostream>
#include <vector>
#include <string>
#include <memory>
#include <stdexcept>

using namespace std;

bool try_parse(string* input, int* out) {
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

vector<int> two_sum(vector<int> nums, int target) {
    const size_t size = nums.size();

    for (size_t i = 0; i < size; i++) {
        for (size_t j = 0; j < size; j++) {
            if (i == j) continue;

            if (nums[i] + nums[j] == target) {
                return {i, j};
            }
        }
    }

    return {0, 0};
}

void print_array(vector<int>* array, string seperator = ",") {
    const size_t size = array->size();
    
    string output = "[";
    for (size_t i = 0; i < size; i++) {
        output += to_string((*array)[i]) + seperator;
    }

    if (size != 0) {
        output = output.substr(0, output.length()-seperator.length());
    }
    output += "]";

    cout << output;
}

int main() {  
    cout << "this is my solution for leetcode problem \"1. Two Sum\"\n(read more: https://leetcode.com/problems/two-sum/description/)\n" << endl;
    cout << "reading input array, type \"done\" to exit loop\n" << endl;
    
    vector<int> nums;
    int target;
    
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

    cout << "\nenter target sum:" << endl;
    while (getline(cin, input)) {
        sucessful_parse = try_parse(&input, &parsed);
        
        if (sucessful_parse) {
            target = parsed;
            break;
        }
    }   
    
    vector<int> result = two_sum(nums, target);

    cout << endl;
    if (result != vector<int>{0,0}) {
        print_array(&result);
    }
    else {
        printf("no results found for target sum %i", target);
    }
    cout << endl;

    return 0;
}