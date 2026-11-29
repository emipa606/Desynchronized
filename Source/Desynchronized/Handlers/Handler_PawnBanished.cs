using System;
using System.Linq;
using Desynchronized.TNDBS;
using RimWorld;
using Verse;

namespace Desynchronized.Handlers;

public static class Handler_PawnBanished
{
    /// <summary>
    ///     Handles a pawn banishment event.
    /// </summary>
    /// <param name="victim"></param>
    /// <param name="banishmentIsDeadly"></param>
    [Obsolete("Try to leave HugsLib")]
    public static void HandlePawnBanished(Pawn victim, bool banishmentIsDeadly)
    {
        SendOutNotificationLetter(victim);
        GenerateAndProcessNews(victim, banishmentIsDeadly);
    }

    private static void SendOutNotificationLetter(Pawn victim)
    {
        Find.LetterStack.ReceiveLetter("Colonist banished", $"Colonist banished. Name of Colonist: {victim.Name}",
            LetterDefOf.NegativeEvent, victim);
    }

    [Obsolete("Try to leave HugsLib")]
    private static void GenerateAndProcessNews(Pawn victim, bool banishmentIsDeadly)
    {
        var banishmentNews = new TaleNewsPawnBanished(victim, banishmentIsDeadly);

        foreach (var other in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_Colonists.Where(other =>
                     other.IsNearEnough(victim)))
        {
            other.GetNewsKnowledgeTracker()?.KnowNews(banishmentNews);
        }
    }
}