# SlotMachine

A compact three-reel slot game built with Unity 6.7 (6000.7.1f1), Universal 2D and the Unity UI system. The project targets WebGL and uses a 1280 × 720 landscape layout.

## Play

Open `Assets/Scenes/SampleScene.unity` in Unity and press Play. Click **SPIN** to play. Use **− BET** and **+ BET** to select 10, 50 or 100 credits. A spin costs the selected bet unless a free spin is available. Three matching symbols on the center payline award the configured multiplier. Two or more Free symbols award five free spins. Wild substitutes for any paying symbol.

## Rules

| Symbol | Weight | Three of a kind |
| --- | ---: | ---: |
| Wild | 2 | 50× bet |
| Seven | 2 | 20× bet |
| BAR | 3 | 12× bet |
| Bell | 4 | 10× bet |
| Cherry | 7 | 2× bet |
| Free | 2 | 5 free spins when 2+ land on the payline |

The starting wallet is 1,000 credits. Outcomes are selected independently with a weighted RNG. This is a demo game with virtual credits only.

## Project structure

- `Assets/Scripts/Core` — symbols and game configuration
- `Assets/Scripts/Logic` — symbol picker, win evaluator, payouts, wallet and free spins
- `Assets/Scripts/Reels` — reel stop animation
- `Assets/Scripts/UI` — runtime interface and game flow
- `Assets/Scripts/Audio` — generated spin and win tones
- `Assets/Art` — supplied PNG art (GIF and macOS metadata excluded)
- `Assets/Scenes`, `Assets/Prefabs`, `Assets/Animations`, `Assets/Sounds`, `Assets/UI` — project content locations
- `Build/WebGL` — WebGL output location

Each script contains one class with one focused responsibility. `GameConfig` contains the assignment defaults and can be made into a ScriptableObject asset from **Create → Slot Machine → Game Config**.

## WebGL build

In Unity, open **File → Build Profiles**, add/select **Web**, ensure `Assets/Scenes/SampleScene.unity` is enabled, then build to `Build/WebGL`. To run the output locally, serve that folder over HTTP (for example, `python -m http.server 8000` from `Build/WebGL`) and open `http://localhost:8000`. WebGL output cannot be launched reliably by opening the HTML file directly.

## Implementation approach

The weighted picker owns RNG selection; the win evaluator decides line matching and counts Free symbols; the payout calculator maps winning symbols to bet multipliers; the wallet and free-spin counter manage balances and bonus turns. The UI coordinates these small classes and animates each reel before displaying its already selected stop result.

## Build and production guide

See [SETUP_AND_PRODUCTION.md](SETUP_AND_PRODUCTION.md) for the creation steps, Editor checks, trial Web build, and production release checklist.

## RNG simulation

Tools/rng-simulation.py simulates one million paid spins using the configured weights and payout substitutions. Run with python Tools/rng-simulation.py. With seed 20261222, it reports a 13.8539% winning-spin rate and 80.0226% return on paid credits (free-spin awards are counted separately and their follow-up spins are not included in this return).

