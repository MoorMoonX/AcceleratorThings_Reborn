using AcceleratorThings;
using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Generator.Extensions;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using Il2CppMonomiPark.SlimeRancher;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Event.Query;
using Il2CppMonomiPark.SlimeRancher.Pedia;
using Il2CppMonomiPark.SlimeRancher.Player.PlayerItems;
using Il2CppMonomiPark.SlimeRancher.Regions;
using Il2CppMonomiPark.SlimeRancher.Script.Util;
using Il2CppMonomiPark.SlimeRancher.Shop;
using Il2CppMonomiPark.SlimeRancher.UI;
using Il2CppMonomiPark.SlimeRancher.UI.Fabricator;
using Il2CppMonomiPark.SlimeRancher.Util;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem.Linq;
using Il2CppTMPro;
using MelonLoader;
using System.Collections;
using System.Text.Json;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Tables;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.Playables;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;

[assembly: MelonInfo(typeof(EntryPoint), "Accelerator Things", "1.6.1", "Lionmeow")]

namespace AcceleratorThings
{
    [HarmonyPatch]
    public class EntryPoint : MelonMod
    {
        public static Transform prefabParent;
        // Unity 6: the generated UnityEngine.AssetBundle.LoadFromMemory path goes through a broken
        // Il2CppSystem.Span<byte> wrapper. Use MelonLoader's Unity 6 aware loader instead.
        internal static Il2CppAssetBundle bundle = Il2CppAssetBundleManager.LoadFromMemory(GetAsset("accelthings"));

        public static GadgetDefinition vacceleratorDef;
        public static GadgetDefinition triacceleratorDef;
        public static GadgetDefinition upcceleratorDef;
        public static GadgetDefinition accelefilterDef;
        public static GadgetDefinition bigcceleratorDef;

        public static ShopCategorySourceRuleSet acceleratorsRuleset;
        public static ShopFixedItemsTable acceleratorsTable;
        public static ShopCategorySourceLink acceleratorsLink;

        public static GenericVacuum vac;
        public static GameObject destroyOnVacFX;
        public static GameObject vacJointPrefab;

        public static bool gcinitialized = false;
        public static bool autosaveinitialized = false;

        public static byte[] GetAsset(string path)
        {
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();
            var stream = assembly.GetManifestResourceStream($"{assembly.GetName().Name}.{path}");
            byte[] data = new byte[stream.Length];
            stream.Read(data, 0, data.Length);
            return data;
        }

        public override void OnInitializeMelon()
        {
            CoopGuard.Initialize(GetModVersion());
        }

        public override void OnDeinitializeMelon()
        {
            CoopGuard.Shutdown();
        }

        private static string GetModVersion()
        {
            try
            {
                var version = typeof(EntryPoint).Assembly.GetName().Version;
                if (version != null && version.Build >= 0)
                    return $"{version.Major}.{version.Minor}.{version.Build}";
                return version != null ? version.ToString() : "1.6.1";
            }
            catch
            {
                return "1.6.1";
            }
        }

        [HarmonyPatch(typeof(LookupDirector), "Awake")]
        [HarmonyPrefix]
        public static void OnLookupDirector(LookupDirector __instance)
        {
            if (autosaveinitialized)
                return;

            autosaveinitialized = true;

            vacceleratorDef = SRLookup.GetCopy<GadgetDefinition>("Accelerator");
            GadgetRegistration.SetIdentity(vacceleratorDef, "Vaccelerator");
            vacceleratorDef._pediaPersistenceSuffix = "vaccelerator";
            SRLookup.Get<IdentifiableTypeGroup>("GadgetUtilitiesGroup")._memberTypes.Add(vacceleratorDef);

            triacceleratorDef = SRLookup.GetCopy<GadgetDefinition>("Accelerator");
            GadgetRegistration.SetIdentity(triacceleratorDef, "Triaccelerator");
            triacceleratorDef._pediaPersistenceSuffix = "triaccelerator";
            SRLookup.Get<IdentifiableTypeGroup>("GadgetUtilitiesGroup")._memberTypes.Add(triacceleratorDef);

            upcceleratorDef = SRLookup.GetCopy<GadgetDefinition>("Accelerator");
            GadgetRegistration.SetIdentity(upcceleratorDef, "Upccelerator");
            upcceleratorDef._pediaPersistenceSuffix = "upccelerator";
            SRLookup.Get<IdentifiableTypeGroup>("GadgetUtilitiesGroup")._memberTypes.Add(upcceleratorDef);

            accelefilterDef = SRLookup.GetCopy<GadgetDefinition>("Accelerator");
            GadgetRegistration.SetIdentity(accelefilterDef, "Accelefilter");
            accelefilterDef._pediaPersistenceSuffix = "accelefilter";
            accelefilterDef.Type = GadgetDefinition.Types.ITEM_DISPLAY;
            SRLookup.Get<IdentifiableTypeGroup>("GadgetUtilitiesGroup")._memberTypes.Add(accelefilterDef);

            bigcceleratorDef = SRLookup.GetCopy<GadgetDefinition>("Accelerator");
            GadgetRegistration.SetIdentity(bigcceleratorDef, "Bigccelerator");
            bigcceleratorDef._pediaPersistenceSuffix = "bigccelerator";
            SRLookup.Get<IdentifiableTypeGroup>("GadgetUtilitiesGroup")._memberTypes.Add(bigcceleratorDef);

            EnsureLocalizationEntries();
            vacceleratorDef.localizedName = LocalizationUtil.CreateByKey("Pedia", "m.gadget.name.vaccelerator", false);
            vacceleratorDef._localizedDescription = LocalizationUtil.CreateByKey("Pedia", "m.gadget.desc.vaccelerator", false);

            triacceleratorDef.localizedName = LocalizationUtil.CreateByKey("Pedia", "m.gadget.name.triaccelerator", false);
            triacceleratorDef._localizedDescription = LocalizationUtil.CreateByKey("Pedia", "m.gadget.desc.triaccelerator", false);

            upcceleratorDef.localizedName = LocalizationUtil.CreateByKey("Pedia", "m.gadget.name.upccelerator", false);
            upcceleratorDef._localizedDescription = LocalizationUtil.CreateByKey("Pedia", "m.gadget.desc.upccelerator", false);

            accelefilterDef.localizedName = LocalizationUtil.CreateByKey("Pedia", "m.gadget.name.accelefilter", false);
            accelefilterDef._localizedDescription = LocalizationUtil.CreateByKey("Pedia", "m.gadget.desc.accelefilter", false);

            bigcceleratorDef.localizedName = LocalizationUtil.CreateByKey("Pedia", "m.gadget.name.bigccelerator", false);
            bigcceleratorDef._localizedDescription = LocalizationUtil.CreateByKey("Pedia", "m.gadget.desc.bigccelerator", false);

            PediaCategory blueprintCategory = SRLookup.Get<PediaCategory>("Blueprints");

            IdentifiablePediaEntry vacPedia = ScriptableObject.CreateInstance<IdentifiablePediaEntry>();
            vacPedia.hideFlags = HideFlags.HideAndDontSave;
            vacPedia.name = "Vaccelerator";
            vacPedia._identifiableType = vacceleratorDef;
            vacPedia._title = vacceleratorDef.localizedName;
            vacPedia._description = vacceleratorDef._localizedDescription;
            blueprintCategory._items = blueprintCategory._items.AddItem(vacPedia).ToArray();
            vacceleratorDef._pediaLink = vacPedia;

            IdentifiablePediaEntry triPedia = ScriptableObject.CreateInstance<IdentifiablePediaEntry>();
            triPedia.hideFlags = HideFlags.HideAndDontSave;
            triPedia.name = "Triaccelerator";
            triPedia._identifiableType = triacceleratorDef;
            triPedia._title = triacceleratorDef.localizedName;
            triPedia._description = triacceleratorDef._localizedDescription;
            blueprintCategory._items = blueprintCategory._items.AddItem(triPedia).ToArray();
            triacceleratorDef._pediaLink = triPedia;

            IdentifiablePediaEntry upPedia = ScriptableObject.CreateInstance<IdentifiablePediaEntry>();
            upPedia.hideFlags = HideFlags.HideAndDontSave;
            upPedia.name = "Upccelerator";
            upPedia._identifiableType = upcceleratorDef;
            upPedia._title = upcceleratorDef.localizedName;
            upPedia._description = upcceleratorDef._localizedDescription;
            blueprintCategory._items = blueprintCategory._items.AddItem(upPedia).ToArray();
            upcceleratorDef._pediaLink = upPedia;

            IdentifiablePediaEntry filterPedia = ScriptableObject.CreateInstance<IdentifiablePediaEntry>();
            filterPedia.hideFlags = HideFlags.HideAndDontSave;
            filterPedia.name = "Accelefilter";
            filterPedia._identifiableType = accelefilterDef;
            filterPedia._title = accelefilterDef.localizedName;
            filterPedia._description = accelefilterDef._localizedDescription;
            blueprintCategory._items = blueprintCategory._items.AddItem(filterPedia).ToArray();
            accelefilterDef._pediaLink = filterPedia;

            IdentifiablePediaEntry bigPedia = ScriptableObject.CreateInstance<IdentifiablePediaEntry>();
            bigPedia.hideFlags = HideFlags.HideAndDontSave;
            bigPedia.name = "Bigccelerator";
            bigPedia._identifiableType = bigcceleratorDef;
            bigPedia._title = bigcceleratorDef.localizedName;
            bigPedia._description = bigcceleratorDef._localizedDescription;
            blueprintCategory._items = blueprintCategory._items.AddItem(bigPedia).ToArray();
            bigcceleratorDef._pediaLink = bigPedia;
        }

