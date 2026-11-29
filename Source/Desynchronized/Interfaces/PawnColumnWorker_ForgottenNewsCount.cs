using System;
using System.Linq;
using System.Text;
using Desynchronized.TNDBS.Extenders;
using RimWorld;
using Verse;

namespace Desynchronized.Interfaces;

public class PawnColumnWorker_ForgottenNewsCount : PawnColumnWorker_Text
{
    [Obsolete("Try to leave HugsLib")]
    private static int getForgottenNewsCount(Pawn pawn)
    {
        return (int)(pawn.GetNewsKnowledgeTracker() != null
            ? pawn.GetNewsKnowledgeTracker().GetAllForgottenNewsReferences().Count()
            : (int?)0);
    }

    [Obsolete("Try to leave HugsLib")]
    protected override string GetTextFor(Pawn pawn)
    {
        return getForgottenNewsCount(pawn).ToString();
    }

    [Obsolete("Try to leave HugsLib")]
    protected override string GetTip(Pawn pawn)
    {
        var builder = new StringBuilder("ForgottenNewsTip_01".Translate());
        builder.Append(getForgottenNewsCount(pawn));
        builder.AppendLine("\n");
        builder.Append("ForgottenNewsTip_02".Translate());

        return builder.ToString();
    }
}