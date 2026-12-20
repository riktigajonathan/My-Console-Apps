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
    vector<int> nums = {1, 3, 4};

    string input;
    int parsed = 0;
    bool sucessful_parse = false;

    while (getline(cin, input)) {
        sucessful_parse = try_parse(&input, &parsed);

        if (sucessful_parse) break;
    }

    cout << parsed << endl;
    
    return 0;
}