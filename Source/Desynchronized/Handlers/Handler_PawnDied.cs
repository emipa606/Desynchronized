using System;
using System.Linq;
using Desynchronized.TNDBS;
using RimWorld;
using Verse;

namespace Desynchronized.Handlers;

public static class Handler_PawnDied
{
    /// <summary>
    ///     Handles a pawn death situation.
    /// </summary>
    [Obsolete("Try to leave HugsLib")]
    public static void HandlePawnDied(Pawn victim, DamageInfo? killingBlow, Hediff culpritHediff)
    {
        GenerateAndProcessNews(victim, killingBlow, culpritHediff);
    }

    /// <summary>
    ///     Protocol updated in v1.6.3. Now also reports the hediff that is causing the death.
    /// </summary>
    /// <param name="victim"></param>
    /// <param name="dinfo"></param>
    /// <param name="culpritHediff"></param>
    [Obsolete("Try to leave HugsLib")]
    private static void GenerateAndProcessNews(Pawn victim, DamageInfo? dinfo, Hediff culpritHediff)
    {
        // Generate one.
        var taleNews = new TaleNewsPawnDied(victim, dinfo, culpritHediff);

        // Distribute news.
        foreach (var other in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_Colonists.Where(other =>
                     other.IsNearEnough(victim)))
        {
            other.GetNewsKnowledgeTracker()?.KnowNews(taleNews);
        }
    }
}