using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicReorderTrainingCommand : LogicCommand
	{
		private int i_productionType;
		private int i_slotIdx;
		private int i_dragIdx;

		public override void Decode(ByteStream stream)
		{
			i_productionType = stream.ReadInt();
			i_slotIdx = stream.ReadInt();
			i_dragIdx = stream.ReadInt();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_productionType);
			encoder.WriteInt(i_slotIdx);
			encoder.WriteInt(i_dragIdx);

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

			LogicUnitProduction unitProduction = level.GetGameObjectManager().GetUnitProduction(i_productionType);

			if (unitProduction == null)
			{
				return -6;
			}

			if (i_slotIdx >= unitProduction.GetSlotCount())
			{
				return -1;
			}

			if (i_dragIdx > unitProduction.GetSlotCount())
			{
				return -2;
			}

			if (i_slotIdx < 0)
			{
				return -3;
			}

			if (i_dragIdx < 0)
			{
				return -4;
			}

			return unitProduction.DragSlot(i_slotIdx, i_dragIdx) ? 0 : -5;
		}
	}
}