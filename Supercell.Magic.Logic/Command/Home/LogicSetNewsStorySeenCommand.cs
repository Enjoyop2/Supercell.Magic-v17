using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSetNewsStorySeenCommand : LogicCommand
	{
		private int m_lastNewsStorySeen;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_lastNewsStorySeen = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_lastNewsStorySeen);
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

			if (level.GetLastNewsStorySeen() >= m_lastNewsStorySeen)
			{
				return -2;
			}

			level.SetLastNewsStorySeen(m_lastNewsStorySeen);
			return 0;
		}
	}
}