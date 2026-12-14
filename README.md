# Unity Slot Machine Game

A modular, Object-Oriented 2D Slot Machine game built in **Unity 6 (`6000.7.0f1`)** with smooth reel animations, fair weighted RNG, configurable ScriptableObject paytables, and bonus features.

---

## 🎮 Game Overview

- **Core Gameplay:** 3-reel classic slot machine where players place bets, spin the reels, and win credits when all payline symbols match.
- **Smooth Reel Animations:** Continuous vertical symbol recycling with staggered reel stops and a cubic ease-out overshoot settle for crisp alignment.
- **Fair & Unpredictable RNG:** Decoupled `IRNGProvider` using cumulative weight sampling (`WeightedRNGProvider`).
- **Configurable Economy:** `SlotMachineConfig` and `SymbolData` ScriptableObjects allow tuning symbol weights, multipliers, bet steps, and spin timing without touching code.

---

## ✨ Bonus Features

1. **Near-Miss Suspense Slowdown:** When Reel 1 and Reel 2 match (or include a `Wild`), Reel 3 extends its spin with a dramatic suspense lighting chase and marquee prompt (`SO CLOSE! ONE MORE FOR THE WIN!`).
2. **2-of-a-Kind Consolation Payout:** Matching the first two reels awards a `0.5×` bet consolation payout (scaled by the Free Spin multiplier when active).
3. **Scatter Free Spins:** Landing 2+ `BonusScatter` (Lucky 7) symbols awards **5 Free Spins** with a **2× Win Multiplier**.
4. **Wild Symbol Substitution:** Supported in `StandardPayoutEvaluator` (`SymbolCategory.Wild` substitutes for any standard symbol).
5. **Auto-Spin & Casino Polish:** Toggleable Auto-Spin, animated `JackpotPopupView`, gold-trimmed HUD plaques, and event-driven `CasinoLightingController` (ambient glow, payline highlight, and marquee chase bulbs).

---

## 📁 Project Structure

```text
Assets/
├── Animations/          # Win highlights, button & reel animations
├── Prefabs/             # Reel, SymbolCell, and UI prefabs
├── Scenes/              # Main game scene(s)
├── Scripts/
│   ├── Audio/           # AudioManager (event-driven SFX)
│   ├── Core/            # SlotMachineController & state machine
│   ├── Data/            # SymbolData & SlotMachineConfig ScriptableObjects
│   ├── Payouts/         # IPayoutEvaluator, StandardPayoutEvaluator, SpinResult
│   ├── RNG/             # IRNGProvider & WeightedRNGProvider
│   ├── Reels/           # Reel & ReelSymbolView animation logic
│   ├── UI/              # UIManager, CasinoBannerAnimator, CasinoLightingController, JackpotPopupView
│   └── Editor/          # SlotMachineSceneSetup (one-click scene & asset builder)
├── Sounds/              # Spin, reel stop, win, and bonus SFX
└── UI/                  # Imported sprites, backgrounds, and symbol art
Build/
└── WebGL/               # Compiled WebGL build output
```

---

## 🧠 Thought Process & OOP Architecture

- **Separation of Concerns (MVC / Event-Driven):** `SlotMachineController` owns the spin state machine (`Idle` → `Spinning` → `Evaluating`), credits, and bets. It communicates with `UIManager` and `AudioManager` purely via C# events (`OnCreditsChanged`, `OnSpinStarted`, `OnSpinCompleted`, etc.).
- **Strategy Pattern for RNG & Payouts:** Both `IRNGProvider` and `IPayoutEvaluator` are interfaces, making the outcome math and win rules easy to unit test or extend (e.g., adding multi-payline evaluation later) without modifying `SlotMachineController`.
- **Data-Driven Design:** Using `ScriptableObject` assets (`SymbolData`, `SlotMachineConfig`) keeps balancing and art swaps designer-friendly.
- **Pre-Determined Outcome + Visual Settle:** The RNG determines each reel's target symbol at spin start, and `Reel` handles smooth scrolling before settling cleanly on the target symbol—preventing physics/frame-rate drift from ever misaligning symbols.

---

## 🌐 Instructions to Run WebGL Build

Once the WebGL build is generated into `Build/WebGL/`:

1. **Do not open `index.html` via `file://`** (browsers block compressed WebGL `.wasm`/`.data` fetches over `file://`).
2. Serve the `Build/WebGL/` folder using any local HTTP server, for example:
   ```bash
   cd Build/WebGL
   python -m http.server 8000
   ```
3. Open `http://localhost:8000` in your browser.
4. *(Optional)* Enable **GitHub Pages** on your repository pointing to `/Build/WebGL` or host it on itch.io.
