using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicReorderTrainingCommand : LogicCommand
	{
		private int m_productionType;
		private int m_slotIdx;
		private int m_dragIdx;

		public override void Decode(ByteStream stream)
		{
			m_productionType = stream.ReadInt();
			m_slotIdx = stream.ReadInt();
			m_dragIdx = stream.ReadInt();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(m_productionType);
			encoder.WriteInt(m_slotIdx);
			encoder.WriteInt(m_dragIdx);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.REORDER_TRAINING;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicReorderTrainingCommand::execute (0x1008B515C)
			if (!LogicDataTables.GetGlobals().UseDragInTraining())
			{
				return -51;
			}

			LogicUnitProduction unitProduction = level.GetGameObjectManager().GetUnitProduction(m_productionType);

			if (unitProduction == null)
			{
				return -6;
			}

			if (m_slotIdx >= unitProduction.GetSlotCount())
			{
				return -1;
			}

			if (m_dragIdx > unitProduction.GetSlotCount())
			{
				return -2;
			}

			if (m_slotIdx < 0)
			{
				return -3;
			}

			if (m_dragIdx < 0)
			{
				return -4;
			}

			return unitProduction.DragSlot(m_slotIdx, m_dragIdx) ? 0 : -5;
		}
	}
}