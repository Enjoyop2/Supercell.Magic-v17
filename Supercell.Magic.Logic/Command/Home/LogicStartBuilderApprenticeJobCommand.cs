using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicStartBuilderApprenticeJobCommand : LogicCommand
	{
		private int i_targetId;
		private int i_forgeSlot;
		private bool b_recurrentUsage;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_forgeSlot = stream.ReadVInt();
			b_recurrentUsage = stream.ReadBoolean();
			i_targetId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_forgeSlot);
			encoder.WriteBoolean(b_recurrentUsage);
			encoder.WriteVInt(i_targetId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.START_BUILDER_APPRENTICE_JOB;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			if (i_targetId == 0)
			{
				return -1;
			}

			if (level.GetVillageType() != 0)
			{
				return -2;
			}

			if (level.GetState() != 1)
			{
				return -10;
			}

			LogicBuilderApprentice apprentice = (LogicBuilderApprentice)level.GetVillagerApprenticeManager().GetApprentice(LogicVillagerApprenticeData.TYPE_BUILDER);

			if (apprentice == null)
			{
				return -4;
			}

			if (apprentice.GetState() != LogicVillagerApprentice.STATE_READY)
			{
				return -5;
			}

			if (apprentice.GetLevel() < 0)
			{
				return -6;
			}

			if (LogicGamePlayUtil.GetWorkTimeRemaining(level, i_targetId, i_forgeSlot) == 0)
			{
				return -8;
			}

			apprentice.SetRecurrentUsage(b_recurrentUsage);
			apprentice.StartJob(level, apprentice.GetData().GetBoostTimeSeconds(apprentice.GetLevel()), i_targetId, i_forgeSlot);
			level.GetVillagerApprenticeManager().StartCooldown(LogicDataTables.GetGlobals().GetVillagersCooldownTime());
			return 0;
		}
	}
}