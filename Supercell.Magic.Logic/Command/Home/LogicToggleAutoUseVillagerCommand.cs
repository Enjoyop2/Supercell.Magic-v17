using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicToggleAutoUseVillagerCommand : LogicCommand
	{
		private LogicVillagerApprenticeData m_villagerApprenticeData;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_villagerApprenticeData = (LogicVillagerApprenticeData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.VILLAGER_APPRENTICE);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			ByteStreamHelper.WriteDataReference(encoder, m_villagerApprenticeData);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.TOGGLE_AUTO_USE_VILLAGER;
		}

		public override void Destruct()
		{
			base.Destruct();
			m_villagerApprenticeData = null;
		}

		public override int Execute(LogicLevel level)
		{
			if (m_villagerApprenticeData == null)
			{
				return -1;
			}

			if (level.GetVillageType() != 0)
			{
				return -2;
			}

			LogicVillagerApprentice apprentice = level.GetVillagerApprenticeManager().GetApprentice(m_villagerApprenticeData.GetApprenticeType());

			if (apprentice == null)
			{
				return -4;
			}

			if (apprentice.GetState() == LogicVillagerApprentice.STATE_LOCKED)
			{
				return -5;
			}

			apprentice.SetRecurrentUsage(!apprentice.IsRecurrentUsage());
			return 0;
		}
	}
}