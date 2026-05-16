# Scene Setup Guide
## Lucky Reels — Unity Inspector Wiring

Follow these steps after cloning the repo into Unity 2022.3 LTS.

---

## 1. Project Settings
- **TextMeshPro**: Window → TextMeshPro → Import TMP Essential Resources
- **Canvas Scaler**: Set to "Scale With Screen Size", reference 1080×1920 (portrait)

---

## 2. Create Symbol Data Assets
Right-click in `Assets/` → Create → SlotGame → Symbol Data.
Create one asset per symbol:

| File name          | symbolName | jackpotMultiplier | partialMultiplier | isBonus |
|--------------------|------------|-------------------|-------------------|---------|
| SD_Cherry.asset    | Cherry     | 8                 | 1.5               | false   |
| SD_Lemon.asset     | Lemon      | 6                 | 1.2               | false   |
| SD_Orange.asset    | Orange     | 7                 | 1.3               | false   |
| SD_Grape.asset     | Grape      | 10                | 1.8               | false   |
| SD_Bell.asset      | Bell       | 15                | 2.0               | false   |
| SD_Bar.asset       | Bar        | 20                | 2.5               | false   |
| SD_Seven.asset     | Seven      | 50                | 3.0               | false   |
| SD_Bonus.asset     | Bonus      | 30                | 2.0               | true    |

Assign the correct sprite to each asset.

---

## 3. Scene Hierarchy

```
── Canvas (Screen Space — Overlay)
   ├── GameConfig          ← SymbolDatabase, AudioManager, GameInitialiser
   ├── SlotMachineRoot     ← SlotMachineManager, WinAnimator
   │   ├── ReelFrame       ← RectTransform for shake target
   │   │   ├── Reel_Left   ← ReelController
   │   │   ├── Reel_Centre ← ReelController
   │   │   └── Reel_Right  ← ReelController
   ├── HUD                 ← UIController
   │   ├── CreditsLabel
   │   ├── LastWinLabel
   │   ├── SpinButton
   │   ├── WinBannerRoot
   │   └── WinLines[]
   ├── PaytablePanel       ← PaytableController (starts inactive)
   └── BonusPanel          ← BonusFeatureManager (starts inactive)
```

---

## 4. ReelController Setup (repeat for each reel)
1. Add **ReelController** component to `Reel_Left/Centre/Right`.
2. Set **Symbol Height** = 150, **Visible Symbols** = 3.
3. Create 8 child **ReelSymbol** GameObjects (one per symbol), each with:
   - `Image` component sized 150×150 px
   - `ReelSymbol` component attached
4. Drag the 8 ReelSymbol children into the **Reel Symbols** array.

---

## 5. Wire Events (SlotMachineManager Inspector)
| Event                  | Target → Method                        |
|------------------------|----------------------------------------|
| onCreditsChanged (int) | UIController → OnCreditsChanged        |
| onSpinStarted          | UIController → OnSpinStarted           |
| onSpinFinished         | UIController → OnSpinFinished          |
| onWin (int)            | UIController → OnWin                   |
| onWin (int)            | WinAnimator  → PlayWinEffect           |
| onLose                 | UIController → OnLose                  |
| onBonusTriggered       | BonusFeatureManager → TriggerBonus     |
| onBonusTriggered       | UIController → OnBonusTriggered        |

---

## 6. BonusFeatureManager
- Assign `bonusPanel` to `BonusPanel` GameObject.
- Set `baseBetForBonus` = 10 (match SlotMachineManager.betPerSpin).
- Create 5 child Box Buttons; each button's **OnClick** → `SelectBox(int)` with index 0–4.
- Wire `onBonusPayout(int)` → `SlotMachineManager.AddCredits`.

---

## 7. WebGL Build
File → Build Settings → WebGL → Build  
Output to: `Assets/../Build/WebGL/`  
Enable **Compression Format: Disabled** for itch.io / GitHub Pages compatibility.
