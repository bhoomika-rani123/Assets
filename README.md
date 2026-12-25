# STRIKE FORCE

A lightweight 3D 5v5 Team Energy-Tag FPS prototype.

## Quick Play (No Unity Required)

1. Open `C:\Users\ADMIN\.gemini\antigravity\scratch\StrikeForce` in **File Explorer**.
2. Double-click **`STRIKE_FORCE.html`** to launch the playable 3D prototype in Chrome or Edge (works offline).
3. Click **Play** (or **Multiplayer** to view the 5v5 lobby first).

### Controls

- **PC:** `WASD` Move · Mouse Look (click arena to lock) · `Left Click` / `F` Tag · `Space` Jump · `C` Crouch
- **Mobile / Touch:** Left joystick · Right look area · `TAG`, `JUMP`, and `CROUCH` buttons (toggle with **TOUCH UI** in the top-right corner)

### Features Included

- Dark military-inspired **Main Menu** (`Play`, `Multiplayer`, `Settings`, `Exit`)
- Single lightweight 3D **Training Arena** (concrete ground, walls, center buildings, cover, fog, directional lighting)
- **5v5 Team Energy-Tag** (Alpha vs Bravo, bots, beams, hit markers, Web Audio SFX, kill feed, 3-minute countdown, first to 25 wins, auto respawn, results screen)
- **Settings** (look sensitivity, audio volume, Low / Medium / High graphics quality)

---

## Project Structure

```text
StrikeForce/
├── README.md                  # This file
├── STRIKE_FORCE.html          # Playable offline 3D WebGL prototype
├── SETUP_GUIDE.md             # Full Unity setup & script reference
└── Assets/
    ├── Audio/                 # Optional free SFX guide
    ├── Materials/             # Military color palette reference
    ├── Prefabs/               # Player & arena prefab instructions
    ├── Scenes/                # MainMenu & TrainingArena scene setup
    └── Scripts/
        ├── Core/              # GameTeam, MatchManager, TeamMember, TrainingArenaBuilder
        ├── Networking/        # IMatchTransport, LocalMatchFoundation, NGO guide
        ├── Player/            # PlayerController, FirstPersonCamera, PlayerHealth, EnergyTagger
        └── UI/                # MainMenuUI, SettingsPanelUI, MobileJoystick, TouchLookArea, MobileHUDController
```

## Unity Version (Optional, Later)

If you install Unity later, see **`SETUP_GUIDE.md`** for how to wire the C# scripts in `Assets/Scripts/`.  
For online 5v5 multiplayer, see **`Assets/Scripts/Networking/NGO_MULTIPLAYER_GUIDE.md`** (Unity Netcode for GameObjects + Unity Relay & Lobby free tier: 50 average monthly CCU, 3 GiB/CCU up to 150 GiB/month Relay; 10 GiB/month per region Lobby).
