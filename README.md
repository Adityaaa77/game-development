# 🎰 Lucky Reels — Unity Slot Machine Game

A fully-featured slot machine built in Unity, implementing smooth reel animations, fair RNG, payout logic, a pick-a-box bonus round, and clean OOP architecture.

---

## 🕹️ Play the WebGL Build

> Open `Build/WebGL/index.html` in any modern browser, **or** host the `/Build/WebGL` folder on a static server (e.g. GitHub Pages, itch.io).

```bash
# Quick local server (Python)
cd Build/WebGL
python3 -m http.server 8080
# → open http://localhost:8080
```

---

## 🎮 How to Play

| Action | How |
|--------|-----|
| **Spin** | Press the large **SPIN** button |
| **View Paytable** | Press the **INFO ℹ️** button |
| **Bonus round** | Land three ⭐ Bonus symbols to trigger the pick-a-box game |

### Win Conditions

| Result | Payout |
|--------|--------|
| 3 × identical symbols | `bet × jackpot multiplier` (varies per symbol) |
| 2 × identical symbols | `bet × partial multiplier` |
| 3 × Bonus symbols | Triggers bonus round **+** jackpot payout |

---

## ✨ Bonus Features

### Pick-a-Box Bonus Round
Landing three **Bonus (⭐)** symbols opens a mini-game overlay with five mystery boxes.  
Tap any box to reveal a random prize multiplier (5× – 50×).  
The bonus panel hides automatically after the prize is awarded.

### Win Juice
- Reel frame **screen shake** on every win
- **Blinking win-line** highlight across matching symbols
- **Coin burst** particle system for jackpots
- Symbol **pulse-scale** animation on winning cells

---

## 🏗️ Project Structure

```
Assets/
├── Scripts/
│   ├── Core/
│   │   ├── SlotMachineManager.cs   ← main game controller
│   │   ├── ReelController.cs       ← per-reel spin logic & animation
│   │   ├── ReelSymbol.cs           ← individual symbol cell
│   │   ├── SymbolData.cs           ← ScriptableObject + SymbolDatabase singleton
│   │   ├── BonusFeatureManager.cs  ← pick-a-box bonus round
│   │   └── GameInitialiser.cs      ← scene bootstrap & audio wiring
│   ├── UI/
│   │   ├── UIController.cs         ← HUD: credits, win banner, spin button state
│   │   └── PaytableController.cs   ← runtime paytable builder
│   ├── Audio/
│   │   └── AudioManager.cs         ← singleton sound/BGM player
│   └── Utils/
│       └── WinAnimator.cs          ← screen shake, pulse, particles
├── Prefabs/                        ← ReelSymbol, PaytableRow, BonusBox prefabs
├── Animations/                     ← Animator controllers & clips (WinPulse, etc.)
├── UI/                             ← Canvas prefabs, sprites, fonts
└── Sounds/                         ← AudioClip assets
Build/
└── WebGL/                          ← deployable WebGL output
```

---

## 🧠 Thought Process & Architecture

### Separation of Concerns
Each class has a single well-defined responsibility:

- **`SlotMachineManager`** owns the game loop and RNG — it knows *what* happens.
- **`ReelController`** owns visual animation — it knows *how* a reel looks while spinning.
- **`SymbolDatabase`** is a pure data registry; no logic.
- **`UIController`** is a pure view; it reacts to events emitted by the manager.
- **`AudioManager`** is wired via `GameInitialiser` so core logic has zero audio coupling.

### RNG Approach
Outcomes are determined **before** animation begins (`GenerateResults()` in `SlotMachineManager`).  
This is the standard "pre-determination" model used in real machines — the animation is purely cosmetic and never influences the result.  
`UnityEngine.Random` (seeded by the OS) is used directly; no custom seed is set, ensuring unpredictability.

### Reel Animation
The reel strip uses a **recycling scroll** pattern:
1. All symbol cells translate downward at `spinSpeedMax` px/s.
2. Any cell that exits the bottom is logically recycled to the top.
3. On `StopSpin(targetIndex)`, a deceleration coroutine lerps speed → 0 via a configurable `AnimationCurve` and simultaneously drives the strip position toward the exact target offset, guaranteeing a pixel-perfect snap.

### Event-Driven UI
`SlotMachineManager` exposes `UnityEvent`s for every state transition.  
`UIController` and `WinAnimator` subscribe via the Inspector — zero direct references between systems.

---

## ⚙️ Unity Setup Checklist

1. Open the project in **Unity 2022.3 LTS** or later.
2. Assign **SymbolData** ScriptableObjects to `SymbolDatabase.symbols[]` (right-click → Create → SlotGame → Symbol Data).
3. Assign sprites, multipliers, and `isBonus` flag on each asset.
4. Place a **SymbolDatabase** component on a persistent `GameConfig` GameObject.
5. Build three **ReelController** GameObjects; assign their `ReelSymbol[]` arrays.
6. Wire **SlotMachineManager** events to `UIController` and `WinAnimator` in the Inspector.
7. Assign **AudioClip** assets to `AudioManager`.
8. Hit ▶ Play and spin!

---

## 📦 Dependencies

- Unity **2022.3 LTS** (no additional packages required for core logic)
- **TextMeshPro** (included in Unity)
- Optional: Unity **Particle System** for coin burst effect

---

## 📝 License

Submitted as part of a technical assessment. All game assets belong to their respective owners.
