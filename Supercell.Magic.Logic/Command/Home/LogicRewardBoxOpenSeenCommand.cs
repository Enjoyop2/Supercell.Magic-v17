using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicRewardBoxOpenSeenCommand : LogicCommand
	{
		private int m_index;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_index = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_index);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.REWARD_BOX_OPEN_SEEN;
		}

		public override int Execute(LogicLevel level)
		{
			if (level.GetRewardBoxManager().GetOpenBoxCount() < 1)
			{
				return -2;
			}

			level.GetRewardBoxManager().BoxOpenSeen(m_index);
			return 0;
		}
	}
}