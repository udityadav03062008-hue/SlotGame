# Unity Slot Game

## Game Overview

This is a simple 3-reel slot machine game made in Unity. The player starts
with 500 credits and picks a bet of 10, 50 or 100, by either raising or lowering the bets . After pulling the lever, the reels spin and stop one by one. If all three symbols on the middle row are the same, the player wins more credits else he loses the Bet. If the credits run out, a popup asks whether to play again Or not.


## How to Run the WebGL Build

Option 1: Play online (paste this link)

https://udityadav03062008-hue.github.io/SlotGame/Build/WebGL/

Option 2: Run locally with Python

1. Download or clone this repository.
2. Open a terminal inside the `Build/WebGL` folder.
3. Run `python -m http.server 8000` (Python must be installed).
4. Open http://localhost:8000 in a browser.

Option 3: Run from Unity

Open the project in Unity, go to
File > Build Profiles > Web, and click Build And Run.


## Features (+ bonus features)

- 3-reel slot machine with 4 symbols: Seven, Cherry, Bell and BAR

- Weighted random results: rarer symbols        appear less often and pay more.The result is chosen before the reels start, and the animation only shows it

- Win when all three symbols on the middle row match

- Payouts based on the bet and the symbol

- Three bet sizes (10, 50, 100),changed    with arrow buttons

- A lever that moves when pulled

- Reels that stop one by one, with a small bounce at the end

- Messages above the machine that show wins and losses

- A "Play again?" popup when the credits run out


## Payouts
| Symbol | Chance per reel | Pays (x bet) |
|---|---|---|
| Cherry | 35%             | 7x           |
| Bell   | 30%             | 10x          |
| BAR    | 23%             | 18x          |
| Seven  | 12%             | 50x          |

## Thought Process / Approach

### 1. Planning the game

**Concept:** The idea was to make a simple betting game. The player spends
some credits to spin, and then either wins more or loses them.

**Approach:** First, the game needed clear rules. It was kept small: three
reels, four symbols and one line in the middle. If all three symbols match,
the player wins. This made the rules easy to code and easy to test. The work
was then split into steps: put the images on screen, make the buttons, and
write the scripts.


### 2. Putting the images on screen

**Concept:** The images were given separately, so they had to be stacked to
make the machine.

**Approach:** A screen was made for the game and the images were placed one
over another. At the back is the background, then the reel strips, then the
symbols, and in front the machine body and the lever. Because the machine
body is in front, the symbols only show inside its windows. A mask was also
set on each reel so nothing shows outside the window.


### 3. Making the buttons and text

**Concept:** The player needs a way to play and to see what is going on.

**Approach:** An invisible button was made on top of the lever to start the
spin, with two arrow buttons to lower or raise the bet. A popup with Yes and
No buttons was added for when the credits run out. Text shows the credits,
the bet and the result message.


### 4. Choosing the result

**Concept:** The result should be random, and the rare symbols should pay
more.

**Approach:** Each symbol is a small data file with its picture, its chance
and its payout. A script picks the symbols using these chances. The game
decides the result first, and then the reels spin to show it. This way the
animation can never change the result.


### 5. Spinning the reels

**Concept:** The reels should look smooth and stop on the symbols that were
chosen.

**Approach:** Each reel has four images that move down. When one goes below
the window, it jumps back to the top with a new picture, so the reel looks
endless. It starts slow, speeds up, and slows down before stopping. The
chosen symbol is placed so that it stops in the middle. The reels stop one
by one from left to right, with a small bounce at the end.


### 6. Lever, bets and payouts

**Concept:** Everything has to work together in the right order.

**Approach:** When the lever is pulled, the game checks if the player has
enough credits and takes the bet. After the reels stop, it checks if all
three symbols match. If they do, the player gets the bet multiplied by that
symbol's payout. If the credits are too low for the smallest bet, the Play
again popup appears.


## Future Improvements
Ideas that could be added with more time:

- **Win effects:** coins falling and confetti bursting on a win, with a bigger
  effect for a Seven or a big payout.
  
- **Reactive background:** small animated pictures behind the machine that
  change with the game. A calm look while idle, an excited one while the reels
  spin, a happy one on a win and a sad one on a loss.
  
- **Better text:** a styled font with glow or outline, and text that pops or
  pulses when the player wins.
  
- **Sound:** spinning, reel stop, win and lose sounds, plus background music
  with a mute button.
  
- **On-screen paytable:** a small panel showing what each combination pays.
 
- **Winning line highlight:** a glow around the middle row when the symbols
  match.
  
- **More symbols and paylines:** extra symbols, a Wild symbol and a bonus
  round such as free spins.
  
- **Saved progress:** keeping the credits when the game is closed, so the
  player can continue later.
  
- **Mobile support:** a layout that fits phone screens and works with touch.
