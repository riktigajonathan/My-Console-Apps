#include <array>
#include <cstdint>
#include <fcntl.h>
#include <iostream>
#include <termios.h>
#include <unistd.h>
#include <string>

class TerminalInput {
public:
    TerminalInput() {
        tcgetattr(STDIN_FILENO, &orig_termios_);
        orig_flags_ = fcntl(STDIN_FILENO, F_GETFL, 0);

        termios raw = orig_termios_;
        raw.c_lflag &= static_cast<tcflag_t>(~(ICANON | ECHO));
        raw.c_cc[VMIN] = 0;
        raw.c_cc[VTIME] = 0;
        tcsetattr(STDIN_FILENO, TCSANOW, &raw);

        fcntl(STDIN_FILENO, F_SETFL, orig_flags_ | O_NONBLOCK);
    }

    ~TerminalInput() {
        tcsetattr(STDIN_FILENO, TCSANOW, &orig_termios_);
        if (orig_flags_ != -1) {
            fcntl(STDIN_FILENO, F_SETFL, orig_flags_);
        }
    }

    TerminalInput(const TerminalInput&) = delete;
    TerminalInput& operator=(const TerminalInput&) = delete;

    void poll() {
        pressed_this_tick_.fill(false);

        uint8_t buf[64];
        while (true) {
            ssize_t n = read(STDIN_FILENO, buf, sizeof(buf));
            if (n <= 0) break;

            for (ssize_t i = 0; i < n; ++i) {
                pressed_this_tick_[buf[i]] = true;
            }
        }
    }

    // True only if this byte arrived during the most recent poll().
    bool was_key_pressed(uint8_t key) const {
        return pressed_this_tick_[key];
    }

private:
    termios orig_termios_{};
    int orig_flags_{-1};
    std::array<bool, 256> pressed_this_tick_{};
};

// --- everything above this line is external libraries ---

using namespace std;

struct vec2 {
    int x = 0;
    int y = 0;

    vec2 invert() {
        return vec2 {-x, -y};
    }

    bool is_equal(vec2 target) {
        return (target.x == x && target.y == y);
    }

    string to_string() {
        return "{" + std::to_string(x) + ", " + std::to_string(y) + "}";
    }
};

struct tile {
    vec2 position = {0, 0};
    char visual = '.';
};

class Snake {
    public:
        vec2 position = {0, 0};
        vec2 direction = {1, 0};

        void change_dir(vec2 new_dir) {
            if (!new_dir.is_equal(direction.invert())) {
                direction = new_dir;
            }
        }
};

const int width = 10;
const int height = 10;

// in microseconds
useconds_t move_delay = 160000;

int main() {
    TerminalInput input;
    Snake snake;

    while (true) {
        input.poll();
        
        if (input.was_key_pressed('w')) {
            snake.change_dir({0,1});
        } else if (input.was_key_pressed('a')) {
            snake.change_dir({-1,0});
        } else if (input.was_key_pressed('s')) {
            snake.change_dir({0,-1});
        } else if (input.was_key_pressed('d')) {
            snake.change_dir({1,0});
        } else if (input.was_key_pressed('q')) {
            break;
        }
        
        usleep(move_delay);
    }

    return 0;
}