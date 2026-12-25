using StrikeForce.Core;

namespace StrikeForce.Networking
{
    /// <summary>
    /// Simple transport contract for 5v5 multiplayer.
    /// Implemented locally by LocalMatchFoundation, and ready to wrap Unity Netcode for GameObjects.
    /// </summary>
    public interface IMatchTransport
    {
        bool IsHost { get; }
        int MaxPlayers { get; }
        int ConnectedPlayerCount { get; }

        GameTeam JoinPlayer(string playerId, string displayName);
        void LeavePlayer(string playerId);
        void StartOnlineMatch();
        void SyncMatchState(int alphaScore, int bravoScore, float remainingTime);
    }
}
