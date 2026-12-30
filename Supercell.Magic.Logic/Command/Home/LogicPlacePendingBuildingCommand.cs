using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicPlacePendingBuildingCommand : LogicCommand
	{
		private int m_stage;
		private int m_x;
		private int m_y;
		private int m_upgradeLevel;

		private LogicGameObjectData m_gameObjectData;

		public LogicPlacePendingBuildingCommand()
		{
		}

		public LogicPlacePendingBuildingCommand(LogicGameObjectData data, int upgradeLevel, int x, int y, int stage)
		{
			m_gameObjectData = data;
			m_upgradeLevel = upgradeLevel;
			m_x = x;
			m_y = y;
			m_stage = stage;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_stage = stream.ReadVInt();
			m_x = stream.ReadVInt();
			m_y = stream.ReadVInt();
			// Not in Game.i64: data that cannot be placed is refused instead of being read as a game object.
			m_gameObjectData = ByteStreamHelper.ReadDataReference(stream) as LogicGameObjectData;
			m_upgradeLevel = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_stage);
			encoder.WriteVInt(m_x);
			encoder.WriteVInt(m_y);
			ByteStreamHelper.WriteDataReference(encoder, m_gameObjectData);
			encoder.WriteVInt(m_upgradeLevel);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.PLACE_PENDING_BUILDING;
		}

		public override void Destruct()
		{
			base.Destruct();
			m_gameObjectData = null;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicPlacePendingBuildingCommand::execute (0x1008A0FC0)
			if (m_gameObjectData == null)
			{
				return -1;
			}

			if (m_gameObjectData.GetVillageType() != level.GetVillageType())
			{
				return -2;
			}

			if (!m_gameObjectData.IsEnabledOnStage(m_stage))
			{
				return -4;
			}

			if (!level.IsStageUnlocked(level.GetVillageType(), m_stage))
			{
				return -5;
			}

			if (level.GetUnplacedBuildingCount(m_gameObjectData, m_upgradeLevel) < 1)
			{
				switch (m_gameObjectData)
				{
					case LogicDecoData storedDecoData:
						return PlaceStoredDecoration(level, storedDecoData);
					case LogicHeroFlagData heroFlagData:
						return PlaceHeroFlag(level, heroFlagData);
					default:
						return 0;
				}
			}

			switch (m_gameObjectData)
			{
				case LogicBuildingData buildingData:
					return PlaceBuilding(level, buildingData);
				case LogicTrapData trapData:
					return PlaceTrap(level, trapData);
				case LogicDecoData decoData:
					return PlaceDecoration(level, decoData);
				default:
					return -3;
			}
		}

		private int PlaceStoredDecoration(LogicLevel level, LogicDecoData decoData)
		{
			if (!level.IsValidPlaceForDecoration(m_x, m_y, m_stage, decoData.GetWidth(), decoData.GetHeight(), null))
			{
				return -11;
			}

			LogicDeco deco = level.GetFirstStoredDecoration(decoData);

			if (deco == null)
			{
				return -10;
			}

			deco.SetPositionXY(m_x << 9, m_y << 9, m_stage);
			return 0;
		}

		private int PlaceHeroFlag(LogicLevel level, LogicHeroFlagData heroFlagData)
		{
			LogicHeroTavernComponent heroTavernComponent = level.GetGameObjectManagerAt(0).GetHeroTavern()?.GetHeroTavernComponent();

			if (heroTavernComponent == null)
			{
				return -20;
			}

			if (!heroTavernComponent.IsMissingPlacedFlags())
			{
				return -21;
			}

			if (!level.IsValidPlaceForBuilding(m_x, m_y, m_stage, heroFlagData.GetWidth(), heroFlagData.GetHeight(), null))
			{
				return -12;
			}

			LogicHeroFlag heroFlag = (LogicHeroFlag)LogicGameObjectFactory.CreateGameObject(heroFlagData, level, level.GetVillageType(), m_stage);

			heroFlag.SetInitialPosition(m_x << 9, m_y << 9);
			heroFlag.SetInitialHero(false, level.GetActiveLayout(heroFlagData.GetVillageType()));
			level.GetGameObjectManager().AddGameObject(heroFlag, -1);

			UpdateShopSeenFlags(level);
			return 0;
		}

		private int PlaceBuilding(LogicLevel level, LogicBuildingData buildingData)
		{
			if (!level.IsValidPlaceForBuilding(m_x, m_y, m_stage, buildingData.GetWidth(), buildingData.GetHeight(), null))
			{
				return 0;
			}

			LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
			LogicHeroData heroData = buildingData.IsHeroBarrack() ? buildingData.GetHeroData() : null;

			int townHallLevel = buildingData.GetVillageType() == 1 ? homeOwnerAvatar.GetVillage2TownHallLevel() : homeOwnerAvatar.GetTownHallLevel();

			if (heroData != null && m_upgradeLevel > heroData.GetMaxUpgradeLevelForTownHallLevel(townHallLevel))
			{
				return -66;
			}

			if (!HasRoomOnStage(level))
			{
				return -67;
			}

			level.UnplacedBuildingConsumed(buildingData, m_upgradeLevel);

			int upgradeLevel = m_upgradeLevel;

			if (heroData != null && upgradeLevel >= 1)
			{
				if (homeOwnerAvatar.GetUnitUpgradeLevel(heroData) < upgradeLevel)
				{
					homeOwnerAvatar.CommodityCountChangeHelper(1, heroData, upgradeLevel);
				}

				upgradeLevel = 0;
			}

			LogicBuilding building = (LogicBuilding)LogicGameObjectFactory.CreateGameObject(buildingData, level, level.GetVillageType(), m_stage);

			building.SetInitialPosition(m_x << 9, m_y << 9);
			level.GetGameObjectManager().AddGameObject(building, -1);
			building.FinishConstruction(false, true);
			building.SetUpgradeLevel(upgradeLevel);
			ConfigureBuilding(building);
			building.GetVillage2UnitComponent(false)?.AssignFirstUnusedSlot(false);

			UpdateDefensiveLayout(level);
			UpdateShopSeenFlags(level);
			return 0;
		}

		/// <summary>Fills the cauldron of the Halloween event, and gives a hero hall the heroes that the player had before it.</summary>
		private void ConfigureBuilding(LogicBuilding building)
		{
			// v17.360.13 LogicPlacePendingBuildingCommand::configureBuilding (0x1008A1774)
			LogicBuildingData buildingData = building.GetBuildingData();

			if (buildingData == LogicDataTables.GetClashoweenBuildingData())
			{
				building.GetResourceProductionComponent()?.SetResourceAmount(buildingData.GetResourceMax(0));
			}

			LogicHeroTavernComponent heroTavernComponent = building.GetHeroTavernComponent();

			if (heroTavernComponent == null)
			{
				return;
			}

			int migratedLevel = building.GetLevel().GetHomeOwnerAvatar().GetMigratedHeroTavernLevel(building.GetVillageType());

			if (migratedLevel < 0)
			{
				return;
			}

			if (migratedLevel != building.GetUpgradeLevel())
			{
				building.SetUpgradeLevel(migratedLevel);
			}

			heroTavernComponent.FinalizeMigration();
		}

		private int PlaceTrap(LogicLevel level, LogicTrapData trapData)
		{
			if (!level.IsValidPlaceForBuilding(m_x, m_y, m_stage, trapData.GetWidth(), trapData.GetHeight(), null))
			{
				return 0;
			}

			if (!HasRoomOnStage(level))
			{
				return -68;
			}

			level.UnplacedBuildingConsumed(trapData, m_upgradeLevel);

			LogicTrap trap = (LogicTrap)LogicGameObjectFactory.CreateGameObject(trapData, level, level.GetVillageType(), m_stage);

			trap.FinishConstruction(false);
			trap.SetInitialPosition(m_x << 9, m_y << 9);
			trap.SetUpgradeLevel(m_upgradeLevel);
			level.GetGameObjectManager().AddGameObject(trap, -1);

			UpdateDefensiveLayout(level);
			UpdateShopSeenFlags(level);
			return 0;
		}

		private int PlaceDecoration(LogicLevel level, LogicDecoData decoData)
		{
			if (!level.IsValidPlaceForDecoration(m_x, m_y, m_stage, decoData.GetWidth(), decoData.GetHeight(), null))
			{
				return 0;
			}

			level.UnplacedBuildingConsumed(decoData, m_upgradeLevel);

			LogicDeco deco = (LogicDeco)LogicGameObjectFactory.CreateGameObject(decoData, level, level.GetVillageType(), m_stage);

			deco.SetInitialPosition(m_x << 9, m_y << 9);
			level.GetGameObjectManager().AddGameObject(deco, -1);
			deco.OnDecoPlaced();

			UpdateShopSeenFlags(level);
			return 0;
		}

		private bool HasRoomOnStage(LogicLevel level)
		{
			return level.GetVillageType() != 1 ||
				   LogicGamePlayUtil.CanAddToBuilderBaseStage(m_gameObjectData, 1, level, m_stage, level.GetActiveLayout(1), false, null);
		}

		private void UpdateDefensiveLayout(LogicLevel level)
		{
			if (level.GetVillageType() == 1 || level.GetValue1296() != null)
			{
				level.SetDefensiveLayout(level.GetActiveLayout(level.GetVillageType()));
			}
		}

		private void UpdateShopSeenFlags(LogicLevel level)
		{
			int count = level.GetUnlockedShopItemCount(m_gameObjectData, 0);

			if (count >= 1)
			{
				level.SetUnlockedShopItemCount(m_gameObjectData, m_gameObjectData.GetInstanceID(), count - 1, 0);
			}
		}
	}
}