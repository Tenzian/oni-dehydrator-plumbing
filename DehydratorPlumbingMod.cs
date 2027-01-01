using System.Collections.Generic;
using HarmonyLib;
using KMod;
using UnityEngine;

namespace OniDehydratorPlumbing
{
    #region Mod entry point

    public sealed class DehydratorPlumbingMod : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            // The base implementation applies every [HarmonyPatch] class in this assembly.
            base.OnLoad(harmony);
            Debug.Log("[oni-dehydrator-plumbing] OnLoad: mod loaded, Harmony patches applied");
        }
    }

    #endregion

    #region Building changes

    [HarmonyPatch(typeof(FoodDehydratorConfig), nameof(FoodDehydratorConfig.CreateBuildingDef))]
    internal static class FoodDehydratorConfig_CreateBuildingDef_Patch
    {
        private static void Postfix(BuildingDef __result)
        {
            // These are enough for the game to draw the port and to require a pipe on it. In the
            // middle, a bridge over the port stays within the building's width. The automation
            // port shares this cell, which works as the game never checks one against the other.
            __result.OutputConduitType = ConduitType.Liquid;
            __result.UtilityOutputOffset = new CellOffset(0, 0);

            // The game's description says that water ends up on the floor. Replaced here, as
            // buildings load after the game's text, which would otherwise overwrite this.
            Strings.Add("STRINGS.BUILDINGS.PREFABS.FOODDEHYDRATOR.DESC",
                "All of the eliminated liquid now goes down the drain, as befits a modern kitchen "
                + "appliance.");
        }
    }

    [HarmonyPatch(
        typeof(FoodDehydratorConfig), nameof(FoodDehydratorConfig.ConfigureBuildingTemplate))]
    internal static class FoodDehydratorConfig_ConfigureBuildingTemplate_Patch
    {
        private static void Postfix(GameObject go)
        {
            // Added after the fabricator's own three storages: a save matches them up by order.
            Storage waterStorage = go.AddComponent<Storage>();
            waterStorage.showInUI = true;
            waterStorage.SetDefaultStoredItemModifiers(new List<Storage.StoredItemModifier>
            {
                Storage.StoredItemModifier.Hide,
                Storage.StoredItemModifier.Preserve,
                Storage.StoredItemModifier.Insulate,
                Storage.StoredItemModifier.Seal
            });

            ConduitDispenser dispenser = go.AddComponent<ConduitDispenser>();
            dispenser.conduitType = ConduitType.Liquid;
            dispenser.storage = waterStorage;
            // The building is not operational while it waits to be emptied.
            dispenser.alwaysDispense = true;

            go.AddComponent<DehydratorPlumbing>().waterStorage = waterStorage;
        }
    }

    // Drops the game's "Wet Floor" building effect, its only descriptor here.
    [HarmonyPatch(typeof(FoodDehydrator.Def), nameof(FoodDehydrator.Def.CollectDescriptors))]
    internal static class FoodDehydrator_Def_CollectDescriptors_Patch
    {
        private static bool Prefix()
        {
            return false;
        }
    }

    #endregion

    #region Water handling

    // Moves the water out of the fabricator's output as soon as it is made, leaving only food there.
    // The game's emptying errand then drops no water, and needs no change.
    [SkipSaveFileSerialization]
    internal sealed class DehydratorPlumbing : KMonoBehaviour
    {
        [SerializeField]
        public Storage waterStorage;

        [MyCmpReq]
        private ComplexFabricator fabricator = null;

        protected override void OnSpawn()
        {
            base.OnSpawn();
            Subscribe((int)GameHashes.FabricatorOrderCompleted, OnOrderCompleted);
            // A batch finished before this mod was installed still has its water in the output.
            MoveWater();
        }

        private void MoveWater()
        {
            Tag water = SimHashes.Water.CreateTag();
            Storage output = fabricator.outStorage;
            output.TransferMass(
                waterStorage, water, output.GetAmountAvailable(water), hide_popups: true);
        }

        private void OnOrderCompleted(object recipe)
        {
            MoveWater();
        }
    }

    #endregion
}