        [HarmonyPatch(typeof(GameContext), "Start")]
        [HarmonyPostfix]
        public static void OnGameContext(GameContext __instance)
        {
            if (gcinitialized)
                return;

            gcinitialized = true;

            var objs = bundle.LoadAllAssets();

            CustomAddressablesPatch.customAddressablePaths["MODDED_AcceleratorThings/Vaccelerator"] = vacceleratorDef;
            CustomAddressablesPatch.customAddressablePaths["MODDED_AcceleratorThings/Triaccelerator"] = triacceleratorDef;
            CustomAddressablesPatch.customAddressablePaths["MODDED_AcceleratorThings/Upccelerator"] = upcceleratorDef;
            CustomAddressablesPatch.customAddressablePaths["MODDED_AcceleratorThings/Accelefilter"] = accelefilterDef;
            CustomAddressablesPatch.customAddressablePaths["MODDED_AcceleratorThings/Bigccelerator"] = bigcceleratorDef;

            ClassInjector.RegisterTypeInIl2Cpp<ModdedResourceLocator>(new RegisterTypeOptions()
            {
                Interfaces = new Il2CppInterfaceCollection(new[] { typeof(IResourceLocator) })
            });
            Addressables.AddResourceLocator(new ModdedResourceLocator().Cast<IResourceLocator>());

            // add blueprints to shop

            acceleratorsRuleset = ScriptableObject.CreateInstance<ShopCategorySourceRuleSet>();
            acceleratorsRuleset.hideFlags = HideFlags.HideAndDontSave;
            acceleratorsRuleset.name = "RangeExchange_AcceleratorThingsRuleSet";

            Il2CppSystem.Collections.Generic.List<IGameQueryComponent> queryComponents = new Il2CppSystem.Collections.Generic.List<IGameQueryComponent>();
            queryComponents.Add(GadgetEventQueryComponent.CreateQueryComponent(new AssetReferenceT<GadgetEventProducer>("fb4d5e5097d315d4cbc6e8f6d7fd7a3a") // GadgetBluePrintObtained
                .LoadAssetAsync<GadgetEventProducer>().WaitForCompletion(), SRLookup.Get<GadgetDefinition>("Accelerator"), 1).Cast<IGameQueryComponent>());
            acceleratorsRuleset._allItemsAvailableCondition = CompositeQueryComponent.CreateCompositeQueryComponent(CompositeQueryComponent.BoolOperation.ALL_OF,
            queryComponents.Cast<Il2CppSystem.Collections.Generic.IEnumerable<IGameQueryComponent>>());

            acceleratorsRuleset._assetGuid = "MODDED_AcceleratorThings/RuleSet";
            acceleratorsRuleset._categoryLink = new AssetReferenceT<ShopItemCategoryDescription>("b99fdf9ac7d2f2d4c842bd747045ea73"); // RangeExchange (fixed shop category)
            acceleratorsRuleset._countLimit = new Optional<int>();
            acceleratorsRuleset._randomItemRestockFrequency = ShopRandomRestockFrequency.NEVER_RESET;
            acceleratorsRuleset._sortIndex = 4;

            CustomAddressablesPatch.customAddressablePaths["MODDED_AcceleratorThings/RuleSet"] = acceleratorsRuleset;

            acceleratorsTable = ScriptableObject.CreateInstance<ShopFixedItemsTable>();
            acceleratorsTable.hideFlags = HideFlags.HideAndDontSave;
            acceleratorsTable.name = "RangeExchange_AcceleratorThingsItemsTable";
            acceleratorsTable._itemListings = new ShopFixedItemsTable.ItemEntry[]
            {
                new ShopFixedItemsTable.ItemEntry()
                {
                    ItemCost = new ShopItemCost()
                    {
                        PurchaseCost = GadgetRegistration.CreateCost(750),
                        UnlockType = AcquireGadgetType.ITEM_BLUEPRINT,
                        ShopItem = new ShopItemAssetReference()
                        {
                            _assetInterface = new Il2CppMonomiPark.SlimeRancher.UI.Framework.AssetInterface<IAcquirable>("MODDED_AcceleratorThings/Vaccelerator"),
                            _filterFlags = ShopItemFilterFlags.GADGET,
                            _identifiableReferenceId = vacceleratorDef.ReferenceId
                        }
                    },
                    _acquireLimit = new Optional<int>()
                },
                new ShopFixedItemsTable.ItemEntry()
                {
                    ItemCost = new ShopItemCost()
                    {
                        PurchaseCost = GadgetRegistration.CreateCost(500),
                        UnlockType = AcquireGadgetType.ITEM_BLUEPRINT,
                        ShopItem = new ShopItemAssetReference()
                        {
                            _assetInterface = new Il2CppMonomiPark.SlimeRancher.UI.Framework.AssetInterface<IAcquirable>("MODDED_AcceleratorThings/Triaccelerator"),
                            _filterFlags = ShopItemFilterFlags.GADGET,
                            _identifiableReferenceId = triacceleratorDef.ReferenceId
                        }
                    },
                    _acquireLimit = new Optional<int>()
                },
                new ShopFixedItemsTable.ItemEntry()
                {
                    ItemCost = new ShopItemCost()
                    {
                        PurchaseCost = GadgetRegistration.CreateCost(250),
                        UnlockType = AcquireGadgetType.ITEM_BLUEPRINT,
                        ShopItem = new ShopItemAssetReference()
                        {
                            _assetInterface = new Il2CppMonomiPark.SlimeRancher.UI.Framework.AssetInterface<IAcquirable>("MODDED_AcceleratorThings/Upccelerator"),
                            _filterFlags = ShopItemFilterFlags.GADGET,
                            _identifiableReferenceId = upcceleratorDef.ReferenceId
                        }
                    },
                    _acquireLimit = new Optional<int>()
                },
                new ShopFixedItemsTable.ItemEntry()
                {
                    ItemCost = new ShopItemCost()
                    {
                        PurchaseCost = GadgetRegistration.CreateCost(1000),
                        UnlockType = AcquireGadgetType.ITEM_BLUEPRINT,
                        ShopItem = new ShopItemAssetReference()
                        {
                            _assetInterface = new Il2CppMonomiPark.SlimeRancher.UI.Framework.AssetInterface<IAcquirable>("MODDED_AcceleratorThings/Accelefilter"),
                            _filterFlags = ShopItemFilterFlags.GADGET,
                            _identifiableReferenceId = accelefilterDef.ReferenceId
                        }
                    },
                    _acquireLimit = new Optional<int>()
                },
                new ShopFixedItemsTable.ItemEntry()
                {
                    ItemCost = new ShopItemCost()
                    {
                        PurchaseCost = GadgetRegistration.CreateCost(500),
                        UnlockType = AcquireGadgetType.ITEM_BLUEPRINT,
                        ShopItem = new ShopItemAssetReference()
                        {
                            _assetInterface = new Il2CppMonomiPark.SlimeRancher.UI.Framework.AssetInterface<IAcquirable>("MODDED_AcceleratorThings/Bigccelerator"),
                            _filterFlags = ShopItemFilterFlags.GADGET,
                            _identifiableReferenceId = bigcceleratorDef.ReferenceId
                        }
                    },
                    _acquireLimit = new Optional<int>()
                }
            };
            acceleratorsTable.OnAfterDeserialize(); // puts item entries into the used lists

            acceleratorsLink = ScriptableObject.CreateInstance<ShopCategorySourceLink>();
            acceleratorsLink.hideFlags = HideFlags.HideAndDontSave;
            acceleratorsLink.name = "RangeExchange_AcceleratorThingsSourceLink";
            acceleratorsLink._linkedSource = acceleratorsTable;
            acceleratorsLink._owningRuleSet = new AssetReferenceT<ShopCategorySourceRuleSet>("MODDED_AcceleratorThings/RuleSet");
            acceleratorsLink.OwningRuleSet.LoadAssetAsync(); // likely not needed, but it could help
            acceleratorsLink._sourceSortIndex = 0;

            CustomAddressablesPatch.customAddressablePaths["MODDED_AcceleratorThings/SourceLink"] = acceleratorsLink;

            // add to random shop

            CompositeQueryComponent emptyQuery = CompositeQueryComponent.CreateCompositeQueryComponent(CompositeQueryComponent.BoolOperation.ALL_OF, 
                new Il2CppSystem.Collections.Generic.List<IGameQueryComponent>().Cast<Il2CppSystem.Collections.Generic.IEnumerable<IGameQueryComponent>>());

            ShopRandomItemsTable t3RandomTable = new AssetReferenceT<ShopRandomItemsTable>("6fa42cb350c10064eaaf82bb9d9d7bf0").LoadAssetAsync().WaitForCompletion();
            t3RandomTable._items = t3RandomTable._items.AddItem(new ShopRandomItemsTable.ItemRateEntry()
            {
                AvailableCondition = emptyQuery,
                _occurenceWeight = 1,
                _acquireType = AcquireGadgetType.INDIVIDUAL_ITEM,
                _item = new ShopItemAssetReference()
                {
                    _filterFlags = ShopItemFilterFlags.GADGET,
                    _identifiableReferenceId = "GadgetDefinition.Upccelerator",
                    _assetInterface = new Il2CppMonomiPark.SlimeRancher.UI.Framework.AssetInterface<IAcquirable>("MODDED_AcceleratorThings/Upccelerator")
                },
                _costs = new ShopRandomItemsTable.CostRateEntry[]
                {
                    new ShopRandomItemsTable.CostRateEntry()
                    {
                        _acquireLimit = new Optional<int>().WithValue(1),
                        _occurenceWeight = 0,
                        _purchaseCost = GadgetRegistration.CreateCost(50)
                    }
                }
            }).ToArray();

            ShopRandomItemsTable t4RandomTable = new AssetReferenceT<ShopRandomItemsTable>("4bc09a5512ed2c346ba6c23c60ecd027").LoadAssetAsync().WaitForCompletion();
            t4RandomTable._items = t4RandomTable._items.AddItem(new ShopRandomItemsTable.ItemRateEntry()
            {
                AvailableCondition = emptyQuery,
                _occurenceWeight = 1,
                _acquireType = AcquireGadgetType.INDIVIDUAL_ITEM,
                _item = new ShopItemAssetReference()
                {
                    _filterFlags = ShopItemFilterFlags.GADGET,
                    _identifiableReferenceId = "GadgetDefinition.Triaccelerator",
                    _assetInterface = new Il2CppMonomiPark.SlimeRancher.UI.Framework.AssetInterface<IAcquirable>("MODDED_AcceleratorThings/Triaccelerator")
                },
                _costs = new ShopRandomItemsTable.CostRateEntry[]
                {
                    new ShopRandomItemsTable.CostRateEntry()
                    {
                        _acquireLimit = new Optional<int>().WithValue(1),
                        _occurenceWeight = 0,
                        _purchaseCost = GadgetRegistration.CreateCost(100)
                    }
                }
            }).AddItem(new ShopRandomItemsTable.ItemRateEntry()
            {
                AvailableCondition = emptyQuery,
                _occurenceWeight = 1,
                _acquireType = AcquireGadgetType.INDIVIDUAL_ITEM,
                _item = new ShopItemAssetReference()
                {
                    _filterFlags = ShopItemFilterFlags.GADGET,
                    _identifiableReferenceId = "GadgetDefinition.Bigccelerator",
                    _assetInterface = new Il2CppMonomiPark.SlimeRancher.UI.Framework.AssetInterface<IAcquirable>("MODDED_AcceleratorThings/Bigccelerator")
                },
                _costs = new ShopRandomItemsTable.CostRateEntry[]
                {
                    new ShopRandomItemsTable.CostRateEntry()
                    {
                        _acquireLimit = new Optional<int>().WithValue(1),
                        _occurenceWeight = 0,
                        _purchaseCost = GadgetRegistration.CreateCost(100)
                    }
                }
            }).ToArray();

            ShopRandomItemsTable t5RandomTable = new AssetReferenceT<ShopRandomItemsTable>("2ed966ba45a5dc84bb8f70eab16d1c89").LoadAssetAsync().WaitForCompletion();
            t5RandomTable._items = t5RandomTable._items.AddItem(new ShopRandomItemsTable.ItemRateEntry()
            {
                AvailableCondition = emptyQuery,
                _occurenceWeight = 1,
                _acquireType = AcquireGadgetType.INDIVIDUAL_ITEM,
                _item = new ShopItemAssetReference()
                {
                    _filterFlags = ShopItemFilterFlags.GADGET,
                    _identifiableReferenceId = "GadgetDefinition.Vaccelerator",
                    _assetInterface = new Il2CppMonomiPark.SlimeRancher.UI.Framework.AssetInterface<IAcquirable>("MODDED_AcceleratorThings/Vaccelerator")
                },
                _costs = new ShopRandomItemsTable.CostRateEntry[]
                {
                    new ShopRandomItemsTable.CostRateEntry()
                    {
                        _acquireLimit = new Optional<int>().WithValue(1),
                        _occurenceWeight = 0,
                        _purchaseCost = GadgetRegistration.CreateCost(200)
                    }
                }
            }).AddItem(new ShopRandomItemsTable.ItemRateEntry()
            {
                AvailableCondition = emptyQuery,
                _occurenceWeight = 1,
                _acquireType = AcquireGadgetType.INDIVIDUAL_ITEM,
                _item = new ShopItemAssetReference()
                {
                    _filterFlags = ShopItemFilterFlags.GADGET,
                    _identifiableReferenceId = "GadgetDefinition.Accelefilter",
                    _assetInterface = new Il2CppMonomiPark.SlimeRancher.UI.Framework.AssetInterface<IAcquirable>("MODDED_AcceleratorThings/Accelefilter")
                },
                _costs = new ShopRandomItemsTable.CostRateEntry[]
                {
                    new ShopRandomItemsTable.CostRateEntry()
                    {
                        _acquireLimit = new Optional<int>().WithValue(1),
                        _occurenceWeight = 0,
                        _purchaseCost = GadgetRegistration.CreateCost(250)
                    }
                }
            }).ToArray();

            // more registry things that couldn't've been done pre-LookupDirector

            Il2CppSystem.Collections.Generic.List<IdentCostEntry> vacCosts =
                new Il2CppSystem.Collections.Generic.List<IdentCostEntry>();
            vacCosts.Add(new IdentCostEntry() { Amount = 1, IdentType = SRLookup.Get<IdentifiableType>("RingtailPlort") });
            vacCosts.Add(new IdentCostEntry() { Amount = 1, IdentType = SRLookup.Get<IdentifiableType>("DeepBrineCraft") });
            vacCosts.Add(new IdentCostEntry() { Amount = 15, IdentType = SRLookup.Get<IdentifiableType>("RadiantOreCraft") });

            vacceleratorDef.CraftingCosts = GadgetRegistration.CreateCost(100, vacCosts);

            Il2CppSystem.Collections.Generic.List<IdentCostEntry> triCosts =
                new Il2CppSystem.Collections.Generic.List<IdentCostEntry>();
            triCosts.Add(new IdentCostEntry() { Amount = 1, IdentType = SRLookup.Get<IdentifiableType>("RingtailPlort") });
            triCosts.Add(new IdentCostEntry() { Amount = 3, IdentType = SRLookup.Get<IdentifiableType>("DeepBrineCraft") });
            triCosts.Add(new IdentCostEntry() { Amount = 1, IdentType = SRLookup.Get<IdentifiableType>("LavaDustCraft") });

            triacceleratorDef.CraftingCosts = GadgetRegistration.CreateCost(100, triCosts);

            Il2CppSystem.Collections.Generic.List<IdentCostEntry> upCosts =
                new Il2CppSystem.Collections.Generic.List<IdentCostEntry>();
            upCosts.Add(new IdentCostEntry() { Amount = 1, IdentType = SRLookup.Get<IdentifiableType>("RingtailPlort") });
            upCosts.Add(new IdentCostEntry() { Amount = 2, IdentType = SRLookup.Get<IdentifiableType>("DeepBrineCraft") });

            upcceleratorDef.CraftingCosts = GadgetRegistration.CreateCost(50, upCosts);

            Il2CppSystem.Collections.Generic.List<IdentCostEntry> filterCosts =
                new Il2CppSystem.Collections.Generic.List<IdentCostEntry>();
            filterCosts.Add(new IdentCostEntry() { Amount = 2, IdentType = SRLookup.Get<IdentifiableType>("RingtailPlort") });
            filterCosts.Add(new IdentCostEntry() { Amount = 3, IdentType = SRLookup.Get<IdentifiableType>("DeepBrineCraft") });
            filterCosts.Add(new IdentCostEntry() { Amount = 3, IdentType = SRLookup.Get<IdentifiableType>("LavaDustCraft") });
            filterCosts.Add(new IdentCostEntry() { Amount = 5, IdentType = SRLookup.Get<IdentifiableType>("RadiantOreCraft") });

            accelefilterDef.CraftingCosts = GadgetRegistration.CreateCost(200, filterCosts);

            Il2CppSystem.Collections.Generic.List<IdentCostEntry> bigCosts =
                new Il2CppSystem.Collections.Generic.List<IdentCostEntry>();
            bigCosts.Add(new IdentCostEntry() { Amount = 2, IdentType = SRLookup.Get<IdentifiableType>("RingtailPlort") });
            bigCosts.Add(new IdentCostEntry() { Amount = 4, IdentType = SRLookup.Get<IdentifiableType>("DeepBrineCraft") });

            bigcceleratorDef.CraftingCosts = GadgetRegistration.CreateCost(100, bigCosts);

            vacceleratorDef.icon = objs.First(x => x.name == "iconGadgetVaccelerator" && x.GetIl2CppType() == Il2CppType.Of<Sprite>()).Cast<Sprite>();
            triacceleratorDef.icon = objs.First(x => x.name == "iconGadgetTriaccelerator" && x.GetIl2CppType() == Il2CppType.Of<Sprite>()).Cast<Sprite>();
            accelefilterDef.icon = objs.First(x => x.name == "iconGadgetAccelefilter" && x.GetIl2CppType() == Il2CppType.Of<Sprite>()).Cast<Sprite>();
            upcceleratorDef.icon = objs.First(x => x.name == "iconGadgetUpccelerator" && x.GetIl2CppType() == Il2CppType.Of<Sprite>()).Cast<Sprite>();
            bigcceleratorDef.icon = objs.First(x => x.name == "iconGadgetBigccelerator" && x.GetIl2CppType() == Il2CppType.Of<Sprite>()).Cast<Sprite>();

            // vaccelerator

            GameObject vaccelerator = UnityEngine.Object.Instantiate(SRLookup.Get<GameObject>("gadgetAccelerator"), prefabParent);
            vaccelerator.transform.localPosition = Vector3.zero;
            vaccelerator.GetComponent<Gadget>().identType = vacceleratorDef;
            vacceleratorDef.prefab = vaccelerator;

            GameObject model = vaccelerator.GetComponentInChildren<MeshFilter>().gameObject;
            GameObject customModel = UnityEngine.Object.Instantiate(objs.First(x => x.name == "vaccelerator").Cast<GameObject>());

            customModel.hideFlags = HideFlags.HideAndDontSave;

            customModel.transform.SetParent(model.transform);
            customModel.transform.SetSiblingIndex(0);
            customModel.transform.localPosition = Vector3.zero;
            customModel.transform.localRotation = Quaternion.identity;

            Material m = model.GetComponent<MeshRenderer>().material;
            foreach (MeshRenderer childRenderer in customModel.GetComponentsInChildren<MeshRenderer>())
            {
                childRenderer.materials = new Material[]
                {
                    m,
                    m
                };
            }

            RotateObject rotator = customModel.transform.GetChild(0).gameObject.AddComponent<RotateObject>();
            rotator.Axis = rotator.transform.forward;
            rotator.Speed = 360;

            // I would rather attach this directly to the rotating part, but the entire game crashes when I do that
            // IL2CPP truly does steal one's lifeforce
            UnityEngine.Object.Destroy(model.transform.FindChild("model_acceleratorDecals").gameObject);

            GameObject funnel = UnityEngine.Object.Instantiate(SRLookup.Get<GameObject>("plortCollector_funnel"));
            funnel.transform.parent = customModel.transform.GetChild(0);
            funnel.transform.localPosition = Vector3.zero;
            funnel.transform.localRotation = Quaternion.Euler(90, 180, 0);

            UnityEngine.Object.Destroy(model.GetComponent<MeshFilter>());
            UnityEngine.Object.Destroy(model.GetComponent<MeshRenderer>());
            UnityEngine.Object.Destroy(model.transform.parent.GetComponentInChildren<SphereCollider>());

            GameObject vaccer = customModel.transform.GetChild(2).gameObject;
            vaccer.AddComponent<TrackCollisions>();

            vac = vaccer.AddComponent<GenericVacuum>();
            vac.vacOrigin = vaccer.transform.FindChild("vac point");

            vaccer.AddComponent<SiloActivator>();
            vaccer.layer = 18; // VacCone (layer that allows interaction with silo activators)
            for (int i = 0; i < vaccer.transform.childCount; i++)
                vaccer.transform.GetChild(i).gameObject.layer = 18;

            // SiloCatcher.OnTriggerStay only ejects items when a ray from the silo trigger to the
            // vacuum Rigidbody's position is clear on layers Default and Gadget. This Rigidbody sat
            // inside the gadget's own model collider, so silos inside the suction cone never
            // ejected. model_accelerator is rotated 180 degrees around Y, so the suction cone and
            // the open air in front of the model are on model-local -Z. Move the Rigidbody 1m that
            // way (clear of the model collider) and shift its children back by the same offset so
            // the cone colliders and vac point keep their original world positions.
            if (vaccer.transform.localPosition == Vector3.zero)
            {
                Vector3 vacAnchorOffset = new Vector3(0f, 2.22f, -1f);
                for (int i = 0; i < vaccer.transform.childCount; i++)
                    vaccer.transform.GetChild(i).localPosition -= vacAnchorOffset;
                vaccer.transform.localPosition = vacAnchorOffset;
            }

            // triaccelerator

            GameObject triaccelerator = UnityEngine.Object.Instantiate(SRLookup.Get<GameObject>("gadgetAccelerator"), prefabParent);
            triaccelerator.transform.localPosition = Vector3.zero;
            triaccelerator.GetComponent<Gadget>().identType = triacceleratorDef;
            triacceleratorDef.prefab = triaccelerator;

            GameObject trimodel = triaccelerator.transform.GetChild(0).gameObject;
            GameObject triaccelTrigger = trimodel.transform.GetChild(2).gameObject;

            GameObject triaccelTriggerContainer = new GameObject("AcceleratorTriggers");
            triaccelTriggerContainer.transform.SetParent(trimodel.transform);
            triaccelTriggerContainer.transform.localPosition = triaccelTrigger.transform.localPosition;
            triaccelTriggerContainer.transform.localScale = new Vector3(1.4861f, 1.4861f, 1.4861f);

            SphereCollider triggerContainerCollider = triaccelTriggerContainer.AddComponent<SphereCollider>();
            triggerContainerCollider.isTrigger = true;
            triggerContainerCollider.center = new Vector3(0, 0, -0.5f);
            triggerContainerCollider.radius = 0.5f;
            triaccelTriggerContainer.AddComponent<DoubleAccelerator>();

            triaccelTrigger.transform.localEulerAngles += new Vector3(0, 60, 0);
            triaccelTrigger.transform.localPosition += new Vector3(0.65f, 0, 0.45f);
            UnityEngine.Object.DestroyImmediate(triaccelTrigger.GetComponent<SphereCollider>());

            GameObject triaccelTrigger2 = UnityEngine.Object.Instantiate(triaccelTrigger, trimodel.transform);
            triaccelTrigger2.transform.localEulerAngles -= new Vector3(0, 120, 0);
            triaccelTrigger2.transform.localPosition -= new Vector3(1.3f, 0, 0);

            GameObject triaccelCustomModel = UnityEngine.Object.Instantiate(objs.First(x => x.name == "triaccelerator").Cast<GameObject>());
            triaccelCustomModel.transform.SetParent(trimodel.transform);
            triaccelCustomModel.transform.localPosition = Vector3.zero;
            triaccelCustomModel.transform.localEulerAngles = Vector3.zero;
            foreach (MeshRenderer rend in triaccelCustomModel.GetComponentsInChildren<MeshRenderer>())
            {
                rend.materials = new Material[]
                {
                    m,
                    m
                };
            }

            trimodel.GetComponent<MeshCollider>().sharedMesh = objs.First(x => x.name == "triaccelerator_COL").Cast<GameObject>().GetComponent<MeshFilter>().mesh;
            UnityEngine.Object.Destroy(trimodel.GetComponent<MeshFilter>());
            UnityEngine.Object.Destroy(trimodel.GetComponent<MeshRenderer>());
            UnityEngine.Object.Destroy(trimodel.transform.FindChild("model_acceleratorDecals").gameObject);

            // upccelerator

            GameObject upccelerator = UnityEngine.Object.Instantiate(SRLookup.Get<GameObject>("gadgetAccelerator"), prefabParent);
            upccelerator.transform.localPosition = Vector3.zero;
            upccelerator.GetComponent<Gadget>().identType = upcceleratorDef;
            upcceleratorDef.prefab = upccelerator;

            GameObject upmodel = upccelerator.transform.GetChild(0).gameObject;

            GameObject upaccelCustomModel = UnityEngine.Object.Instantiate(objs.First(x => x.name == "upccelerator").Cast<GameObject>());
            upaccelCustomModel.transform.SetParent(upmodel.transform);
            upaccelCustomModel.transform.localPosition = Vector3.zero;
            upaccelCustomModel.transform.localEulerAngles = Vector3.zero;
            foreach (MeshRenderer rend in upaccelCustomModel.GetComponentsInChildren<MeshRenderer>())
            {
                rend.materials = new Material[]
                {
                    m,
                    m
                };
            }

            Transform upccelTrigger = upmodel.transform.GetChild(2);
            upccelTrigger.localEulerAngles += new Vector3(-30, 0, 0);
            upccelTrigger.localPosition += new Vector3(0, 0.102f, -0.659f);

            Transform upfx = upccelerator.transform.GetChild(1);
            upfx.localEulerAngles += new Vector3(30, 0, 0);
            upfx.localPosition += new Vector3(0, -0.102f, 0.659f);

            upmodel.GetComponent<MeshCollider>().sharedMesh = objs.First(x => x.name == "upccelerator_COL").Cast<GameObject>().GetComponent<MeshFilter>().mesh;
            UnityEngine.Object.Destroy(upmodel.GetComponent<MeshFilter>());
            UnityEngine.Object.Destroy(upmodel.GetComponent<MeshRenderer>());
            UnityEngine.Object.Destroy(upmodel.transform.FindChild("model_acceleratorDecals").gameObject);

            // accelefilter

            GameObject accelefilter = UnityEngine.Object.Instantiate(SRLookup.Get<GameObject>("gadgetAccelerator"), prefabParent);
            accelefilter.transform.localPosition = Vector3.zero;
            accelefilter.GetComponent<Gadget>().identType = accelefilterDef;
            accelefilterDef.prefab = accelefilter;

            GameObject filtermodel = accelefilter.transform.GetChild(0).gameObject;
            GameObject filterTrigger = filtermodel.transform.GetChild(2).gameObject;

            GameObject filterTriggerContainer = new GameObject("AcceleratorTriggers");
            filterTriggerContainer.transform.SetParent(filtermodel.transform);
            filterTriggerContainer.transform.localPosition = filterTrigger.transform.localPosition;
            filterTriggerContainer.transform.localScale = new Vector3(1.4861f, 1.4861f, 1.4861f);

            SphereCollider filterContainerCollider = filterTriggerContainer.AddComponent<SphereCollider>();
            filterContainerCollider.isTrigger = true;
            filterContainerCollider.center = new Vector3(0, 0, -0.413f);
            filterContainerCollider.radius = 0.5f;
            filterTriggerContainer.AddComponent<FilterAccelerator>();

            filterTrigger.transform.localPosition += new Vector3(0, 0, 0.467f);
            UnityEngine.Object.DestroyImmediate(filterTrigger.GetComponent<SphereCollider>());

            GameObject filterTrigger2 = UnityEngine.Object.Instantiate(filterTrigger, filtermodel.transform);
            filterTrigger2.transform.localEulerAngles -= new Vector3(0, 90, 0);
            filterTrigger2.transform.localPosition -= new Vector3(1.098f, 0, 0.485f);

            GameObject filterCustomModel = UnityEngine.Object.Instantiate(objs.First(x => x.name == "accelefilter").Cast<GameObject>());
            filterCustomModel.transform.SetParent(filtermodel.transform);
            filterCustomModel.transform.localPosition = Vector3.zero;
            filterCustomModel.transform.localEulerAngles = Vector3.zero;
            foreach (MeshRenderer rend in filterCustomModel.GetComponentsInChildren<MeshRenderer>())
            {
                rend.materials = new Material[]
                {
                    m,
                    m
                };
            }

            GameObject decorItemDisplay = UnityEngine.Object.Instantiate(SRLookup.Get<GameObject>("decorItemDisplay"), filtermodel.transform);
            UnityEngine.Object.Destroy(decorItemDisplay.GetComponent<Gadget>());
            UnityEngine.Object.Destroy(decorItemDisplay.GetComponent<RegionMember>());
            decorItemDisplay.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
            decorItemDisplay.transform.localPosition = new Vector3(0, 1.8f, 0);
            Transform decorItemDisplayModel = decorItemDisplay.transform.FindChild("model_techItemDisplay");
            UnityEngine.Object.Destroy(decorItemDisplayModel.transform.FindChild("techItemDisplay_decals").gameObject);
            UnityEngine.Object.Destroy(decorItemDisplay.transform.FindChild("techDepositorPort_inputOutput").gameObject);
            decorItemDisplayModel.FindChild("techItemDisplay_base").GetComponent<MeshFilter>().mesh =
                objs.First(x => x.name == "accelefilter_itembase").Cast<GameObject>().GetComponent<MeshFilter>().mesh;
            decorItemDisplayModel.FindChild("ItemAttachPoint/ItemAttachPoint_offset").localScale = new Vector3(0.933f, 0.933f, 0.933f);
            decorItemDisplay.transform.FindChild("triggerDeposit").localPosition = new Vector3(0, 2.2f, 0);
            decorItemDisplay.transform.FindChild("triggerDeposit").localEulerAngles = new Vector3(-90, 0, 0);

            filtermodel.GetComponent<MeshCollider>().sharedMesh = objs.First(x => x.name == "accelefilter_COL").Cast<GameObject>().GetComponent<MeshFilter>().mesh;
            UnityEngine.Object.Destroy(filtermodel.GetComponent<MeshFilter>());
            UnityEngine.Object.Destroy(filtermodel.GetComponent<MeshRenderer>());
            UnityEngine.Object.Destroy(decorItemDisplay.GetComponentInChildren<CapsuleCollider>());
            UnityEngine.Object.Destroy(filtermodel.transform.FindChild("model_acceleratorDecals").gameObject);

            // bigccelerator

            GameObject bigccelerator = UnityEngine.Object.Instantiate(SRLookup.Get<GameObject>("gadgetAccelerator"), prefabParent);
            bigccelerator.transform.localPosition = Vector3.zero;
            bigccelerator.GetComponent<Gadget>().identType = bigcceleratorDef;
            bigcceleratorDef.prefab = bigccelerator;

            GameObject bigmodel = bigccelerator.transform.GetChild(0).gameObject;

            GameObject bigccelCustomModel = UnityEngine.Object.Instantiate(objs.First(x => x.name == "bigccelerator").Cast<GameObject>());
            bigccelCustomModel.transform.SetParent(bigmodel.transform);
            bigccelCustomModel.transform.localPosition = Vector3.zero;
            bigccelCustomModel.transform.localEulerAngles = Vector3.zero;
            foreach (MeshRenderer rend in bigccelCustomModel.GetComponentsInChildren<MeshRenderer>())
            {
                rend.materials = new Material[]
                {
                    m,
                    m
                };
            }

            Transform bigccelTrigger = bigmodel.transform.GetChild(2);
            bigccelTrigger.localPosition += new Vector3(0, 0.5f, 0);
            bigccelTrigger.localScale = new Vector3(2, 2, 2);
            Accelerator bigccelComponent = bigccelTrigger.GetComponent<Accelerator>();
            bigccelComponent._acceleratableTypeGroup = SRLookup.Get<IdentifiableTypeGroup>("IdentifiableTypesGroup");
            bigccelComponent._accelerationForce = new Vector3(0, 0, 50);
            PlayerAccelerator bigccelPlayer = bigccelTrigger.gameObject.AddComponent<PlayerAccelerator>();
            PlayerAccelerator.launchedCue = bigccelComponent._itemAcceleratedCue;

            Transform bigfx = bigccelerator.transform.GetChild(1);
            bigfx.localPosition += new Vector3(0, 0.5f, 0);
            bigfx.localScale = new Vector3(2, 2, 2);

            bigmodel.GetComponent<MeshCollider>().sharedMesh = objs.First(x => x.name == "bigccelerator_COL").Cast<GameObject>().GetComponentInChildren<MeshFilter>().mesh;
            UnityEngine.Object.Destroy(bigmodel.GetComponent<MeshFilter>());
            UnityEngine.Object.Destroy(bigmodel.GetComponent<MeshRenderer>());
            UnityEngine.Object.Destroy(bigmodel.transform.FindChild("model_acceleratorDecals").gameObject);
        }

