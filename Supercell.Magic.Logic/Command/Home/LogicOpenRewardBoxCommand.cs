using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicOpenRewardBoxCommand : LogicCommand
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
			return LogicCommandType.OPEN_REWARD_BOX;
		}

		public override int Execute(LogicLevel level)
		{
			if (level.GetRewardBoxManager().GetUnopenedBoxCount() < 1)
			{
				return -2;
			}

			level.GetRewardBoxManager().OpenBox(i_index, level.GetPlayerAvatar());
			return 0;
		}
	}
}