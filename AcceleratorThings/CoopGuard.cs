using System;
using LycoreiaSdk;
using MelonLoader;
using UnityEngine;

namespace AcceleratorThings
{
    // Single gate for co-op checks. Without Lycoreia installed every query falls back to
    // offline behaviour (not in session, no SDK players), so single-player is unchanged.
    internal static class CoopGuard
    {
        private const string ModName = "Accelerator Things";
        private static bool registered;
        private static bool subscribed;

        internal static bool InSession => LycoreiaClient.InSession;

        internal static void Initialize(string modVersion)
        {
            if (!registered)
            {
                registered = true;
                try
                {
                    LycoreiaClient.Register(ModName, modVersion);
                }
                catch (Exception e)
                {
                    MelonLogger.Warning($"CoopGuard register failed: {e.GetType().Name}");
                }
            }
            if (!subscribed)
            {
                subscribed = true;
                LycoreiaClient.RoleChanged += OnRoleChanged;
                LycoreiaClient.CheatsAllowedChanged += OnCheatsAllowedChanged;
            }
            LogState("init");
        }

        internal static void Shutdown()
        {
            if (!subscribed)
                return;
            subscribed = false;
            try
            {
                LycoreiaClient.RoleChanged -= OnRoleChanged;
                LycoreiaClient.CheatsAllowedChanged -= OnCheatsAllowedChanged;
            }
            catch (Exception e)
            {
                MelonLogger.Warning($"CoopGuard unsubscribe failed: {e.GetType().Name}");
            }
        }

        // True only while a co-op session is active and the SDK reports this player as local.
        // Returns false when the session state or player list cannot be resolved.
        internal static bool IsLocalPlayer(Transform playerTransform)
        {
            if (playerTransform == null)
                return false;
            try
            {
                var players = LycoreiaClient.Players;
                if (players == null)
                    return false;
                for (int i = 0; i < players.Count; i++)
                {
                    LycoreiaPlayerInfo player = players[i];
                    if (player == null || !player.IsLocal || player.Transform == null)
                        continue;
                    if (SameHierarchy(player.Transform, playerTransform))
                        return true;
                }
            }
            catch
            {
                // Treat an unresolved lookup as "cannot confirm": the caller must not launch.
            }
            return false;
        }

        private static bool SameHierarchy(Transform a, Transform b)
        {
            if (a == null || b == null)
                return false;
            for (Transform t = a; t != null; t = t.parent)
                if (t == b)
                    return true;
            for (Transform t = b; t != null; t = t.parent)
                if (t == a)
                    return true;
            return false;
        }

        private static void OnRoleChanged(LycoreiaRole role)
        {
            LogState("roleChanged");
        }

        private static void OnCheatsAllowedChanged(bool allowed)
        {
            try
            {
                MelonLogger.Msg($"[CoopGuard] cheatsAllowed={allowed}");
            }
            catch
            {
            }
        }

        private static void LogState(string reason)
        {
            try
            {
                // Never log player names, player ids or SessionKey.
                MelonLogger.Msg($"[CoopGuard] {reason} available={LycoreiaClient.Available} api={LycoreiaClient.ApiVersion} mod={LycoreiaClient.ModVersion} role={LycoreiaClient.Role} inSession={LycoreiaClient.InSession} cheatsAllowed={LycoreiaClient.CheatsAllowed}");
            }
            catch (Exception e)
            {
                MelonLogger.Warning($"CoopGuard state log failed: {e.GetType().Name}");
            }
        }
    }
}
