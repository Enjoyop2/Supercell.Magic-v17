using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicSetLastSeenCommand : LogicCommand
	{
		private int m_value;
		private int m_seenType;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_value = stream.ReadVInt();
			m_seenType = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_value);
			encoder.WriteVInt(m_seenType);
		}

		public override int Execute(LogicLevel level)
		{
			return level.GetLastSeenManager().SetLastSeen(m_seenType, m_value) ? 0 : -1;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_LAST_SEEN;
		}
	}
}