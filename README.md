# Unity Slot Machine Game

A modular, Object-Oriented 2D Slot Machine game built in **Unity 6 (`6000.7.0f1`)** featuring smooth reel animations, fair weighted RNG, configurable `ScriptableObject` paytables, casino-grade lighting and UI polish, and multiple bonus mechanics.

---

## 🎮 Game Overview

- **Classic 3-Reel Gameplay:** Place your bet, spin the reels, and win credits when symbols align on the center payline.
- **Smooth Reel Animations:** Continuous vertical symbol wrapping with staggered reel stops and a cubic ease-out overshoot settle for crisp, frame-rate-independent alignment.
- **Fair Weighted RNG:** Decoupled `IRNGProvider` (`WeightedRNGProvider`) using cumulative weight sampling backed by `System.Random` (with optional deterministic seed support for testing).
- **Data-Driven Economy:** `SymbolData` and `SlotMachineConfig` `ScriptableObject` assets allow tuning symbol weights, payout multipliers, bet steps, and spin timings directly in the Unity Inspector.

---

## 🕹️ Controls & HUD

- **`BET -` / `BET +`:** Cycle through configured bet amounts (`10`, `25`, `50`, `100`).
- **`SPIN`:** Deducts the current bet (or consumes 1 Free Spin) and spins all 3 reels.
- **`AUTO: OFF / ON`:** Toggles continuous automatic spinning until turned off or credits/free spins run out.
- **Casino HUD Plaques:** Gold-trimmed top displays for **Credits**, **Bet**, and **Free Spins** (automatically shown when Free Spins are active), plus an animated marquee status banner below the cabinet.

---

## ✨ Bonus & Extra Features Implemented

1. **Near-Miss Suspense Slowdown:** When Reel 1 and Reel 2 land on compatible symbols (matching or `Wild`), Reel 3 extends its spin by `+1.15s`, the marquee displays `★ SO CLOSE! ONE MORE FOR THE WIN! ★`, and the cabinet lighting shifts into a rapid suspense chase.
2. **2-of-a-Kind Consolation Payout:** Matching the first two reels without a 3-of-a-kind awards a `0.5×` bet consolation payout (scaled by the Free Spin multiplier when active).
3. **Scatter Free Spins (`BonusScatter`):** Landing 2+ **Lucky 7** symbols triggers **5 Free Spins** with a **2× Win Multiplier**.
4. **Wild Substitution (`SymbolCategory.Wild`):** Built into `StandardPayoutEvaluator` so `Wild` symbols substitute for any standard symbol.
5. **Animated Jackpot Celebration (`JackpotPopupView`):** Hitting a high-tier 3-of-a-kind (e.g., Triple BAR or Lucky 7) triggers a pop-in overshoot `CONGRATULATIONS! JACKPOT!` modal with a breathing pulse and smooth fade-out.
6. **Dynamic Casino Lighting (`CasinoLightingController`):**
   - **18 Background Stage/Bokeh Lights** twinkling across the backdrop.
   - **16 Marquee Bulbs** tracing the cabinet arch and side rails with idle twinkle, spin chase, suspense flash, and win celebration modes.
   - **Ambient Back Glow & Center Payline Glow** reacting to spin and win states.
7. **Casino Marquee Banner (`CasinoBannerAnimator`):** Gold-to-amber TMP vertex gradients, dark outlines, scale pop, and neon shimmer on wins.
8. **Custom Casino UI Assets:** Procedurally generated 9-sliced `CasinoHudPanel.png`, `CasinoSpinBtn.png`, `CasinoSecondaryBtn.png`, and `SoftGlow.png` alongside the provided pixel-art slot cabinet and symbols.
9. **One-Click Editor Scene Builder (`SlotMachineSceneSetup`):** Menu item **`Tools → Slot Machine → Build Complete Scene & Assets`** generates `SymbolData` assets, `SlotMachineConfig`, `ReelSymbolView.prefab`, and the complete `MainSlotScene.unity`.

---

## 🧠 Thought Process & OOP Architecture

