using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicOpenRewardBoxCommand : LogicCommand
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
			return LogicCommandType.OPEN_REWARD_BOX;
		}

		public override int Execute(LogicLevel level)
		{
			if (level.GetRewardBoxManager().GetUnopenedBoxCount() < 1)
			{
				return -2;
			}

			level.GetRewardBoxManager().OpenBox(m_index, level.GetPlayerAvatar());
			return 0;
		}
	}
}