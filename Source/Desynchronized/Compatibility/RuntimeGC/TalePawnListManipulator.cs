using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace Desynchronized.Compatibility.RuntimeGC;

public static class TalePawnListManipulator
{
    [Obsolete("Try to leave HugsLib")]
    public static void ManipulateListOfPawnsUsedByTales(List<Pawn> original)
    {
        // Note: currently, the list contains only the pawns that aer married, which is nowhere near optimal.

        var excludedByTaleNews = new List<Pawn>();
        foreach (var pawn in Find.WorldPawns.AllPawnsAliveOrDead)
        {
            if (DesynchronizedMain.TaleNewsDatabaseSystem.TalesOfImportance_ReadOnly.Any(n =>
                    n.PawnIsInvolved(pawn) && !excludedByTaleNews.Contains(pawn)))
            {
                excludedByTaleNews.Add(pawn);
            }
        }

        original.AddRange(excludedByTaleNews);
    }
}