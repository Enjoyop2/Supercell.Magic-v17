using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicTrainUnitCommand : LogicCommand
	{
		private LogicCombatItemData m_unitData;

		private int m_unitType;
		private int m_trainCount;
		private int m_gameObjectId;
		private int m_slotId;

		public LogicTrainUnitCommand()
		{
			// LogicTrainUnitCommand.
		}

		public override void Decode(ByteStream stream)
		{
			m_gameObjectId = stream.ReadInt();
			m_unitType = stream.ReadInt();
			// v17.360.13 LogicTrainUnitCommand::decode (0x10093ece0): unitType 0 or 3 -> CHARACTER, else SPELL
			m_unitData = (LogicCombatItemData)ByteStreamHelper.ReadDataReference(stream, (m_unitType == 0 || m_unitType == 3) ? LogicDataType.CHARACTER : LogicDataType.SPELL);
			m_trainCount = stream.ReadInt();
			m_slotId = stream.ReadInt();

			if (!LogicDataTables.GetGlobals().UseDragInTraining())
			{
				m_slotId = -1;
			}

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(m_gameObjectId);
			encoder.WriteInt(m_unitType);
			ByteStreamHelper.WriteDataReference(encoder, m_unitData);
			encoder.WriteInt(m_trainCount);
			encoder.WriteInt(m_slotId);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.TRAIN_UNIT;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_gameObjectId = 0;
			m_unitType = 0;
			m_slotId = 0;
			m_trainCount = 0;
			m_unitData = null;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicTrainUnitCommand::execute (0x10093EAA0)
			if (level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
			{
				return -1;
			}

			if (m_trainCount < 1 || m_trainCount > 100)
			{
				return -20;
			}

			if (m_unitData == null || !level.GetCalendar().IsProductionEnabled(m_unitData) ||
				!level.GetSuperLicencesManager().IsAllowed(m_unitData))
			{
				return -50;
			}

			LogicUnitProduction production = level.GetGameObjectManagerAt(0).GetUnitProduction(m_unitData.GetProductionQueueType());

			if (production == null || !production.CanAddUnitToQueue(m_unitData, false))
			{
				return -40;
			}

			// Not in Game.i64: a slot the queue does not have leaves a gap in it, which crashes the server.
			if (m_slotId < -1 || m_slotId > production.GetSlotCount())
			{
				return -41;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			for (int i = 0; i < m_trainCount && production.CanAddUnitToQueue(m_unitData, false); i++)
			{
				if (playerAvatar.GetFreeUnitCount(m_unitData) > 0)
				{
					playerAvatar.CommodityCountChangeHelper(9, m_unitData, -1);
				}

				// The queue gets shorter when the added unit joins two slots of the same troop.
				int slotCount = production.GetSlotCount();
				production.AddUnitToQueue(m_unitData, m_slotId == -1 ? slotCount : LogicMath.Min(m_slotId, slotCount), false);
			}

			return 0;
		}
	}
}