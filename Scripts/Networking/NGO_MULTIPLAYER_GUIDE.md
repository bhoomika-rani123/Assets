# STRIKE FORCE — Multiplayer Networking Guide (Free-Tier Compatible)

## Recommended Stack

For a lightweight 5v5 (10-player) mobile prototype with no dedicated server costs:

1. **Unity Netcode for GameObjects (NGO)** — Free, open-source official Unity package for syncing player transforms, health, team IDs, scores, and timers.
2. **Unity Relay** — NAT traversal for peer-hosted 5v5 matches (no port forwarding required).
3. **Unity Lobby** — Matchmaking and pre-game team lobby setup.

### Checked Free-Tier Limits (Unity Gaming Services)

- **Unity Relay:**
  - Free tier: **50 average monthly CCU** and **3 GiB per CCU** (up to **150 GiB/month** combined).
  - Over-limit pay-as-you-go: **$0.16** per extra average monthly CCU; **$0.09/GiB** (US/EU) or **$0.16/GiB** (Asia/Australia).
- **Unity Lobby:**
  - Free tier: **10 GiB/month per region** HTTP API bandwidth.
- **Billing Note:** Without a payment method on file, exceeding free-tier limits triggers a hard block after the grace period (no surprise charges).

## Local Prototype First

Right now, `LocalMatchFoundation.cs` implements `IMatchTransport` so the entire game compiles and runs locally **without** needing any external account or package installed.

## When Ready to Go Online

1. Install via **Window → Package Manager**:
   - `Netcode for GameObjects`
   - `Relay`
   - `Lobby`
2. Create a new class implementing `IMatchTransport` that calls:
   - `LobbyService.Instance.CreateLobbyAsync` / `JoinLobbyAsync` (max 10 players)
   - `RelayService.Instance.CreateAllocationAsync(9)` (host + 9 clients = 10 players)
   - `NetworkManager.Singleton.StartHost()` / `StartClient()`
3. Sync `MatchManager.ApplySyncedState(alphaScore, bravoScore, remainingTime)` via `NetworkVariable`s.
