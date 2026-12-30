using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSetNewsStorySeenCommand : LogicCommand
	{
		private int i_lastNewsStorySeen;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_lastNewsStorySeen = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_lastNewsStorySeen);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_NEWS_STORY_SEEN;
		}

		public override int Execute(LogicLevel level)
		{
			if (level.GetState() != 1)
			{
				return -1;
			}

			if (level.GetLastNewsStorySeen() >= i_lastNewsStorySeen)
			{
				return -2;
			}

			level.SetLastNewsStorySeen(i_lastNewsStorySeen);
			return 0;
		}
	}
}