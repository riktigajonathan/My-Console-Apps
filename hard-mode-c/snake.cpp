#include <array>
#include <cstdint>
#include <fcntl.h>
#include <iostream>
#include <termios.h>
#include <unistd.h>
#include <string>
#include <vector>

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

void set_cursor(int x, int y) {
    std::cout << "\033[" << (y + 1) << ";" << (x + 1) << "H";
}

void set_cursor_visible(bool visible) {
    std::cout << (visible ? "\033[?25h" : "\033[?25l") << std::flush;
}

// --- everything above this line is external libraries ---

using namespace std;

const int width = 10;
const int height = 10;

struct vec2 {
    int x = 0;
    int y = 0;

    vec2 add(vec2 target) {
        return vec2 {x + target.x, y + target.y};
    }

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

class Canvas {
    public:
        vector<tile*> tiles;
        vector<tile*> owned_tiles;

        ~Canvas() {
            clear_tiles();
        }

        void clear_tiles() {
            for (tile* t : owned_tiles) {
                delete t;
            }
            owned_tiles.clear();
            tiles.clear();
        }

        vec2 size = {0, 0};

        void init(int _width, int _height, char visual = '.') {
            clear_tiles();
            size = {_width, _height};

            for (int y = 0; y < _height; y++) {
                for (int x = 0; x < _width; x++) {
                    tile* t = new tile{{x, y}, visual};
                    owned_tiles.push_back(t);
                    tiles.push_back(t);
                }
            }
        }

        void draw() {
            for (tile* t : tiles) {
                // times x by 2 because of char aspect ratio being 1:2
                set_cursor(t->position.x*2, t->position.y);
                cout << t->visual;
            }
            set_cursor(0, size.y);
            cout << "press 'q' to quit" << flush;
        }

        void add_tile(tile* t) {
            tiles.push_back(t);
        }

        void remove_tile(tile* t) {
            for (size_t i = 0; i < tiles.size(); ++i) {
                if (tiles[i] == t) {
                    tiles.erase(tiles.begin() + static_cast<long>(i));
                    return;
                }
            }
        }
};

class Snake {
    public:
        vector<tile*> tiles;
        Canvas* linked_canvas = nullptr;
        bool alive = true;

        vec2 direction = {1, 0};

        ~Snake() {
            clear_tiles();
        }

        void clear_tiles() {
            for (tile* t : tiles) {
                delete t;
            }
            tiles.clear();
        }

        void init(int start_length = 3) {
            unlink_from_canvas(linked_canvas);
            clear_tiles();
            tiles.reserve(start_length);
            for (int i = 0; i < start_length; i++) {
                add_tile(tile{{i, 0}, 'O'});
            }
        }

        void change_dir(vec2 new_dir) {
            if (!new_dir.is_equal(direction.invert())) {
                direction = new_dir;
            }
        }

        void link_to_canvas(Canvas* canvas) {
            linked_canvas = canvas;
            if (linked_canvas == nullptr) return;
            for (tile* t : tiles) {
                linked_canvas->add_tile(t);
            }
        }

        void unlink_from_canvas(Canvas* canvas) {
            if (canvas == nullptr) return;
            for (tile* t : tiles) {
                canvas->remove_tile(t);
            }
            if (canvas == linked_canvas) {
                linked_canvas = nullptr;
            }
        }

        void add_tile(tile t) {
            tile* ptr = new tile(t);
            tiles.push_back(ptr);
            if (linked_canvas != nullptr) {
                linked_canvas->add_tile(ptr);
            }
        }

        void move() {
            if (!tiles.empty()) {
                tile new_tile = *tiles[tiles.size() - 1];
                new_tile.position = new_tile.position.add(direction);

                if (!is_within_canvas(&new_tile.position)) {
                    alive = false;
                    return;
                }
                add_tile(new_tile);

                tile* old_tail = tiles.front();
                if (linked_canvas != nullptr) {
                    linked_canvas->remove_tile(old_tail);
                }
                delete old_tail;
                tiles.erase(tiles.begin());

                if (body_at_pos(new_tile.position)) {
                    alive = false;
                    return;
                }
            }
        }

    private:
        bool is_within_canvas(vec2 *pos) {
            const vec2 size = linked_canvas->size;
            return (pos->x >= 0 && pos->y >= 0 && pos->x < size.x && pos->y < size.y);
        }

        bool body_at_pos(vec2 pos) {
            // ignore last position (head)
            for (int i = 0; i < tiles.size()-1; i++) {
                if (tiles[i]->position.is_equal(pos)) return true;
            }
            return false;
        }
};

// in microseconds
useconds_t move_delay = 100000;

int main() {
    TerminalInput input;

    Snake snake;
    Canvas canvas;

    canvas.init(width, height);
    set_cursor_visible(false);

    snake.init(5);
    snake.link_to_canvas(&canvas);

    while (snake.alive) {
        input.poll();
        
        if (input.was_key_pressed('w')) {
            snake.change_dir({0,-1});
        } else if (input.was_key_pressed('a')) {
            snake.change_dir({-1,0});
        } else if (input.was_key_pressed('s')) {
            snake.change_dir({0,1});
        } else if (input.was_key_pressed('d')) {
            snake.change_dir({1,0});
        } else if (input.was_key_pressed('q')) {
            break;
        }
        snake.move();

        canvas.draw();

        usleep(move_delay);
    }

    set_cursor_visible(true);
    return 0;
}