- **State Machine & Orchestration (`SlotMachineController`):** Manages `MachineState` (`Idle`, `Spinning`, `Evaluating`), credits, bets, staggered reel stops, and near-miss suspense detection.
- **Observer / Event-Driven Decoupling:** `SlotMachineController` broadcasts C# events (`OnCreditsChanged`, `OnBetChanged`, `OnFreeSpinsChanged`, `OnSpinStarted`, `OnReelStopped`, `OnSuspenseTriggered`, `OnSpinCompleted`, `OnStateChanged`). `UIManager`, `CasinoLightingController`, and `AudioManager` subscribe/unsubscribe in `OnEnable`/`OnDisable`, keeping core game logic completely independent of UI and audio.
- **Strategy Pattern (`IRNGProvider`, `IPayoutEvaluator`):** Outcome selection and payout rules are behind interfaces and injected via `InitializeDependencies(...)`, making it easy to swap RNG strategies, add multi-payline evaluators, or run deterministic unit tests.
- **Encapsulation & Immutability:** `SymbolData` and `SlotMachineConfig` expose read-only properties over `[SerializeField] private` fields; `SpinResult` is a `sealed` immutable DTO.
- **Pre-Determined Outcome + Visual Settle:** Target symbols are selected by RNG at spin start, and `Reel` animates smoothly before settling onto exact anchored positions—preventing frame-rate drift from ever misaligning symbols.

---

## 📁 Project Structure

```text
Assets/
├── Animations/          # Animation assets folder
├── Data/
│   ├── SlotMachineConfig.asset
│   └── Symbols/         # Cherry, Bell, TripleBar, Seven ScriptableObjects
├── Prefabs/
│   └── ReelSymbolView.prefab
├── Scenes/
│   └── MainSlotScene.unity
├── Scripts/
│   ├── Audio/           # AudioManager.cs
│   ├── Core/            # SlotMachineController.cs
│   ├── Data/            # SymbolData.cs, SlotMachineConfig.cs
│   ├── Editor/          # SlotMachineSceneSetup.cs
│   ├── Payouts/         # IPayoutEvaluator.cs, StandardPayoutEvaluator.cs, SpinResult.cs
│   ├── RNG/             # IRNGProvider.cs, WeightedRNGProvider.cs
│   ├── Reels/           # Reel.cs, ReelSymbolView.cs
│   └── UI/              # UIManager.cs, CasinoBannerAnimator.cs, CasinoLightingController.cs, JackpotPopupView.cs
├── Sounds/              # Sound effects folder
└── UI/
    ├── Buttons/         # CasinoSpinBtn.png, CasinoSecondaryBtn.png, imported button sheets
    ├── Effects/         # SoftGlow.png
    ├── Frame/           # slot-machine1.png, bg_gradient.png, popup.png, CasinoHudPanel.png
    └── Symbols/         # slot-symbol1..4.png
Build/
└── WebGL/               # Compiled WebGL build (index.html, Build/, TemplateData/)
```

---

## 🚀 How to Run

### Option 1: Run the WebGL Build Locally
> **Important:** Do not open `Build/WebGL/index.html` directly via `file://`, as browsers block WebGL `.wasm` and `.data` requests without an HTTP server.

1. Open a terminal in the repository root and start a local HTTP server:
   ```bash
   cd Build/WebGL
   python -m http.server 8000
   ```
2. Open **`http://localhost:8000`** in Chrome, Edge, or Firefox.

*(You can also host `Build/WebGL/` directly via **GitHub Pages** or **itch.io**.)*

### Option 2: Open & Run in Unity Editor
1. Open the project in **Unity `6000.7.0f1`** (Unity 6).
2. Open **`Assets/Scenes/MainSlotScene.unity`**.
3. Press **Play** to test spinning, payouts, near-miss suspense, free spins, and jackpot popups.
4. *(Optional)* To regenerate the scene, prefabs, and `ScriptableObject` assets from scratch, run **`Tools → Slot Machine → Build Complete Scene & Assets`** in Edit mode.
