using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;

namespace Desynchronized.Patches.News_Sold;

[HarmonyPatch(typeof(TransportersArrivalAction_GiveGift), nameof(TransportersArrivalAction_GiveGift.Arrived),
    MethodType.Normal)]
public static class TransportersArrivalAction_GiveGift_Arrived
{
    [Obsolete("Try to leave HugsLib")]
    public static bool Prefix(TransportersArrivalAction_GiveGift __instance,
        List<ActiveTransporterInfo> transporters)
    {
        var settlement = Traverse.Create(__instance).Field("settlement").GetValue<Settlement>();
        _ = DesynchronizedMain.ArrivalActionAndSenderLinker.SafelyGetMapOfGivenAction(__instance);

        FactionGiftUtility.GiveGift(transporters, settlement);

        // Original method need not be called.
        return false;
    }
}