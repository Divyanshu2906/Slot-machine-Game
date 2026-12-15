Slot Machine Game

A simple 3-reel slot machine I made in Unity 6 for the Unity Slot Game assignment.

Play it here: https://divyanshu2906.github.io/Slot-machine-Game/

How it works

Pick a bet (10, 50 or 100) and hit SPIN. If all three symbols on the middle row match, you win. You start with 1000 credits.

You can spin by clicking the SPIN button, clicking the red ball on the lever, or pressing Space. The X button in the corner resets the game.

Payouts
Symbol	Pays (x bet)
7	100
BAR	25
Bell	10
Cherry	5

Rarer symbols show up less often, so the big payouts are harder to hit.

Extras I added
Two cherries on the first two reels pay half your bet
Jackpot message for triple 7
Lever animation when you spin
Winning symbols pulse and the win amount counts up
Popups for resetting the game and running out of credits
Running the build

Just open the link above. To run it locally, go into Build/WebGL, start a local server (for example python -m http.server) and open it in your browser. Double-clicking index.html won't work because of browser restrictions.

To open the project, use Unity 6 and load Assets/Scenes/Main.unity.

How I built it

The random result is picked first, and then the reels animate to show it. That way the animation never affects the outcome.

Each reel reuses 5 symbol slots that loop around, so nothing gets created while spinning. When a reel stops, the final symbols scroll in and settle with a small bounce.

I kept the game logic (wallet, payouts, random picker) in plain C# classes, separate from the UI code. Symbols and payouts are ScriptableObjects, so I can tweak the balance without touching code.

With the current weights the game pays back about 99% over time, and roughly 1 in 4 spins wins something.


Note: Play the game in fullscreen for the best experience
