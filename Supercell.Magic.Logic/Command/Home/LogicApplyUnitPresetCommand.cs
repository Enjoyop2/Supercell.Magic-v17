using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicApplyUnitPresetCommand : LogicCommand
	{
		private int i_presetId;
		private bool b_value16;

		public LogicApplyUnitPresetCommand()
		{
			// LogicApplyUnitPresetCommand.
		}

		public override void Decode(ByteStream stream)
		{
			i_presetId = stream.ReadByte();
			b_value16 = stream.ReadBoolean();
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteByte((byte)i_presetId);
			encoder.WriteBoolean(b_value16);
			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.APPLY_UNIT_PRESET;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicApplyUnitPresetCommand::execute (0x10081EBAC)
			if (level.GetVillageType() != 0)
			{
				return -1;
			}

			LogicGlobals globals = LogicDataTables.GetGlobals();

			if (!globals.EnablePresets() || level.GetHomeOwnerAvatar().GetTownHallLevel() < globals.GetEnablePresetsTownHallLevel())
			{
				return -2;
			}

			// Ids are one above the saved army they name, so Game.i64 never trains the seventh army here.
			if (i_presetId > 6)
			{
				return -3;
			}

			// 0 is the army of the last attack.
			LogicArrayList<LogicDataSlot> slots = i_presetId == 0 ? level.GetHomeOwnerAvatar().GetPresetUnitList(0) : level.GetArmyPreset(i_presetId - 1);

			if (!IsCapacityAvailable(slots, level))
			{
				return -4;
			}

			ApplyPreset(slots, level);
			return 0;
		}

		/// <summary>The whole army has to fit the queues, or with b_value16 at least one of its units.</summary>
		private bool IsCapacityAvailable(LogicArrayList<LogicDataSlot> slots, LogicLevel level)
		{
			for (int type = 0; type <= LogicCombatItemData.COMBAT_ITEM_TYPE_PET; type++)
			{
				LogicUnitProduction production = level.GetGameObjectManagerAt(0).GetUnitProduction(type);

				if (production == null)
				{
					continue;
				}

				int availableCapacity = production.GetAvailableTrainingCapacity();
				int requiredCapacity = 0;

				for (int i = 0; i < slots.Size(); i++)
				{
					LogicCombatItemData data = (LogicCombatItemData)slots[i].GetData();

					if (data.GetProductionQueueType() == type && level.GetCalendar().IsProductionEnabled(data))
					{
						requiredCapacity += data.GetHousingSpace() * slots[i].GetCount();

						if (b_value16 && data.GetHousingSpace() <= availableCapacity)
						{
							return true;
						}
					}
				}

				if (!b_value16 && requiredCapacity > availableCapacity)
				{
					return false;
				}
			}

			return !b_value16;
		}

		private void ApplyPreset(LogicArrayList<LogicDataSlot> slots, LogicLevel level)
		{
			if (b_value16 || i_presetId == 0)
			{
				slots = Sort(slots);
			}

			for (int i = 0; i < slots.Size(); i++)
			{
				LogicCombatItemData data = (LogicCombatItemData)slots[i].GetData();
				LogicUnitProduction production = level.GetGameObjectManagerAt(0).GetUnitProduction(data.GetProductionQueueType());

				if (production == null || !level.GetCalendar().IsProductionEnabled(data) || !level.GetSuperLicencesManager().IsAllowed(data))
				{
					continue;
				}

				int count = slots[i].GetCount();

				if (b_value16)
				{
					count = LogicMath.Min(count, production.GetAvailableTrainingCapacity() / data.GetHousingSpace());
				}

				for (int j = 0; j < count && production.CanAddUnitToQueue(data, true); j++)
				{
					production.AddUnitToQueue(data, production.GetSlotCount(), true);
				}
			}
		}

		private LogicArrayList<LogicDataSlot> Sort(LogicArrayList<LogicDataSlot> slots)
		{
			LogicArrayList<LogicDataSlot> sorted = new LogicArrayList<LogicDataSlot>(slots.Size());

			for (int i = 0; i < slots.Size(); i++)
			{
				int index = sorted.Size();

				while (index > 0 && IsTrainedBefore((LogicCombatItemData)slots[i].GetData(), (LogicCombatItemData)sorted[index - 1].GetData()))
				{
					index -= 1;
				}

				sorted.Add(index, slots[i]);
			}

			return sorted;
		}

		private bool IsTrainedBefore(LogicCombatItemData data, LogicCombatItemData other)
		{
			if (b_value16 && data.GetHousingSpace() != other.GetHousingSpace())
			{
				return data.GetHousingSpace() > other.GetHousingSpace();
			}

			return LogicApplyUnitPresetCommand.GetTrainingOrder(data) < LogicApplyUnitPresetCommand.GetTrainingOrder(other);
		}

		private static int GetTrainingOrder(LogicCombatItemData data)
		{
			return 1000 * data.GetProductionQueueType() + 100 * data.GetUnitOfType() + data.GetRequiredProductionHouseLevel();
		}
	}
}