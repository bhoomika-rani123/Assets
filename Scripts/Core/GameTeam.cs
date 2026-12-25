using UnityEngine;

namespace StrikeForce.Core
{
    /// <summary>
    /// Team definitions for 5v5 Team Deathmatch.
    /// </summary>
    public enum GameTeam
    {
        None = 0,
        Alpha = 1,
        Bravo = 2
    }

    public static class TeamUtility
    {
        public static Color GetColor(GameTeam team)
        {
            switch (team)
            {
                case GameTeam.Alpha: return new Color(0.20f, 0.55f, 0.90f); // Military blue
                case GameTeam.Bravo: return new Color(0.85f, 0.28f, 0.25f); // Military red
                default: return Color.gray;
            }
        }

        public static string GetDisplayName(GameTeam team)
        {
            switch (team)
            {
                case GameTeam.Alpha: return "ALPHA";
                case GameTeam.Bravo: return "BRAVO";
                default: return "DRAW";
            }
        }
    }
}
