using System;

using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicCancelUnitProductionCommand : LogicCommand
	{
		private LogicCombatItemData m_unitData;

		private int m_unitType;
		private int m_unitCount;
		private int m_gameObjectId;
		private int m_slotId;

		public LogicCancelUnitProductionCommand()
		{
			// LogicCancelConstructionCommand.
		}

		public override void Decode(ByteStream stream)
		{
			m_gameObjectId = stream.ReadInt();
			m_unitType = stream.ReadInt();
			m_unitData = (LogicCombatItemData)ByteStreamHelper.ReadDataReference(stream, (m_unitType == 0 || m_unitType == 3) ? LogicDataType.CHARACTER : LogicDataType.SPELL);
			m_unitCount = stream.ReadInt();
			m_slotId = stream.ReadInt();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(m_gameObjectId);
			encoder.WriteInt(m_unitType);
			ByteStreamHelper.WriteDataReference(encoder, m_unitData);
			encoder.WriteInt(m_unitCount);
			encoder.WriteInt(m_slotId);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CANCEL_UNIT_PRODUCTION;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_gameObjectId = 0;
			m_unitType = 0;
			m_slotId = 0;
			m_unitCount = 0;
			m_unitData = null;
		}

		public override int Execute(LogicLevel level)
		{
			if (m_unitData == null)
			{
				return -24;
			}

			LogicUnitProduction production = level.GetGameObjectManager().GetUnitProduction(m_unitData.GetProductionQueueType());

			if (production == null)
			{
				return -25;
			}

			if (production.IsLocked())
			{
				return -23;
			}

			if (m_unitCount < 1)
			{
				return -1;
			}

			for (int i = 0; i < m_unitCount && production.RemoveUnit(m_unitData, m_slotId); i++)
			{
			}

			return 0;
		}
	}
}