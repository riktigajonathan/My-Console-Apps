#include <array>
#include <cstdint>
#include <fcntl.h>
#include <iostream>
#include <termios.h>
#include <unistd.h>
#include <string>
#include <vector>
#include <cstdlib>
#include <ctime>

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

void clear_console() {
    std::cout << "\033[2J" << std::flush;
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
        // in microseconds
        useconds_t move_delay = 160000;
        int score = 0;

        // sorry for putting this here
        vector<tile*> apples;
        int apple_count = 3;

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
            for (tile* a : apples) {
                linked_canvas->add_tile(a);
            }
        }

        void unlink_from_canvas(Canvas* canvas) {
            if (canvas == nullptr) return;
            for (tile* t : tiles) {
                canvas->remove_tile(t);
            }
            for (tile* a : apples) {
                canvas->remove_tile(a);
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

                tile* colliding_apple = apple_at_pos(new_tile.position);
                if (colliding_apple == nullptr) {
                    tile* old_tail = tiles.front();
                    if (linked_canvas != nullptr) {
                        linked_canvas->remove_tile(old_tail);
                    }
                    delete old_tail;
                    tiles.erase(tiles.begin());
                } else {
                    if (linked_canvas != nullptr) {
                        linked_canvas->remove_tile(colliding_apple);
                    }
                    for (tile* a : apples) {
                        if (a == colliding_apple) {
                            // erase matching pointer below
                        }
                    }
                    for (size_t i = 0; i < apples.size(); ++i) {
                        if (apples[i] == colliding_apple) {
                            apples.erase(apples.begin() + static_cast<long>(i));
                            break;
                        }
                    }
                    delete colliding_apple;
                    add_apple();
                    score++;
                }

                if (body_at_pos(new_tile.position)) {
                    alive = false;
                    return;
                }
            }
        }

        void update_apples() {
            while (apples.size() < apple_count) {
                add_apple();
            }
        }

        void add_apple() {
            if (linked_canvas == nullptr) return;
            tile* ptr = get_new_apple();
            apples.push_back(ptr);
            if (linked_canvas != nullptr) {
                linked_canvas->add_tile(ptr);
            }
        }

        tile* get_new_apple() {
            return new tile({{rand() % linked_canvas->size.x, rand() % linked_canvas->size.y}, '*'});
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

        tile* apple_at_pos(vec2 pos) {
            for (int i = 0; i < apples.size(); i++) {
                if (apples[i]->position.is_equal(pos)) return apples[i];
            }
            return nullptr;
        }
};

void countdown(int from = 3) {
    for (int i = 3; i > 0; i--) {
        cout << "starting in " << i << "...\n";
        sleep(1);
    }
}

int main() {
    start:;
    srand(static_cast<unsigned>(time(nullptr)));
    {
        TerminalInput input;

        Snake snake;
        Canvas canvas;

        canvas.init(width, height);
        set_cursor_visible(false);
        clear_console();

        snake.init();
        snake.link_to_canvas(&canvas);

        canvas.draw();
        set_cursor(0, canvas.size.y);
        countdown(3);
        clear_console();

        while (snake.alive) {
            input.poll();
            
            snake.update_apples();

            if (input.was_key_pressed('w')) {
                snake.change_dir({0,-1});
            } else if (input.was_key_pressed('a')) {
                snake.change_dir({-1,0});
            } else if (input.was_key_pressed('s')) {
                snake.change_dir({0,1});
            } else if (input.was_key_pressed('d')) {
                snake.change_dir({1,0});
            }
            snake.move();

            canvas.draw();
            set_cursor(0, canvas.size.y);
            cout << "score: " << snake.score << flush;

            usleep(snake.move_delay);
        }
        set_cursor_visible(true);

        cout << "\n\nyou died! 'r' to restart" << endl;
    }

    string choice;
    getline(cin, choice);
    if (choice.length() > 0 && (choice[0] == 'R' || choice[0] == 'r')) goto start;

    return 0;
}