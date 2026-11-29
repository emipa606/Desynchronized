using System;
using Desynchronized.Handlers;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Desynchronized.Patches.News_OrganHarvested;

[HarmonyPatch(typeof(ThoughtUtility), nameof(ThoughtUtility.GiveThoughtsForPawnOrganHarvested), MethodType.Normal)]
public static class ThoughtUtility_GiveThoughtsForPawnOrganHarvested
{
    [Obsolete("Try to leave HugsLib")]
    public static bool Prefix(Pawn victim)
    {
        Handler_PawnHarvested.HandlePawnHarvested(victim);

        // It's not we have anything left to process anymore or anything, baka.
        return false;
    }
}