using System;
using System.Linq;
using Desynchronized.TNDBS;
using Desynchronized.TNDBS.Datatypes;
using RimWorld;
using Verse;

namespace Desynchronized.Handlers;

public static class Handler_PawnSold
{
    [Obsolete("Try to leave HugsLib")]
    public static void HandlePawnSold_ByTrade(Pawn victim, Pawn negotiator)
    {
        var news = new TaleNewsPawnSold(victim, (InstigationInfo)negotiator);
        SendOutNotificationLetter(victim);
        DistributeNews(victim, news);
    }

    [Obsolete("Try to leave HugsLib")]
    public static void HandlePawnSold_ByGiftingViaPods(Pawn victim, Map mapOfSender)
    {
        var news = new TaleNewsPawnSold(victim);
        SendOutNotificationLetter(victim);
        DistributeNews(victim, news);
    }

    private static void SendOutNotificationLetter(Pawn victim)
    {
        // It is a bit difficult; we need to determine to what extent our letters should cover.
        // Right now, I have thought that Bonded Sold and Prisoner Sold would work well.

        Find.LetterStack.ReceiveLetter("Pawn Sold",
            $"A Pawn of your own has been sold away. Pawn name: {victim.Name}", LetterDefOf.NeutralEvent,
            LookTargets.Invalid);
    }

    /// <summary>
    ///     A change in code structure results in this slight variation from the usual.
    /// </summary>
    /// <param name="victim"></param>
    /// <param name="salesNews">The TaleNews object for this sales.</param>
    [Obsolete("Try to leave HugsLib")]
    private static void DistributeNews(Pawn victim, TaleNewsPawnSold salesNews)
    {
        foreach (var other in
                 PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonistsAndPrisoners.Where(other =>
                     other.IsNearEnough(victim)))
        {
            other.GetNewsKnowledgeTracker()?.KnowNews(salesNews);
        }
    }
}