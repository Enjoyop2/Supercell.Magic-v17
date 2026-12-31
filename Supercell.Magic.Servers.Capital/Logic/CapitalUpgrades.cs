namespace Supercell.Magic.Servers.Capital.Logic
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Alliance.Capital;
    using Supercell.Magic.Servers.Core.Capital;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Titan.Message;

    internal static class CapitalUpgrades
    {
        internal static PiranhaMessage Prioritize(CapitalClan state, AllianceDocument clan, LogicClientAvatar player,
            PrioritizeAllianceCapitalUpgradeMessage request)
        {
            var district = request.GetDistrict();
            int id = request.GetGlobalId();
            if (!player.CanEditCapitalLayouts() || district == null || !state.Maps.ContainsKey(district.GetGlobalID()))
                return new PrioritizeAllianceCapitalUpgradeFailedMessage();

            if (!state.Priorities.TryGetValue(district.GetGlobalID(), out var list))
                state.Priorities[district.GetGlobalID()] = list = new List<int>();
            // The request carries the old flag.
            if (request.GetAction() == 1)
                list.Remove(id);
            else if (request.GetAction() == 0 && !list.Contains(id))
            {
                var mode = DistrictSession.Load(state, clan, player, district, 7);
                if (list.Count == 3 || mode.GetLevel().GetGameObjectManager().GetGameObjectByID(id)?.GetCapitalUpgradeEntry() == null)
                    return new PrioritizeAllianceCapitalUpgradeFailedMessage();
                list.Add(id);
            }
            var result = new UpdateAllianceDistrictCapitalInfoMessage();
            result.SetCapitalLoadingContext(state.Context(district, clan));
            return result;
        }

        internal static PiranhaMessage Donate(CapitalClan state, DbCommand command, AllianceDocument clan,
            LogicClientAvatar player, DonateToAllianceCapitalUpgradeMessage request, List<PiranhaMessage> updates)
        {
            var district = request.GetDistrict();
            int id = request.GetGlobalId();
            var result = new DonateToAllianceCapitalUpgradeResultMessage();
            result.SetDistrict(district);
            result.SetGlobalId(id);
            result.SetData(request.GetData());
            result.SetResult(6);
            if (district == null || !state.Maps.ContainsKey(district.GetGlobalID())) return result;

            var mode = DistrictSession.Load(state, clan, player, district, 7);
            var target = mode.GetLevel().GetGameObjectManager().GetGameObjectByID(id);
            var entry = target?.GetCapitalUpgradeEntry();
            if (entry == null || entry.GetData() != request.GetData() || entry.IsWeaponUpgrade() != request.IsWeaponUpgrade() ||
                entry.GetUpgradeLevel() != request.GetUpgradeLevel()) return result;

            int amount = Math.Min(player.GetCapitalResources(), entry.GetTargetResources() - entry.GetPaidResources());
            if (amount <= 0) return result;
            entry.SetPaidResources(entry.GetPaidResources() + amount);
            var donation = new LogicApplyCapitalUpgradeDonation();
            donation.SetUpgradeEntry(entry);
            donation.SetDonatedResources(amount);
            donation.SetDonorName(player.GetName());
            if (donation.Execute(mode.GetLevel()) != 0) return result;
            DistrictSession.Save(state, mode);
            CapitalBalance.Record(command, player.GetId(), amount, 0);
            if (entry.GetPaidResources() == entry.GetTargetResources())
            {
                state.Priorities.GetValueOrDefault(district.GetGlobalID())?.Remove(id);
                state.UnlockDistricts();
            }

            var update = new UpdateAllianceCapitalUpgradeMessage();
            update.SetUpgradeEntry(entry);
            update.SetDonorName(player.GetName());
            update.SetDonatedResources(amount);
            updates.Add(update);
            result.SetResult(0);
            result.SetDonatedResources(amount);
            return result;
        }

        internal static PiranhaMessage SaveArmy(CapitalClan state, LogicClientAvatar player, SaveCapitalArmyMessage request)
        {
            var slots = request.GetPreset();
            if (slots == null || slots.Size() > 200) return new SaveCapitalArmyFailedMessage();
            var info = state.Info();
            var army = new Dictionary<int, int>();
            long[] used = new long[4];
            for (int i = 0; i < slots.Size(); i++)
            {
                if (slots[i]?.GetData() is not LogicCombatItemData data || info.GetCombatItemLevel(data) < 0 ||
                    slots[i].GetCount() <= 0 || !army.TryAdd(data.GetGlobalID(), slots[i].GetCount()))
                    return new SaveCapitalArmyFailedMessage();
                int type = data.GetCombatItemType();
                used[type] += (long)data.GetHousingSpace() * slots[i].GetCount();
                if (used[type] > info.GetHousingSpaceForCombatItemType(type)) return new SaveCapitalArmyFailedMessage();
            }
            state.Armies[player.GetId()] = army;
            var result = new SaveCapitalArmyOkMessage();
            result.SetArmy(slots);
            return result;
        }

        internal static PiranhaMessage Parts(CapitalClan state, AllianceDocument clan, LogicClientAvatar player, HomeUpdateCapitalHousePartsMessage request)
        {
            var parts = request.GetHouseParts();
            var slots = new HashSet<int>();
            int[] ids = new int[parts.Size()];
            for (int i = 0; i < ids.Length; i++)
            {
                if (parts[i] is not LogicBuildingPartData part || part.GetLayout() != LogicDataTables.GetCapitalHousePartLayout()
                    || !slots.Add(part.GetSlotIndex()) || !player.IsBuildingPartOwned(part)) return null;
                ids[i] = part.GetGlobalID();
            }
            state.Parts[player.GetId()] = ids;
            var result = new UpdateAllianceDistrictCapitalHousePartsMessage();
            result.SetHouseData(state.House(clan.Members[player.GetId()]));
            return result;
        }
    }
}
