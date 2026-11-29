using System;
using Desynchronized.TNDBS;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Desynchronized.Compatibility.Psychology;

[HarmonyPatch(typeof(TaleNewsPawnSold), "GiveThoughtsToReceipient", MethodType.Normal)]
[Obsolete("Try to leave HugsLib")]
public static class TaleNewsPawnSold_GiveThoughtsToReceipient
{
    public static bool Prepare()
    {
        return ModDetector.PsychologyIsLoaded;
    }

    public static void Postfix(TaleNewsPawnSold __instance, Pawn recipient)
    {
        if (!recipient.IsCapableOfThought())
        {
            return;
        }

        var primaryVictim = __instance.PrimaryVictim;
        if (!primaryVictim.RaceProps.Humanlike)
        {
            return;
        }

        // Some prisoner was sold
        if (primaryVictim.IsPrisonerOfColony &&
            ThoughtUtility.CanGetThought(recipient, Psycho_ThoughtDefOf.KnowPrisonerSoldBleedingHeart, true))
        {
            recipient.needs.mood.thoughts.memories.TryGainMemory(Psycho_ThoughtDefOf.KnowPrisonerSoldBleedingHeart,
                __instance.Instigator);
        }
    }
}