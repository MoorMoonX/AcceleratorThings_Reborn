using Il2Cpp;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.Player.Component;
using UnityEngine;

namespace AcceleratorThings
{
    internal static class GadgetRegistration
    {
        // Copies of the vanilla Accelerator can inherit its cached reference ID and hash.
        // Reference IDs are written to saves: never change this format.
        public static void SetIdentity(GadgetDefinition definition, string name)
        {
            definition.name = name;
            definition.hideFlags = HideFlags.HideAndDontSave;
            definition.referenceId = $"GadgetDefinition.{name}";
            definition.initializedHashId = false;
        }

        // PurchaseCost is a struct holding a currency list since SR2 1.x. Build it through the full
        // constructor so that no list is left null for the UI to trip over.
        public static PurchaseCost CreateCost(int newbucks, Il2CppSystem.Collections.Generic.List<IdentCostEntry> identCosts = null)
        {
            var currencies = new Il2CppSystem.Collections.Generic.List<CurrencyCostEntry>();
            currencies.Add(CurrencyCostEntry.CreateNewbucks(newbucks));

            return new PurchaseCost(currencies,
                identCosts ?? new Il2CppSystem.Collections.Generic.List<IdentCostEntry>(),
                new Il2CppSystem.Collections.Generic.List<UpgradeComponent>());
        }
    }
}
