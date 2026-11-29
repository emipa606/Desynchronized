using System;
using Desynchronized.Patches;
using Verse;

namespace Desynchronized.Handlers;

public static class Handler_PawnButchered
{
    /// <summary>
    ///     Handles a pawn butchered event.
    /// </summary>
    /// <param name="listener"></param>
    [Obsolete("Try to leave HugsLib")]
    public static void HandlePawnButchered(Pawn listener)
    {
        GenerateAndProcessNews(listener);
    }

    [Obsolete("Try to leave HugsLib")]
    private static void GenerateAndProcessNews(Pawn listener)
    {
        if (listener.IsNearEnough())
        {
            listener.GetNewsKnowledgeTracker()?.KnowNews(Corpse_ButcherProducts.corpseNews);
        }
    }
}