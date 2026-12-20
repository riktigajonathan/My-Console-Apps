#include <iostream>
#include <vector>
#include <string>
#include <memory>

using namespace std;

bool try_parse(string* input, int* out) {
    try {
        *out = stoi(*input);
    }
    catch (const std::invalid_argument&) {
        return false;
    }
    return true;
}

int main() {
    vector<int> nums = {1, 3, 4};

    string input;
    int parsed = 0;
    bool sucessful_parse = false;
    do {
        getline(cin, input);

        sucessful_parse = try_parse(&input, &parsed);
    } while (!sucessful_parse);

    cout << parsed << endl;

    return 0;
}