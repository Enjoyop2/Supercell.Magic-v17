using System;
using System.Collections.Generic;

using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Servers.Game.Logic
{
	// Game still executes offline clan commands while Home simulates a defense.
	// Apply only changes made by the defense and its offline advance.
	internal sealed class RevengeDefenderSnapshot
	{
		private readonly int m_score;
		private readonly int m_wins;
		private readonly int m_losses;
		private readonly Dictionary<LogicResourceData, int> m_storage = new();
		private readonly Dictionary<LogicResourceData, int> m_pendingLoot;
		private readonly Dictionary<LogicCombatItemData, int> m_army = new();

		internal RevengeDefenderSnapshot(LogicClientAvatar defender)
		{
			m_score = defender.GetScore();
			m_wins = defender.GetDefenseWinCount();
			m_losses = defender.GetDefenseLoseCount();
			foreach (var (unit, count) in Army(defender))
				m_army[unit] = count;

			m_pendingLoot = new()
			{
				[LogicDataTables.GetWarGoldData()] = defender.GetNewWarLootGold(),
				[LogicDataTables.GetWarElixirData()] = defender.GetNewWarLootElixir(),
				[LogicDataTables.GetWarDarkElixirData()] = defender.GetNewWarLootDarkElixir(),
				[LogicDataTables.GetCommonOreData()] = defender.GetNewWarLootCommonOre(),
				[LogicDataTables.GetRareOreData()] = defender.GetNewWarLootRareOre(),
				[LogicDataTables.GetEpicOreData()] = defender.GetNewWarLootEpicOre()
			};
			var resources = LogicDataTables.GetTable(LogicDataType.RESOURCE);
			for (int i = 0; i < resources.GetItemCount(); i++)
			{
				var resource = (LogicResourceData)resources.GetItemAt(i);
				if (resource.IsRemovedFromHomeOwnerWhenLooted())
					m_storage.Add(resource, defender.GetResourceCount(resource));
			}
		}

		private static IEnumerable<(LogicCombatItemData, int)> Army(LogicClientAvatar avatar)
		{
			var siegeMachines = avatar.GetCombatItemCount(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE);
			foreach (var slots in new[] { avatar.GetUnits(), avatar.GetSpells(), siegeMachines })
				for (int i = 0; i < slots.Size(); i++)
					yield return ((LogicCombatItemData)slots[i].GetData(), slots[i].GetCount());
		}

		internal void Apply(LogicClientAvatar current, LogicClientAvatar simulated, bool villageAdvanced)
		{
			current.SetScore(Math.Max(0, current.GetScore() + (simulated.GetScore() - m_score)));
			current.SetDefenseWinCount(current.GetDefenseWinCount() + (simulated.GetDefenseWinCount() - m_wins));
			current.SetDefenseLoseCount(current.GetDefenseLoseCount() + (simulated.GetDefenseLoseCount() - m_losses));
			current.SetCurrentAttackCountSinceShield(simulated.GetCurrentAttackCountSinceShield());
			current.SetCurrentDefenseCountSinceShield(simulated.GetCurrentDefenseCountSinceShield());

			// Legacy training queues advance with the village. If the original save is
			// retained, login will complete the same training itself.
			if (villageAdvanced)
			{
				foreach (var (unit, count) in Army(simulated))
				{
					int trained = count - m_army.GetValueOrDefault(unit);
					if (trained > 0)
						current.SetUnitCount(unit, current.GetUnitCount(unit) + trained);
				}
			}

			// Home delivers pending war loot before the attack. The net storage
			// change includes both the capped delivery and the subsequent theft.
			foreach (var (resource, before) in m_storage)
			{
				int change = simulated.GetResourceCount(resource) - before;
				if (change < 0 || change > 0 && m_pendingLoot.GetValueOrDefault(resource) > 0)
				{
					current.SetResourceCount(resource, LogicMath.Max(0, current.GetResourceCount(resource) + change));
				}
			}

			// Leave any later awards and their war ID on the live avatar.
			int Remaining(LogicResourceData resource, int pending) => LogicMath.Max(0, pending - m_pendingLoot[resource]);
	
			current.SetNewWarLootGold(Remaining(LogicDataTables.GetWarGoldData(), current.GetNewWarLootGold()));
			current.SetNewWarLootElixir(Remaining(LogicDataTables.GetWarElixirData(), current.GetNewWarLootElixir()));
			current.SetNewWarLootDarkElixir(Remaining(LogicDataTables.GetWarDarkElixirData(), current.GetNewWarLootDarkElixir()));
			current.SetNewWarLootCommonOre(Remaining(LogicDataTables.GetCommonOreData(), current.GetNewWarLootCommonOre()));
			current.SetNewWarLootRareOre(Remaining(LogicDataTables.GetRareOreData(), current.GetNewWarLootRareOre()));
			current.SetNewWarLootEpicOre(Remaining(LogicDataTables.GetEpicOreData(), current.GetNewWarLootEpicOre()));
		}
	}
}