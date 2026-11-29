using System;
using System.Linq;
using System.Text;
using Desynchronized.TNDBS.Extenders;
using RimWorld;
using Verse;

namespace Desynchronized.Interfaces;

public class PawnColumnWorker_KnownNewsCount : PawnColumnWorker_Text
{
    [Obsolete("Try to leave HugsLib")]
    private static int getKnownNewsCount(Pawn pawn)
    {
        return (int)(pawn.GetNewsKnowledgeTracker() != null
            ? pawn.GetNewsKnowledgeTracker().GetAllValidNonForgottenNewsReferences().Count()
            : (int?)0);
    }

    [Obsolete("Try to leave HugsLib")]
    protected override string GetTextFor(Pawn pawn)
    {
        return getKnownNewsCount(pawn).ToString();
    }

    [Obsolete("Try to leave HugsLib")]
    protected override string GetTip(Pawn pawn)
    {
        var builder = new StringBuilder("KnownNewsTip_01".Translate());
        builder.Append(getKnownNewsCount(pawn));
        builder.AppendLine("\n");
        builder.Append("KnownNewsTip_02".Translate());

        return builder.ToString();
    }
}