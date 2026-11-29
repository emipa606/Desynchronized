using System;
using System.Linq;
using Desynchronized.TNDBS;
using Desynchronized.TNDBS.Datatypes;
using RimWorld;
using Verse;

namespace Desynchronized.Handlers;

public static class Handler_PawnExecuted
{
    /// <summary>
    ///     Handles a pawn execution event.
    /// </summary>
    /// <param name="victim"></param>
    /// <param name="brutality"></param>
    [Obsolete("Try to leave HugsLib")]
    public static void HandlePawnExecuted(Pawn victim, DeathBrutality brutality)
    {
        SendOutNotificationLetter(victim);
        GenerateAndProcessNews(victim, brutality);
    }

    private static void SendOutNotificationLetter(Pawn victim)
    {
        Find.LetterStack.ReceiveLetter("Colonist/Guest executed",
            $"Colonist/Guest was executed. Name of Pawn: {victim.Name}", LetterDefOf.NegativeEvent, victim);
    }

    [Obsolete("Try to leave HugsLib")]
    private static void GenerateAndProcessNews(Pawn victim, DeathBrutality brutality)
    {
        var executionNews = new TaleNewsPawnDied(victim, brutality);

        foreach (var other in
                 PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonistsAndPrisoners.Where(other =>
                     other.IsNearEnough(victim)))
        {
            other.GetNewsKnowledgeTracker()?.KnowNews(executionNews);
        }
    }
}