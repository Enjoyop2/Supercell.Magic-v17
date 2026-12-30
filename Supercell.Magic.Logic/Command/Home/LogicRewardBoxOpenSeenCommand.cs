using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicRewardBoxOpenSeenCommand : LogicCommand
	{
		private int i_index;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_index = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_index);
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

			level.GetRewardBoxManager().BoxOpenSeen(i_index);
			return 0;
		}
	}
}