        [HarmonyPatch(typeof(AddressablesImpl), "LoadResourceLocationsAsync", new [] { typeof(Il2CppSystem.Object), typeof(Il2CppSystem.Type) })]
        [HarmonyPostfix]
        public static void LoadResourceLocations(Il2CppSystem.Object key, Il2CppSystem.Type type, 
            ref AsyncOperationHandle<Il2CppSystem.Collections.Generic.IList<IResourceLocation>> __result)
        {
            // adds the modded category to the list of categories to be loaded
            if (key != null && key.ToString().Contains("Group_ShopCategory"))
            {
                if (!__result.IsValid())
                    return;
                if (!__result.IsDone)
                    __result.WaitForCompletion();
                if (__result.Result == null)
                    return;

                Il2CppSystem.Collections.Generic.List<IResourceLocation> locations =
                    new Il2CppSystem.Collections.Generic.List<IResourceLocation>(__result.Result.Cast<Il2CppSystem.Collections.Generic.IEnumerable<IResourceLocation>>());

                locations.Add(new ResourceLocationBase("MODDED_AcceleratorThings/RuleSet", "MODDED_AcceleratorThings/RuleSet",
                    typeof(BundledAssetProvider).FullName, Il2CppType.Of<ShopCategorySourceRuleSet>()).Cast<IResourceLocation>());
                locations.Add(new ResourceLocationBase("MODDED_AcceleratorThings/SourceLink", "MODDED_AcceleratorThings/SourceLink",
                    typeof(BundledAssetProvider).FullName, Il2CppType.Of<ShopCategorySourceLink>()).Cast<IResourceLocation>());

                __result = Addressables.ResourceManager.CreateCompletedOperationInternal(locations.Cast<Il2CppSystem.Collections.Generic.IList<IResourceLocation>>(),
                    true, null, false);
            }
        }

