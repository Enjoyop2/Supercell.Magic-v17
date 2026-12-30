using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.GameObject.Component
{
	public sealed class LogicUnitUpgradeComponent : LogicComponent
	{
		private readonly LogicUnitUpgradeSlot m_upgradeSlot;
		private readonly LogicUnitUpgradeSlot m_temporaryUpgradeSlot;

		public LogicUnitUpgradeComponent(LogicGameObject gameObject) : base(gameObject)
		{
			m_upgradeSlot = new LogicUnitUpgradeSlot((LogicBuilding)gameObject);
			m_temporaryUpgradeSlot = new LogicUnitUpgradeSlot((LogicBuilding)gameObject);
		}

		public override void Destruct()
		{
			base.Destruct();
			m_upgradeSlot.StopUpgrading();
			m_temporaryUpgradeSlot.StopUpgrading();
		}

		public override LogicComponentType GetComponentType()
		{
			return LogicComponentType.UNIT_UPGRADE;
		}

		public LogicUnitUpgradeSlot GetUpgradeSlot()
		{
			return m_upgradeSlot;
		}

		/// <summary>The slot of the temporary researcher: only in the home village laboratory.</summary>
		public LogicUnitUpgradeSlot GetTemporaryUpgradeSlot()
		{
			if (m_parent.GetVillageType() != 0 || ((LogicBuilding)m_parent).GetBuildingData().IsPetShop())
			{
				return null;
			}

			return m_temporaryUpgradeSlot;
		}

		public override void Tick()
		{
			Tick(m_upgradeSlot);
			Tick(m_temporaryUpgradeSlot);
		}

		private void Tick(LogicUnitUpgradeSlot slot)
		{
			if (slot.GetUnit() != null)
			{
				LogicLevel level = m_parent.GetLevel();

				slot.Tick();
				LogicGamePlayUtil.ApplyResearchBoostToTimer(slot.GetTimer(), level, m_parent.GetVillageType());
				LogicGamePlayUtil.ApplyResearcherApprenticeBoostToTimer(slot.GetTimer(), level, slot.GetUnit().GetGlobalID(), m_parent.GetVillageType());

				if (slot.GetRemainingSeconds() <= 0)
				{
					FinishUpgrading(slot, true);
				}
			}
		}

		public void FinishUpgrading(bool tick)
		{
			FinishUpgrading(m_upgradeSlot, tick);
		}

		private void FinishUpgrading(LogicUnitUpgradeSlot slot, bool tick)
		{
			LogicCombatItemData unit = slot.GetUnit();

			if (unit == null)
			{
				Debugger.Warning("LogicUnitUpgradeComponent::finishUpgrading called and upgrade slot is empty");
				return;
			}

			LogicLevel level = m_parent.GetLevel();
			LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

			homeOwnerAvatar.CommodityCountChangeHelper(1, unit, 1);

			if (unit.GetVillageType() == 1 && unit.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
			{
				level.GetGameObjectManagerAt(1).RefreshArmyCampSize();
			}

			if (unit.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_PET)
			{
				homeOwnerAvatar.SetUpgradingPet(null);
			}

			slot.StopUpgrading();
			level.GetActionsTracker().FinishedUpgrade(unit, homeOwnerAvatar.GetUnitUpgradeLevel(unit));

			if (level.GetState() == 1)
			{
				level.GetGameListener().UnitUpgradeCompleted(unit, homeOwnerAvatar.GetUnitUpgradeLevel(unit), tick);
			}
			else
			{
				level.UpgradeCompleted(unit, homeOwnerAvatar.GetUnitUpgradeLevel(unit), false);
			}
		}

		// v17.360.13 LogicUnitUpgradeComponent::cancelUpgrade (0x100B83660).
		internal void CancelUpgrade()
		{
			LogicCombatItemData unit = m_upgradeSlot.GetUnit();
			if (unit != null)
			{
				LogicLevel level = m_parent.GetLevel();
				LogicAvatar avatar = level.GetHomeOwnerAvatar();
				int upgrade = avatar.GetUnitUpgradeLevel(unit);
				avatar.CommodityCountChangeHelper(0, unit.GetUpgradeResource(upgrade), unit.GetUpgradeCost(upgrade, level));
				if (unit.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_PET)
					avatar.SetUpgradingPet(null);
			}

			m_upgradeSlot.StopUpgrading();
		}

		public void AbortUpgrade()
		{
			m_upgradeSlot.StopUpgrading();
		}

		public int GetRemainingSeconds()
		{
			return m_upgradeSlot.GetRemainingSeconds();
		}

		public int GetRemainingMS()
		{
			return m_upgradeSlot.GetRemainingMS();
		}

		public int GetTotalSeconds()
		{
			return m_upgradeSlot.GetUpgradeTime();
		}

		public LogicCombatItemData GetCurrentlyUpgradedUnit()
		{
			return m_upgradeSlot.GetUnit();
		}

		public override void Save(LogicJSONObject root, int villageType)
		{
			if (m_upgradeSlot.GetUnit() != null)
			{
				LogicJSONObject jsonObject = new LogicJSONObject();
				m_upgradeSlot.Save(jsonObject);
				root.Put("unit_upg", jsonObject);
			}

			if (m_temporaryUpgradeSlot.GetUnit() != null)
			{
				LogicJSONObject jsonObject = new LogicJSONObject();
				m_temporaryUpgradeSlot.Save(jsonObject);
				root.Put("temp_upg", jsonObject);
			}
		}

		public override void Load(LogicJSONObject root)
		{
			m_upgradeSlot.Load(root.GetJSONObject("unit_upg"));
			m_temporaryUpgradeSlot.Load(root.GetJSONObject("temp_upg"));
		}

		public override void LoadingFinished()
		{
			m_upgradeSlot.LoadingFinished();
			m_temporaryUpgradeSlot.LoadingFinished();

			LogicCombatItemData unit = m_upgradeSlot.GetUnit();

			if (unit != null && unit.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_PET)
			{
				m_parent.GetLevel().GetHomeOwnerAvatar().SetUpgradingPet(unit);
			}
		}

		public override void FastForwardTime(int time)
		{
			FastForwardTime(m_upgradeSlot, time);
			FastForwardTime(m_temporaryUpgradeSlot, time);
		}

		private void FastForwardTime(LogicUnitUpgradeSlot slot, int time)
		{
			LogicLevel level = m_parent.GetLevel();

			slot.FastForwardTime(time);
			LogicGamePlayUtil.ApplyResearchBoostToTimerFastForward(slot.GetTimer(), time, level, m_parent.GetVillageType());

			if (slot.GetUnit() != null)
			{
				LogicGamePlayUtil.ApplyResearcherApprenticeBoostToTimerFastForward(slot.GetTimer(), time, level, slot.GetUnit().GetGlobalID(), m_parent.GetVillageType());
			}
		}

		public bool SpeedUp(int costType)
		{
			return SpeedUp(m_upgradeSlot, costType);
		}

		public bool SpeedUpTemp(int costType)
		{
			return SpeedUp(m_temporaryUpgradeSlot, costType);
		}

		private bool SpeedUp(LogicUnitUpgradeSlot slot, int costType)
		{
			LogicCombatItemData unit = slot.GetUnit();
			LogicLevel level = m_parent.GetLevel();
			LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

			if (unit == null || !homeOwnerAvatar.IsClientAvatar())
			{
				return false;
			}

			LogicClientAvatar clientAvatar = (LogicClientAvatar)homeOwnerAvatar;
			int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(slot.GetRemainingSeconds(), 0, m_parent.GetVillageType());

			if (costType == 1)
			{
				int boosterCost = LogicMath.Max(speedUpCost / LogicDataTables.GetGlobals().GetBoosterDiamondDivider(), 1);
				LogicBoosterData boosterData = LogicGamePlayUtil.GetSpeedupBoosterIfHasEnough(unit, clientAvatar, boosterCost);

				if (boosterData == null)
				{
					return false;
				}

				clientAvatar.CommodityCountChangeHelper(0, boosterData, -boosterCost);
			}
			else
			{
				if (!clientAvatar.HasEnoughDiamonds(speedUpCost, true, level))
				{
					return false;
				}

				clientAvatar.UseDiamonds(speedUpCost);
				clientAvatar.GetChangeListener().DiamondPurchaseMade(4, unit.GetGlobalID(), clientAvatar.GetUnitUpgradeLevel(unit) + 1, speedUpCost, level.GetVillageType());
			}

			FinishUpgrading(slot, true);

			return true;
		}

		public void FinishTempUpgrading(bool tick)
		{
			FinishUpgrading(m_temporaryUpgradeSlot, tick);
		}

		public void StartTempUpgrading(LogicCombatItemData data)
		{
			if (m_temporaryUpgradeSlot.GetUnit() == null && m_temporaryUpgradeSlot.CanUpgrade(data))
			{
				m_temporaryUpgradeSlot.StartUpgrading(data);
				m_parent.GetLevel().GetActionsTracker().StartedLabUpgrade(data);

				if (data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_PET)
				{
					m_parent.GetLevel().GetHomeOwnerAvatar().SetUpgradingPet(data);
				}
			}
		}

		public void StartUpgrading(LogicCombatItemData data)
		{
			if (m_upgradeSlot.GetUnit() == null && m_upgradeSlot.CanUpgrade(data))
			{
				m_upgradeSlot.StartUpgrading(data);
				m_parent.GetLevel().GetActionsTracker().StartedLabUpgrade(data);

				if (data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_PET)
				{
					m_parent.GetLevel().GetHomeOwnerAvatar().SetUpgradingPet(data);
				}
			}
		}
	}
}