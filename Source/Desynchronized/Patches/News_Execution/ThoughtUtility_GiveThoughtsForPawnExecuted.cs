using System;
using Desynchronized.Handlers;
using Desynchronized.TNDBS.Datatypes;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Desynchronized.Patches.News_Execution;

[HarmonyPatch(typeof(ThoughtUtility), nameof(ThoughtUtility.GiveThoughtsForPawnExecuted), MethodType.Normal)]
public static class ThoughtUtility_GiveThoughtsForPawnExecuted
{
    [Obsolete("Try to leave HugsLib")]
    public static bool Prefix(Pawn victim, PawnExecutionKind kind)
    {
        if (!victim.RaceProps.Humanlike)
        {
            return false;
        }

        var brutality = DeathBrutality.HUMANE;
        if (!victim.guilt.IsGuilty)
        {
            switch (kind)
            {
                case PawnExecutionKind.GenericHumane:
                    brutality = DeathBrutality.HUMANE;
                    break;
                case PawnExecutionKind.GenericBrutal:
                    brutality = DeathBrutality.BRUTAL;
                    break;
                case PawnExecutionKind.OrganHarvesting:
                    brutality = DeathBrutality.UNETHICAL;
                    break;
            }
        }
        else
        {
            brutality = DeathBrutality.JUSTIFIED;
        }

        Handler_PawnExecuted.HandlePawnExecuted(victim, brutality);

        // It's not like we have anything more to process or anything, baka.
        return false;
    }
}