using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicSetLastSeenCommand : LogicCommand
	{
		private int i_value;
		private int i_seenType;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_value = stream.ReadVInt();
			i_seenType = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_value);
			encoder.WriteVInt(i_seenType);
		}

		public override int Execute(LogicLevel level)
		{
			return level.GetLastSeenManager().SetLastSeen(i_seenType, i_value) ? 0 : -1;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_LAST_SEEN;
		}
	}
}