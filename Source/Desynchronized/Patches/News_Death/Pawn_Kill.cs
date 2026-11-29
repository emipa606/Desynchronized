using System;
using Desynchronized.Handlers;
using HarmonyLib;
using Verse;

namespace Desynchronized.Patches.News_Death;

[HarmonyPatch(typeof(Pawn), nameof(Pawn.Kill), MethodType.Normal)]
public static class Pawn_Kill
{
    [Obsolete("Try to leave HugsLib")]
    public static void Postfix(Pawn __instance, DamageInfo? dinfo, Hediff exactCulprit)
    {
        Handler_PawnDied.HandlePawnDied(__instance, dinfo, exactCulprit);
    }
}