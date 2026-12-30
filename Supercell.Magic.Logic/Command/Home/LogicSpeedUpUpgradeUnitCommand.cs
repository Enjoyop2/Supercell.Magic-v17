using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSpeedUpUpgradeUnitCommand : LogicCommand
	{
		private int m_gameObjectId;
		private int m_costType;
		private LogicCombatItemData m_unitData;
		private LogicCommand m_command;

		public LogicSpeedUpUpgradeUnitCommand()
		{
			// LogicSpeedUpUpgradeUnitCommand.
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_gameObjectId = stream.ReadInt();
			m_unitData = ByteStreamHelper.ReadDataReference(stream) as LogicCombatItemData;
			m_costType = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_command = LogicCommandManager.DecodeCommand(stream);
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(m_gameObjectId);
			ByteStreamHelper.WriteDataReference(encoder, m_unitData);
			encoder.WriteInt(m_costType);
			encoder.WriteBoolean(m_command != null);

			if (m_command != null)
			{
				LogicCommandManager.EncodeCommand(encoder, m_command);
			}
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SPEED_UP_UPGRADE_UNIT;
		}

		public override void Destruct()
		{
			base.Destruct();
			m_gameObjectId = 0;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSpeedUpUpgradeUnitCommand::execute
			if (m_unitData == null)
			{
				return -2;
			}

			LogicBuilding building = level.GetGameObjectManagerAt(m_unitData.GetVillageType()).GetGameObjectByID(m_gameObjectId) as LogicBuilding;

			if (building == null)
			{
				return -1;
			}

			LogicUnitUpgradeComponent unitUpgradeComponent = building.GetUnitUpgradeComponent();

			if (unitUpgradeComponent == null)
			{
				return -3;
			}

			if (unitUpgradeComponent.GetCurrentlyUpgradedUnit() == m_unitData)
			{
				if (!unitUpgradeComponent.SpeedUp(m_costType))
				{
					return -5;
				}
			}
			else
			{
				LogicUnitUpgradeSlot temporaryUpgradeSlot = unitUpgradeComponent.GetTemporaryUpgradeSlot();

				if (temporaryUpgradeSlot == null || temporaryUpgradeSlot.GetUnit() != m_unitData)
				{
					return -7;
				}

				if (!unitUpgradeComponent.SpeedUpTemp(m_costType))
				{
					return -6;
				}
			}

			if (m_command != null)
			{
				int commandType = (int)m_command.GetCommandType();

				if (commandType >= 5000 && commandType < 7000)
				{
					m_command.Execute(level);
				}
			}

			return 0;
		}
	}
}