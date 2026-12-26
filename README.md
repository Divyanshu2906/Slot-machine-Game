# Slot Machine Game

A simple 3-reel slot machine I made in Unity 6 


## How It Works
- Pick a bet (10, 50 or 100) and hit SPIN. If all three symbols on the middle row match, you win. You start with 1000 credits.
- You can spin by clicking the SPIN button or clicking the red ball on the lever.
- The X button in the corner resets the game.
- Rarer symbols show up less often, so the big payouts are harder to hit.

## Payouts
| Symbol | Pays (x bet) |
| --- | --- |
| 7 | 100 |
| BAR | 25 |
| Bell | 10 |
| Cherry | 5 |

## Features
- Two cherries on the first two reels pay half your bet
- Jackpot message for triple 7
- Lever animation when you spin
- Winning symbols pulse and the win amount counts up
- Popups for resetting the game and running out of credits



## How I Built It
- The random result is picked first, and then the reels animate to show it. That way the animation never affects the outcome.
- Each reel reuses 5 symbol slots that loop around, so nothing gets created while spinning. When a reel stops, the final symbols scroll in and settle with a small bounce.
- I kept the game logic (wallet, payouts, random picker) in plain C# classes, separate from the UI code. Symbols and payouts are ScriptableObjects, so I can tweak the balance without touching code.
- With the current weights the game pays back about 99% over time, and roughly 1 in 4 spins wins something.

## Built With
- Unity 6
- C#

**Web build:** https://divyanshu-khoiya29.itch.io/slot-machine-game

**Gameplay video:** https://youtu.be/Q6NLC0KyHI8


## Screenshots

<img width="1917" height="1078" alt="Screenshot 2026-12-26 153845" src="https://github.com/user-attachments/assets/1ee3bae8-3cc3-40c9-84d2-901b178358e4" />

