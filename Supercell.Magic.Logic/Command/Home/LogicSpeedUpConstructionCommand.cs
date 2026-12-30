using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSpeedUpConstructionCommand : LogicCommand
	{
		private int m_gameObjectId;
		private int m_villageType;
		private int m_boosterType;
		private LogicSpecialAbilityData m_specialAbilityData;

		public LogicSpeedUpConstructionCommand()
		{
			// LogicSpeedUpConstructionCommand.
		}

		public LogicSpeedUpConstructionCommand(int gameObjectId)
		{
			m_gameObjectId = gameObjectId;
		}

		public override void Decode(ByteStream stream)
		{
			// v17.360.13 LogicSpeedUpConstructionCommand::decode (0x100910c64)
			m_gameObjectId = stream.ReadVInt();
			m_villageType = stream.ReadVInt();
			m_boosterType = stream.ReadVInt();
			m_specialAbilityData = (LogicSpecialAbilityData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.SPECIAL_ABILITY);

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(m_gameObjectId);
			encoder.WriteVInt(m_villageType);
			encoder.WriteVInt(m_boosterType);
			ByteStreamHelper.WriteDataReference(encoder, m_specialAbilityData);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SPEED_UP_CONSTRUCTION;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSpeedUpConstructionCommand::execute
			if (m_villageType < 0 || m_villageType > 1)
			{
				return -5;
			}

			LogicGameObject gameObject = level.GetGameObjectManagerAt(m_villageType).GetGameObjectByID(m_gameObjectId);

			if (gameObject == null)
			{
				return -5;
			}

			switch (gameObject.GetGameObjectType())
			{
				case LogicGameObjectType.BUILDING:
					LogicWeaponComponent weaponComponent = gameObject.GetWeaponComponent();

					if (weaponComponent != null && weaponComponent.IsUpgrading())
					{
						return weaponComponent.SpeedUpUpgrading(m_boosterType) ? 0 : -4;
					}

					LogicSeasonalDefenseComponent seasonalDefenseComponent = gameObject.GetSeasonalDefenseComponent();

					if (seasonalDefenseComponent != null && seasonalDefenseComponent.IsArchetypeUpgrading(m_specialAbilityData))
					{
						LogicSeasonalDefenseModuleData moduleData = seasonalDefenseComponent.GetUpgradingModuleForArchetype(m_specialAbilityData);
						return seasonalDefenseComponent.SpeedUpUpgrading(moduleData, m_boosterType) ? 0 : -5;
					}

					return ((LogicBuilding)gameObject).SpeedUpConstruction(m_boosterType) ? 0 : -1;
				case LogicGameObjectType.TRAP:
					return ((LogicTrap)gameObject).SpeedUpConstruction(m_boosterType) ? 0 : -2;
				case LogicGameObjectType.VILLAGE_OBJECT:
					return ((LogicVillageObject)gameObject).SpeedUpCostruction() ? 0 : -1;
				default:
					return -3;
			}
		}
	}
}