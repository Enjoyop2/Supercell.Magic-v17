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

		private int i_unitType;
		private int i_unitCount;
		private int i_gameObjectId;
		private int i_slotId;

		public LogicCancelUnitProductionCommand()
		{
			// LogicCancelConstructionCommand.
		}

		public override void Decode(ByteStream stream)
		{
			i_gameObjectId = stream.ReadInt();
			i_unitType = stream.ReadInt();
			m_unitData = (LogicCombatItemData)ByteStreamHelper.ReadDataReference(stream, (i_unitType == 0 || i_unitType == 3) ? LogicDataType.CHARACTER : LogicDataType.SPELL);
			i_unitCount = stream.ReadInt();
			i_slotId = stream.ReadInt();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_gameObjectId);
			encoder.WriteInt(i_unitType);
			ByteStreamHelper.WriteDataReference(encoder, m_unitData);
			encoder.WriteInt(i_unitCount);
			encoder.WriteInt(i_slotId);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CANCEL_UNIT_PRODUCTION;
		}

		public override void Destruct()
		{
			base.Destruct();

			i_gameObjectId = 0;
			i_unitType = 0;
			i_slotId = 0;
			i_unitCount = 0;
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

			if (i_unitCount < 1)
			{
				return -1;
			}

			for (int i = 0; i < i_unitCount && production.RemoveUnit(m_unitData, i_slotId); i++)
			{
			}

			return 0;
		}
	}
}