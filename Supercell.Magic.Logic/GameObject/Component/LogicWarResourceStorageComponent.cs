using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.GameObject.Component
{
	public sealed class LogicWarResourceStorageComponent : LogicResourceStorageComponent
	{
		public LogicWarResourceStorageComponent(LogicGameObject gameObject) : base(gameObject)
		{
			// LogicWarResourceStorageComponent.
		}

		public override LogicComponentType GetComponentType()
		{
			return LogicComponentType.WAR_RESOURCE_STORAGE;
		}

		public bool HasResourcesToCollect()
		{
			LogicAvatar homeOwnerAvatar = m_parent.GetLevel().GetHomeOwnerAvatar();
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.RESOURCE);

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicResourceData data = (LogicResourceData)table.GetItemAt(i);

				if (data.GetWarResourceReferenceData() != null)
				{
					if (homeOwnerAvatar.GetResourceCount(data) > 0)
					{
						return true;
					}
				}
			}

			return false;
		}

		public override int GetMax(int idx)
		{
			int multiplierPercent = 100;

			if (m_parent.GetLevel().GetHomeOwnerAvatar() != null)
			{
				if (m_parent.GetLevel().GetHomeOwnerAvatar().IsClientAvatar())
				{
					int allianceExpLevel = ((LogicClientAvatar)m_parent.GetLevel().GetHomeOwnerAvatar()).GetAllianceExpLevel();

					if (allianceExpLevel > 0)
					{
						multiplierPercent = LogicDataTables.GetAllianceLevel(allianceExpLevel).GetWarLootCapacityPercent();
					}
				}
			}

			return multiplierPercent * m_maxResourceCount[idx] / 100;
		}

		/// <summary>v17.360.13 LogicWarResourceStorageComponent::recalculateAvailableLoot (0x100B866A4)</summary>
		public override void RecalculateAvailableLoot()
		{
			LogicLevel level = m_parent.GetLevel();
			LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
			LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);

			for (int i = 0; i < m_resourceCount.Size(); i++)
			{
				LogicResourceData data = (LogicResourceData)resourceTable.GetItemAt(i);

				int resourceCount = m_resourceCount[i];
				int stealableResourceCount = 0;

				if (m_parent.GetData() == LogicDataTables.GetAllianceCastleData() && data.GetWarResourceReferenceData() != null)
				{
					if ((level.GetMatchType() | 4) != 7 && !level.GetArrangedWar())
					{
						stealableResourceCount = LogicDataTables.GetGlobals().GetWarLootPercentage() * resourceCount / 100;
					}

					int storageLootCap = LogicDataTables.GetTownHallLevel(homeOwnerAvatar.GetTownHallLevel()).GetStorageLootCap(data);
					int maxResourceCount = LogicMath.Min(homeOwnerAvatar.GetResourceCount(data), homeOwnerAvatar.GetResourceCap(data));

					if (maxResourceCount > storageLootCap && maxResourceCount >= 1)
					{
						stealableResourceCount = LogicMath.Min(stealableResourceCount,
															   (int)(((long)resourceCount * storageLootCap + (maxResourceCount >> 1)) / maxResourceCount));
					}
				}

				m_stealableResourceCount[i] = LogicMath.Min(stealableResourceCount, resourceCount);
			}
		}

		public override void ResourcesStolen(int damage, int hp, int lootIncreasePercentage)
		{
			if (damage > 0 && hp > 0)
			{
				LogicDataTable table = LogicDataTables.GetTable(LogicDataType.RESOURCE);

				for (int i = 0; i < m_stealableResourceCount.Size(); i++)
				{
					LogicResourceData data = (LogicResourceData)table.GetItemAt(i);

					int stealableResource = GetStealableResourceCount(i);

					if (damage < hp)
					{
						stealableResource = damage * stealableResource / hp;
					}

					if (stealableResource > 0 && data.GetWarResourceReferenceData() != null)
					{
						int extraResource = stealableResource * lootIncreasePercentage / 100;

						m_parent.GetLevel().GetBattleLog().IncreaseStolenResourceCount(data.GetWarResourceReferenceData(), stealableResource, extraResource);
						m_resourceCount[i] -= stealableResource;

						LogicAvatar homeOwnerAvatar = m_parent.GetLevel().GetHomeOwnerAvatar();
						LogicAvatar visitorAvatar = m_parent.GetLevel().GetVisitorAvatar();

						if (data.IsRemovedFromHomeOwnerWhenLooted())
						{
							homeOwnerAvatar.CommodityCountChangeHelper(0, data, -stealableResource);
						}

						int receivedResource = visitorAvatar.CommodityCountChangeHelper(0, data.GetWarResourceReferenceData(), extraResource + stealableResource);

						LogicResourceData bankedResourceData = data.GetWarResourceReferenceData().GetBankedResourceData();

						if (bankedResourceData != null)
						{
							visitorAvatar.CommodityCountChangeHelper(0, bankedResourceData, visitorAvatar.GetVariableByName("PassPerkSavingsMultiplier") * receivedResource);
						}

						m_stealableResourceCount[i] = LogicMath.Max(m_stealableResourceCount[i] - stealableResource, 0);
						m_parent.GetListener().RefreshResourceCount();
					}
				}
			}
		}

		/// <summary>v17.360.13 LogicWarResourceStorageComponent::collectResources (0x100B86288)</summary>
		public int CollectResources()
		{
			int collected = 0;

			if (m_parent.GetLevel().GetHomeOwnerAvatar().IsClientAvatar())
			{
				LogicClientAvatar playerAvatar = (LogicClientAvatar)m_parent.GetLevel().GetHomeOwnerAvatar();
				LogicDataTable table = LogicDataTables.GetTable(LogicDataType.RESOURCE);

				for (int i = 0; i < table.GetItemCount(); i++)
				{
					LogicResourceData data = (LogicResourceData)table.GetItemAt(i);

					if (data.GetWarResourceReferenceData() != null)
					{
						int count = playerAvatar.GetResourceCount(data);

						if (count > 0)
						{
							int unusedResourceCap = playerAvatar.GetUnusedResourceCap(data.GetWarResourceReferenceData());

							if (unusedResourceCap != 0)
							{
								if (count > unusedResourceCap)
								{
									count = unusedResourceCap;
								}

								if (data.GetName().Equals("WarGold"))
								{
									m_parent.GetLevel().GetActionsTracker().AwardWarBonusGold(count);
								}

								collected += count;

								playerAvatar.CommodityCountChangeHelper(0, data.GetWarResourceReferenceData(), count);
								playerAvatar.CommodityCountChangeHelper(0, data, -count);
							}
						}
					}
				}
			}
			else
			{
				Debugger.Error("getWarResourceStorageComponent::collectResources() called for Npc avatar");
			}

			return collected;
		}
	}
}