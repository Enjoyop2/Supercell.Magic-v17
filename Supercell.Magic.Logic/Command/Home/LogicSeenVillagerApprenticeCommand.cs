using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSeenVillagerApprenticeCommand : LogicCommand
	{
		private int m_type;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_type = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_type);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SEEN_VILLAGER_APPRENTICE;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			if (level.GetVillagerApprenticeManager().GetHasSeenVillagerApprentice(m_type))
			{
				return -2;
			}

			level.GetVillagerApprenticeManager().SetHasSeenVillagerApprentice(m_type, true);
			return 0;
		}
	}
}