        [HarmonyPatch(typeof(VacuumItem), "Awake")]
        [HarmonyPrefix]
        public static void VacuumItemAwakePrefix(VacuumItem __instance)
        {
            destroyOnVacFX = __instance.DestroyOnVacFX;
            vacJointPrefab = __instance.VacJointPrefab;
        }

        public static GenericVacuum currVacuum;

        [HarmonyPatch(typeof(SiloCatcher), "OnTriggerStay")]
        [HarmonyPrefix]
        public static void GetCurrVacuumPatch(SiloCatcher __instance, Collider collider) => currVacuum = collider.GetComponentInParent<GenericVacuum>();

        [HarmonyPatch(typeof(SiloCatcher), "OnTriggerStay")]
        [HarmonyFinalizer]
        public static void ClearCurrVacuumPatch() => currVacuum = null;

        [HarmonyPatch(typeof(VacuumItem), "ForceJoint")]
        [HarmonyPrefix]
        public static void ForceJointToCurrVacuumPatch(Vacuumable vacuumable)
        {
            if (currVacuum)
                currVacuum.ForceJoint(vacuumable);
        }

        // 1.3.0 replaces the locale-specific StringTable after LookupDirector.Awake, so entries added
        // there only survive in SharedTableData and resolve to "!! Pedia.<key> !!". Re-apply the
        // localized entries to the live Pedia table once it is loaded; the periodic check reapplies
        // them after locale changes. The English entries below are the fallback when a locale or key
        // is missing from Lang/*.json.
        public static readonly (string Key, string Value)[] LocalizationEntries = new[]
        {
            ("m.gadget.name.vaccelerator", "Vaccelerator"),
            ("m.gadget.desc.vaccelerator", "A ring that not only applies a speed boost to any object that moves through it, but also projects a vacuum stream for twice as much bending of reality."),
            ("m.gadget.name.triaccelerator", "Triaccelerator"),
            ("m.gadget.desc.triaccelerator", "Three rings that work together to boost objects evenly between two separate directions. Some say that they've seen the rings bickering, but diligent work has been done to combat any sentience."),
            ("m.gadget.name.upccelerator", "Upccelerator"),
            ("m.gadget.desc.upccelerator", "An accelerator that will raise the spirits and position of any object that passes through it. Uplifting."),
            ("m.gadget.name.accelefilter", "Accelefilter"),
            ("m.gadget.desc.accelefilter", "A carefully-calibrated ring that will boost desired items separately from everything else. Useful if you want to make a complex storage system, or if you're just really into carrots."),
            ("m.gadget.name.bigccelerator", "Bigccelerator"),
            ("m.gadget.desc.bigccelerator", "This oversized ring will give ANYTHING a boost of high speed. Even yourself. Side effects may include: getting launched into space.")
        };

