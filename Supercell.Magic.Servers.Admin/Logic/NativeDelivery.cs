namespace Supercell.Magic.Servers.Admin.Logic
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Titan.CSV;
    using System.Runtime.CompilerServices;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.Json;

    internal static class NativeDelivery
    {
        private static readonly Dictionary<string, LogicDataType> Types = new()
        {
            ["resources"] = LogicDataType.RESOURCE, ["boosters"] = LogicDataType.BOOSTER,
            ["character_items"] = LogicDataType.CHARACTER_ITEM, ["skins"] = LogicDataType.SKIN,
            ["village_backgrounds"] = LogicDataType.VILLAGE_BACKGROUND, ["decos"] = LogicDataType.DECO,
            ["apprentices"] = LogicDataType.VILLAGER_APPRENTICE
        };

        internal static IEnumerable<LogicData> Rows(LogicDataType type)
        {
            var table = LogicDataTables.GetTable(type);
            for (int i = 0; i < table.GetItemCount(); i++) yield return table.GetItemAt(i);
        }

        private static readonly Lazy<Dictionary<string, string>> Labels = new(LoadLabels);

        // Only retain the English names referenced by the catalog. Assets without
        // localization still expose their original table names and global IDs.
        private static Dictionary<string, string> LoadLabels()
        {
            var wanted = Types.Values.SelectMany(Rows).Select(row => row.GetTID()).ToHashSet();
            var labels = new Dictionary<string, string>();
            foreach (string file in new[] { "texts.csv", "texts_patch.csv" })
            {
                string path = Path.Combine(ResourceManager.GetLocalAssetsDirectory(), "localization", file);
                if (!File.Exists(path)) continue;
                var csv = Encoding.UTF8.GetString(ResourceManager.DecompressAsset(path, File.ReadAllBytes(path)));
                var table = new CSVNode(csv.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None), file).GetTable();
                int en = table.GetColumnIndexByName("EN");
                if (en < 0) continue;
                for (int i = 0; i < table.GetRowCount(); i++)
                {
                    var row = table.GetRowAt(i);
                    if (!wanted.Contains(row.GetName())) continue;
                    string label = row.GetValueAt(en, 0);
                    if (!string.IsNullOrWhiteSpace(label)) labels[row.GetName()] = label;
                }
            }
            return labels;
        }

        internal static object Catalog() => Types.ToDictionary(t => t.Key, t => Rows(t.Value).Select(row => new
        {
            id = row.GetGlobalID(), name = row.GetName(), label = Labels.Value.GetValueOrDefault(row.GetTID() ?? ""),
            levels = (row as LogicVillagerApprenticeData)?.GetLevelCount()
        }));

        // Native ban commands have no public setters in this revision.
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_id")]
        private static extern ref int Id(LogicAddAvatarBanInfoCommand command);
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_id")]
        private static extern ref int Id(LogicRevokeAvatarBanInfoCommand command);
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_banType")]
        private static extern ref int BanType(LogicAddAvatarBanInfoCommand command);
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_expirationTime")]
        private static extern ref long Expiry(LogicAddAvatarBanInfoCommand command);

        internal static LogicServerCommand Create(Delivery input)
        {
            string transaction = "admin:" + Guid.NewGuid().ToString("N");
            switch (input.Kind)
            {
                case "rename":
                    string name = input.Name?.Trim();
                    if (string.IsNullOrEmpty(name) || name.Length > 15 || name.Any(char.IsControl))
                        throw new ArgumentException("Enter a player name of 1–15 characters.");
                    var rename = new LogicChangeAvatarNameCommand();
                    rename.SetAvatarName(name);
                    return rename;
                case "reset": return new LogicResetAvatarNameChangeStateCommand(-1);
                case "ban":
                    var ban = new LogicAddAvatarBanInfoCommand();
                    Id(ban) = BanType(ban) = 7;
                    Expiry(ban) = long.MaxValue;
                    return ban;
                case "unban":
                    var revoke = new LogicRevokeAvatarBanInfoCommand();
                    Id(revoke) = 7;
                    return revoke;
            }

            LogicData row = null;
            if (input.Kind != null && Types.TryGetValue(input.Kind, out var type))
                row = Rows(type).FirstOrDefault(d => d.GetGlobalID() == input.Item)
                    ?? throw new ArgumentException("Choose an item from this category.");

            // The premium resource row explicitly refuses LogicDeliverableResource.Deliver.
            if (input.Kind == "gems" || row is LogicResourceData resource && resource.IsPremiumCurrency())
            {
                if (input.Amount == 0) throw new ArgumentException("Enter a nonzero gem adjustment.");
                var gems = new LogicDiamondsAddedCommand();
                gems.SetData(true, (int)Math.Clamp(input.Amount, int.MinValue, int.MaxValue), 0, false, 0, transaction);
                return gems;
            }

            if (input.Amount is < 1 or > int.MaxValue) throw new ArgumentException("Enter a positive 32-bit quantity.");
            int amount = (int)input.Amount;
            var bundle = new LogicDeliverableBundle();
            if (row is LogicResourceData data)
            {
                var grant = new LogicDeliverableResource();
                grant.SetResourceData(data);
                grant.SetResourceAmount(amount);
                bundle.AddDeliverable(grant);
            }
            else if (row is LogicBoosterData booster)
            {
                var grant = new LogicDeliverableBooster();
                grant.SetBoosterData(booster);
                grant.SetBoosterAmount(amount);
                bundle.AddDeliverable(grant);
            }
            else if (row is LogicVillagerApprenticeData helper)
            {
                if (amount > helper.GetLevelCount()) throw new ArgumentException("Invalid apprentice level.");
                var grant = new LogicDeliverableVillagerApprentice();
                var json = new LogicJSONObject();
                LogicJSONHelper.SetLogicData(json, "villagerApprentice", helper);
                json.Put("villagerLevel", new LogicJSONNumber(amount - 1));
                grant.ReadFromJSON(json);
                bundle.AddDeliverable(grant);
            }
            else
            {
                if (amount != 1) throw new ArgumentException("This unlock has no quantity.");
                bundle.AddDeliverable(Unlock(input.Kind, row));
            }

            var package = Rows(LogicDataType.BILLING_PACKAGE).Cast<LogicBillingPackageData>().First(p => p.IsOfferPackage());
            var command = new LogicDeliverOfferPurchaseCommand();
            // An admin grant must never mark a real shop offer as purchased.
            command.SetDatas(-1, transaction, bundle, package);
            return command;
        }

        private static LogicDeliverable Unlock(string kind, LogicData row)
        {
            switch (row)
            {
                case LogicCharacterItemData item:
                    var equipment = new LogicDeliverableCharacterItem();
                    equipment.SetCharacterItemData(item);
                    return equipment;
                case LogicSkinData skin:
                    var costume = new LogicDeliverableSkin();
                    costume.SetSkinData(skin);
                    return costume;
                case LogicVillageBackgroundData scenery:
                    var background = new LogicDeliverableVillageBackground();
                    background.SetVillageBackgroundData(scenery);
                    return background;
                case LogicDecoData deco:
                    var decoration = new LogicDeliverableDeco();
                    decoration.SetDecorationData(deco);
                    return decoration;
            }
            return kind switch
            {
                "goldPass" => new LogicDeliverablePremiumPass(),
                "eventPass" => new LogicDeliverableEventPass(),
                "starterPass" => new LogicDeliverableStarterPass(),
                _ => throw new ArgumentException("Unknown delivery category.")
            };
        }
    }
}
