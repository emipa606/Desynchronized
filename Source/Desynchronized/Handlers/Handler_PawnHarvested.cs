using System;
using System.Linq;
using Desynchronized.TNDBS;
using RimWorld;
using Verse;

namespace Desynchronized.Handlers;

public static class Handler_PawnHarvested
{
    [Obsolete("Try to leave HugsLib")]
    public static void HandlePawnHarvested(Pawn victim)
    {
        // No need to send out letters, the player has full control of the entire operation.
        GenerateAndProcessNews(victim);
    }

    [Obsolete("Try to leave HugsLib")]
    private static void GenerateAndProcessNews(Pawn victim)
    {
        // Definitely has potential here.
        if (!victim.RaceProps.Humanlike)
        {
            return;
        }

        var harvestNews = new TaleNewsPawnHarvested(victim);

        foreach (var other in
                 PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonistsAndPrisoners.Where(other =>
                     other.IsNearEnough(victim)))
        {
            other.GetNewsKnowledgeTracker()?.KnowNews(harvestNews);
        }
    }
}