using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Godot;
using Godot.Collections;
using HarmonyLib;
using InfiniteSpire.ancients;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Nodes.Screens.RelicCollection;
using MegaCrit.Sts2.Core.Unlocks;

namespace InfiniteSpire.patches;

[HarmonyPatch(typeof(NRelicCollectionCategory), nameof(NRelicCollectionCategory.LoadRelics))]
public class LoadRelicsPatch
{
    private static NRelicCollectionCategory? _internalCategory;
    
    [HarmonyPostfix]
    public static void LoadCustomAncientRelics(
        NRelicCollection collection,
        RelicRarity relicRarity,
        HashSet<RelicModel> seenRelics,
        HashSet<RelicModel> allUnlockedRelics,
        NRelicCollectionCategory __instance)
    {
        InfiniteSpire.Logger.Info($"{relicRarity}");
        if (relicRarity != RelicRarity.Ancient) return;
        
        var helper = new PatchData(__instance);
        var avhari = ModelDb.AncientEvent<Avhari>();
        var category = helper.CreateForSubcategory();
        
        if (_internalCategory != null)
        {
            __instance.RemoveChildSafely(_internalCategory);
            _internalCategory.QueueFree();
        }
        
        foreach (var sub in helper.SubCategories)
        {
            var label = Traverse.Create(sub).Field<MegaRichTextLabel>("_headerLabel").Value;
            InfiniteSpire.Logger.Info($"  - {sub.Name} | text: {label?.GetParsedText()} | visible: {label?.Visible}");
        }
        
        if (category == null)
        {
            InfiniteSpire.Logger.Info("category is null");
            return;
        }
        
        _internalCategory = category;
        helper.SubCategories.Add(category);
        __instance.AddChildSafely(category);
        __instance.MoveChild(category, helper.SubCategories.Last().GetIndex() - 1);
        
        var stringComparer = StringComparer.Create(LocManager.Instance.CultureInfo, CompareOptions.None);
        var relics = avhari.AllPossibleOptions
            .Select<EventOption, RelicModel?>(option => option.Relic?.CanonicalInstance)
            .OfType<RelicModel>()
            .Intersect(helper.RelicModelCache)
            .OrderBy<RelicModel, string>(r => r.Title.GetFormattedText(), stringComparer)
            .ToArray();
        
        LocString header = new LocString("relic_collection", "ANCIENT_SUBCATEGORY");
        
        InfiniteSpire.Logger.Info(avhari.Title.GetFormattedText());
        
        header.Add("Ancient", avhari.Title);
        helper.LoadSubcategory(
            category,
            collection,
            header,
            relics,
            seenRelics,
            allUnlockedRelics);
        helper.LoadIcon(category, avhari.RunHistoryIcon);
        
        InfiniteSpire.Logger.Info("Loading Custom Ancient Relics Finished!");
    }

    private class PatchData(NRelicCollectionCategory collectionCategory)
    {
        private NRelicCollectionCategory CollectionCategory { get; } = collectionCategory;

        public List<NRelicCollectionCategory> SubCategories => Traverse.Create(CollectionCategory)
            .Field<List<NRelicCollectionCategory>>("_subCategories").Value;
        
        public List<RelicModel> RelicModelCache => Traverse.Create(CollectionCategory)
            .Field<List<RelicModel>>("_relicModelCache").Value;

        public MegaRichTextLabel HeaderLabel => Traverse.Create(CollectionCategory)
            .Field<MegaRichTextLabel>("_headerLabel").Value;

        public void LoadSubcategory(
            NRelicCollectionCategory collectionCategory,
            NRelicCollection collection,
            LocString header,
            IEnumerable<RelicModel> relics,
            HashSet<RelicModel> seenRelics,
            HashSet<RelicModel> allUnlockedRelics) => AccessTools.Method(typeof(NRelicCollectionCategory), "LoadSubcategory").Invoke(
                collectionCategory, [ collection, header, relics, seenRelics, allUnlockedRelics ]
            );

        public void LoadIcon(
            NRelicCollectionCategory collectionCategory,
            Texture2D tex
            ) => AccessTools.Method(typeof(NRelicCollectionCategory), "LoadIcon").Invoke(
                collectionCategory, [ tex ]
            );

        public NRelicCollectionCategory? CreateForSubcategory() => AccessTools
            .Method(typeof(NRelicCollectionCategory), "CreateForSubcategory").Invoke(
                CollectionCategory, null
            ) as NRelicCollectionCategory;
    }
}
