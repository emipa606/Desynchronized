using System;
using Desynchronized.TNDBS;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Desynchronized.Compatibility.Psychology;

[HarmonyPatch(typeof(TaleNewsPawnDied), "TryProcessAsExecutionEvent", MethodType.Normal)]
[Obsolete("Try to leave HugsLib")]
public static class TaleNewsPawnDied_TryProcessAsExecutionEvent
{
    public static bool Prepare()
    {
        return ModDetector.PsychologyIsLoaded;
    }

    public static void Postfix(TaleNewsPawnDied __instance, bool __result, Pawn recipient)
    {
        // Original method returns true if successfully identifying execution event.
        if (!__result)
        {
            return;
        }

        // Copied from Desynchronized code.
        var forcedStage = (int)__instance.BrutalityDegree;
        var thoughtToGive = __instance.Victim.IsColonist
            ? Psycho_ThoughtDefOf.KnowColonistExecutedBleedingHeart
            : Psycho_ThoughtDefOf.KnowGuestExecutedBleedingHeart;

        if (ThoughtUtility.CanGetThought(recipient, thoughtToGive, true))
        {
            recipient.needs.mood.thoughts.memories.TryGainMemory(ThoughtMaker.MakeThought(thoughtToGive, forcedStage));
        }
    }
}