        private static readonly string[] LocalizationLanguages = { "en", "zh", "fr", "de", "ja", "ko", "pt", "ru", "es" };
        private static Dictionary<string, Dictionary<string, string>> localizationTables;
        private static bool localizationResourcesLoaded;

        private static void LoadLocalizationResources()
        {
            if (localizationResourcesLoaded)
                return;
            localizationResourcesLoaded = true;
            localizationTables = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();
            foreach (var code in LocalizationLanguages)
            {
                try
                {
                    using var stream = assembly.GetManifestResourceStream($"{assembly.GetName().Name}.Lang.{code}.json");
                    if (stream == null)
                        continue;
                    using var reader = new System.IO.StreamReader(stream, System.Text.Encoding.UTF8);
                    var entries = JsonSerializer.Deserialize<Dictionary<string, string>>(reader.ReadToEnd());
                    if (entries != null)
                        localizationTables[code] = entries;
                }
                catch (Exception e)
                {
                    MelonLogger.Warning($"Failed to load localization resource '{code}': {e.Message}");
                }
            }
        }

        private static string ResolveLanguageCode(string localeCode)
        {
            if (string.IsNullOrWhiteSpace(localeCode))
                return "en";
            string code = localeCode.Trim().ToLowerInvariant();
            if (Array.IndexOf(LocalizationLanguages, code) >= 0)
                return code;
            int separator = code.IndexOfAny(new[] { '-', '_' });
            if (separator > 0)
            {
                string language = code.Substring(0, separator);
                if (Array.IndexOf(LocalizationLanguages, language) >= 0)
                    return language;
            }
            return "en";
        }

