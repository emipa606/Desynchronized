using System;
using Desynchronized.Handlers;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Desynchronized.Patches.News_Sold;

/// <summary>
///     Patches for the case when the player sells a Prisoner
/// </summary>
[HarmonyPatch(typeof(Pawn_RelationsTracker), nameof(Pawn_RelationsTracker.Notify_PawnSold), MethodType.Normal)]
public static class Pawn_RelationsTracker_Notify_PawnSold
{
    [Obsolete("Try to leave HugsLib")]
    public static bool Prefix(Pawn_RelationsTracker __instance, Pawn playerNegotiator)
    {
        foreach (var potential in Find.WorldPawns.AllPawnsAlive)
        {
            /*
             * Reversed method for finding the victim.
             * If RelationsTracker -> pawn does not work, then let's do pawn -> RelationsTracker
             */
            if (potential.relations != __instance)
            {
                continue;
            }

            Handler_PawnSold.HandlePawnSold_ByTrade(potential, playerNegotiator);
            return false;
        }

        DesynchronizedMain.LogError(
            "Failed to determine owner of Pawn_RelationsTracker. Falling back to vanilla behavior.");
        return true;
    }
}