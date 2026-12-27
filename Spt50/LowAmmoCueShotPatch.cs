using System;
using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using SPTushonka.Reflection.Patching;

namespace LowAmmoCue;
internal sealed class LowAmmoCueShotPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => ShotPatch.Target ?? throw new MissingMethodException("SPT 5.0 FirearmController.InitiateShot was not found.");

    [PatchPrefix]
    private static void Prefix(Player.FirearmController __instance, IWeapon weapon, out ShotSnapshot __state)
        => ShotPatch.Prefix(__instance, weapon, out __state);

    [PatchPostfix]
    private static void Postfix(Player.FirearmController __instance, IWeapon weapon, ShotSnapshot __state, bool __runOriginal)
        => ShotPatch.Postfix(__instance, weapon, __state, __runOriginal);
}
