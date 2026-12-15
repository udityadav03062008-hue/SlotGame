# Unity Slot Game

## Overview
A 3-reel, single-payline slot machine. Start with 500 credits, bet 10, 50 or 100,
and win when all three reels show the same symbol.

## Run the WebGL build
From the repository root run `python -m http.server 8000`, then open
http://localhost:8000/Build/WebGL/

## Payouts
| Symbol | Weight | Pays (x bet) |
|---|---|---|
| Cherry | 35 | 7 |
| Bell | 30 | 10 |
| BAR | 23 | 18 |
| Seven | 12 | 50 |

Theoretical return to player is about 88%; about 8% of spins win.

## Bonus features
Selectable bet, animated lever, play-again popup.

## Approach
- A weighted RNG fixes the result before the animation; reels only display it.
- Symbols are ScriptableObjects, so odds and payouts change without code.
- Game flow, reel animation, payout rules and UI are separate classes.

## Scene setup
Import the PNGs as Sprite (2D and UI). Slice the three button sheets (4 rows each)
and Yes_No_Btn in the Sprite Editor. Canvas: Scale With Screen Size, 1920x1080.
Background: bg_gradient, stretched. Create an empty "Machine" (816x624, scale 1.7)
and add these children in this order (all anchored to the centre):

1. slot-machine5 (816x624): reel backgrounds.
2. Three reels at (-125,-39), (5,-39), (135,-39), size 108x210, each with `Reel`,
   `RectMask2D` and 4 child Images (96x96) assigned to `cells`.
3. slot-machine4 (816x624): cabinet, its windows are transparent.
4. Lever: slot-machine2 (816x624) with `Lever`; up = slot-machine2, down =
   slot-machine3. Turn Raycast Target off on all the full-size images.
5. A transparent Button over the lever knob at (311,-30), size 100x100.

Outside Machine: credits, bet and message texts (Middle_box as backing), the two
arrow buttons (Sprite Swap for the states), and a popup (popup.png) with a "Play
again?" text and Yes/No buttons, disabled by default.

Button events: lever = SlotMachine.Spin; arrows = SlotMachine.ChangeBet(-1 / 1);
Yes = SlotMachine.Restart; No = SlotUI.ShowPopup(false).

Create 4 Symbol assets (slot-symbol1 to 4) using the table above, and assign all
script references. Build WebGL into `Build/WebGL` with compression Disabled.