        private static bool RefreshLocalizedString(LocalizedString localizedString)
        {
            if (localizedString == null)
                return false;
            try
            {
                // No subscribers means there is nothing to notify, so no refresh is needed.
                if (!localizedString.HasChangeHandler)
                    return true;
                return localizedString.RefreshString();
            }
            catch
            {
                return false;
            }
        }

        private static bool RefreshDefinitionLocalization(GadgetDefinition definition)
        {
            if (definition == null)
                return false;
            LocalizedString localizedName = null;
            try
            {
                localizedName = definition.localizedName;
            }
            catch
            {
                // A failed lookup counts as a failure, but the description is still tried below.
            }
            bool nameRefreshed = RefreshLocalizedString(localizedName);
            LocalizedString localizedDescription = null;
            try
            {
                localizedDescription = definition._localizedDescription;
            }
            catch
            {
                // A failed lookup counts as a failure; the combined result keeps the retry pending.
            }
            bool descriptionRefreshed = RefreshLocalizedString(localizedDescription);
            return nameRefreshed && descriptionRefreshed;
        }

        private static bool RefreshLocalizationStrings()
        {
            bool vacceleratorOk = RefreshDefinitionLocalization(vacceleratorDef);
            bool triacceleratorOk = RefreshDefinitionLocalization(triacceleratorDef);
            bool upcceleratorOk = RefreshDefinitionLocalization(upcceleratorDef);
            bool accelefilterOk = RefreshDefinitionLocalization(accelefilterDef);
            bool bigcceleratorOk = RefreshDefinitionLocalization(bigcceleratorDef);
            return vacceleratorOk && triacceleratorOk && upcceleratorOk && accelefilterOk && bigcceleratorOk;
        }

