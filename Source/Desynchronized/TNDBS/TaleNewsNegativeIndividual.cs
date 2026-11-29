using System;
using Desynchronized.TNDBS.Datatypes;
using Verse;

namespace Desynchronized.TNDBS;

[Obsolete("Obsolete")]
public abstract class TaleNewsNegativeIndividual : TaleNews
{
    private InstigationInfo instigatorInfo;
    private Pawn primaryVictim;

    protected TaleNewsNegativeIndividual()
    {
    }

    protected TaleNewsNegativeIndividual(Pawn victim, InstigationInfo instigInfo) : base(
        new LocationInfo(victim.MapHeld, victim.PositionHeld))
    {
        primaryVictim = victim;
        InstigationDetails = instigInfo;
    }

    public Pawn PrimaryVictim => primaryVictim;

    protected InstigationInfo InstigationDetails
    {
        get => instigatorInfo;
        init => instigatorInfo = value;
    }

    /// <summary>
    ///     The (primary) instigator of this negative tale-news, if there exists one.
    ///     <para />
    ///     Null-safe.
    /// </summary>
    public Pawn Instigator => InstigationDetails?.InstigatingPawn;

    [Obsolete("Experimental tech.", true)]
    public static TaleNewsNegativeIndividual GenerateTaleNewsNegativeIndividual(TaleNewsTypeEnum typeEnum,
        Pawn primaryVictim, InstigationInfo instigatorInfo)
    {
        if (GenerateTaleNewsGenerally(typeEnum) is not TaleNewsNegativeIndividual taleNews)
        {
            return null;
        }

        taleNews.primaryVictim = primaryVictim;
        taleNews.instigatorInfo = instigatorInfo;
        return taleNews;
    }

    protected override void ConductSaveFileIO()
    {
        Scribe_References.Look(ref primaryVictim, "primaryVictim", true);
        Scribe_Deep.Look(ref instigatorInfo, "instigatorInfo");
    }

    public override bool PawnIsInvolved(Pawn pawn)
    {
        if (pawn == null)
        {
            return false;
        }

        return pawn == PrimaryVictim || pawn == Instigator;
    }

    public override bool IsValid()
    {
        return PrimaryVictim != null;
    }

    internal override void SelfVerify()
    {
        LocationOfOccurence ??= LocationInfo.EmptyLocationInfo;
    }

    public override string GetDetailsPrintout()
    {
        var result = "Victim: ";
        if (primaryVictim.Name != null)
        {
            result += primaryVictim.Name;
        }
        else
        {
            result += primaryVictim.ToString();
        }

        return result;
    }

    protected override void DiscardNewsDetails()
    {
        // Discard the victims, etc.
        instigatorInfo = null;
        primaryVictim = null;
    }
}