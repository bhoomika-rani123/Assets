# Scenes Setup (Build Settings)

Create these 2 lightweight scenes inside Unity Editor and add them in **File → Build Settings** in this order:

1. **`MainMenu.unity`** *(Index 0)*
   - Dark military-inspired `Canvas` (dark charcoal background, muted olive/amber buttons)
   - Title: `STRIKE FORCE`
   - Buttons: **Play**, **Multiplayer**, **Settings**, **Exit**
   - Attach `MainMenuUI` to the Canvas and wire button `OnClick()` events.
   - Optional child `SettingsPanel` with `SettingsPanelUI` (Volume, Sensitivity, Quality dropdown: Low / Medium / High).

2. **`TrainingArena.unity`** *(Index 1)*
   - One Directional Light (soft shadows or baked for mobile).
   - Empty object `GameManagers` with: `MatchManager`, `LocalMatchFoundation`, `TrainingArenaBuilder`.
   - `Player` prefab positioned at `(0, 0.1, -20)` facing `+Z`.
   - Mobile HUD `Canvas` with `MobileHUDController`, `MobileJoystick` (left), `TouchLookArea` (right), Jump/Crouch/Action buttons, HP bar, Alpha/Bravo scores, Timer, and Results panel.