        // Keep retrying until every gadget definition refreshes successfully. Strings without change
        // handlers count as complete without calling RefreshString(); null objects, exceptions, or a
        // false result leave the pending flag set even when the table text itself no longer changes.
        private static bool localizationRefreshPending;

        public static void EnsureLocalizationEntries()
        {
            try
            {
                var table = LocalizationUtil.GetTable("Pedia");
                if (table == null)
                    return;
                LoadLocalizationResources();
                string language = ResolveLanguageCode(table.LocaleIdentifier.Code);
                localizationTables.TryGetValue(language, out var localized);
                foreach (var entry in LocalizationEntries)
                {
                    string value = entry.Value;
                    if (localized != null && localized.TryGetValue(entry.Key, out var translated) && !string.IsNullOrEmpty(translated))
                        value = translated;
                    var existing = table.GetEntry(entry.Key);
                    if (existing == null)
                    {
                        table.AddEntry(entry.Key, value);
                        localizationRefreshPending = true;
                    }
                    else if (existing.Value != value)
                    {
                        existing.Value = value;
                        localizationRefreshPending = true;
                    }
                }
                if (localizationRefreshPending && RefreshLocalizationStrings())
                    localizationRefreshPending = false;
            }
            catch
            {
                // localization tables may not be ready yet; retried from OnUpdate
            }
        }

        // Several translations of the five gadget names are wider than the Fabricator details
        // title's visible area, so the title ran past the right edge of the details panel. Keep
        // the translations and shrink only our titles to fit; other items stay at the base size.
        private const float FabricatorTitleBaseFontSize = 48f;
        private const float FabricatorTitleMaxWidth = 530f;
        private const float FabricatorTitleMinFontSize = 20f;
        private static bool fabricatorTitleWarningLogged;
        private static FabricatorItemDetails fabricatorTitlePending;
        private static string fabricatorTitlePendingValue;
        private static int fabricatorTitlePendingFrames;

        private static bool IsModGadgetName(string name)
        {
            LoadLocalizationResources();
            foreach (var entry in LocalizationEntries)
                if (entry.Key.StartsWith("m.gadget.name.", StringComparison.Ordinal) && entry.Value == name)
                    return true;
            if (localizationTables == null)
                return false;
            foreach (var table in localizationTables.Values)
                foreach (var entry in LocalizationEntries)
                    if (entry.Key.StartsWith("m.gadget.name.", StringComparison.Ordinal) &&
                        table.TryGetValue(entry.Key, out var value) && value == name)
                        return true;
            return false;
        }

        private static TextMeshProUGUI ResolveFabricatorTitleText(FabricatorItemDetails details)
        {
            var nameEvent = details != null ? details._name : null;
            if (nameEvent == null)
                return null;
            var title = nameEvent.GetComponent<TextMeshProUGUI>();
            return title != null ? title : nameEvent.GetComponentInChildren<TextMeshProUGUI>(true);
        }

        private static bool IsFabricatorTitleContext(TextMeshProUGUI title)
        {
            for (var t = title != null ? title.transform : null; t != null; t = t.parent)
            {
                string n = t.name;
                if (string.IsNullOrEmpty(n))
                    continue;
                if (n.IndexOf("Fabricator_Root", StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
                if (n.IndexOf("PediaUI", StringComparison.OrdinalIgnoreCase) >= 0)
                    return false;
            }
            return false;
        }

        private static bool TryFitFabricatorTitle(FabricatorItemDetails details, string value)
        {
            try
            {
                var title = ResolveFabricatorTitleText(details);
                if (title == null || !IsFabricatorTitleContext(title))
                    return true;
                string trimmed = (value ?? "").Trim();
                if (!IsModGadgetName(trimmed))
                {
                    if (Mathf.Abs(title.fontSize - FabricatorTitleBaseFontSize) > 0.01f)
                        title.fontSize = FabricatorTitleBaseFontSize;
                    return true;
                }
                // The details panel or its TMP text can lag a frame behind the selection;
                // retry from OnUpdate until the visible title shows this string.
                if (!title.gameObject.activeInHierarchy ||
                    !string.Equals((title.text ?? "").Trim(), trimmed, StringComparison.Ordinal))
                    return false;
                if (title.fontSize <= 1f)
                    title.fontSize = FabricatorTitleBaseFontSize;
                float width = title.preferredWidth;
                if (width <= 0f)
                    width = title.GetPreferredValues(trimmed).x;
                if (width <= 0f)
                    return false;
                // preferredWidth scales with fontSize; normalize to the base size so refits settle.
                float preferredAtBase = width * FabricatorTitleBaseFontSize / title.fontSize;
                float targetSize = preferredAtBase > FabricatorTitleMaxWidth
                    ? Mathf.Max(FabricatorTitleMinFontSize,
                        Mathf.Floor(FabricatorTitleBaseFontSize * FabricatorTitleMaxWidth / preferredAtBase))
                    : FabricatorTitleBaseFontSize;
                if (Mathf.Abs(title.fontSize - targetSize) > 0.01f)
                    title.fontSize = targetSize;
                return true;
            }
            catch (Exception e)
            {
                if (!fabricatorTitleWarningLogged)
                {
                    fabricatorTitleWarningLogged = true;
                    MelonLogger.Warning($"Fabricator title fit skipped: {e.GetType().Name}: {e.Message}");
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(LocalizeStringEvent), "UpdateString")]
        [HarmonyPostfix]
        private static void FabricatorTitleUpdateStringPostfix(LocalizeStringEvent __instance, string value)
        {
            if (__instance == null)
                return;
            var details = __instance.GetComponentInParent<FabricatorItemDetails>(true);
            if (details == null || details._name == null || details._name.Pointer != __instance.Pointer)
                return; // not the title event: leave any pending title fit alone
            if (TryFitFabricatorTitle(details, value))
            {
                fabricatorTitlePending = null;
                fabricatorTitlePendingValue = null;
                return;
            }
            fabricatorTitlePending = details;
            fabricatorTitlePendingValue = value;
            fabricatorTitlePendingFrames = 0;
        }

        private static float nextLocalizationCheck = 0f;

        public override void OnUpdate()
        {
            if (fabricatorTitlePending != null &&
                (++fabricatorTitlePendingFrames > 60 ||
                 TryFitFabricatorTitle(fabricatorTitlePending, fabricatorTitlePendingValue)))
            {
                fabricatorTitlePending = null;
                fabricatorTitlePendingValue = null;
            }
            if (Time.unscaledTime < nextLocalizationCheck)
                return;
            nextLocalizationCheck = Time.unscaledTime + 1f;
            EnsureLocalizationEntries();
        }
    }
}
