using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicEventSeenCommand : LogicCommand
	{
		private int i_timestamp;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_timestamp = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_timestamp);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.EVENT_SEEN;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			level.GetGameMode().GetCalendar().SetLastSeenTime(i_timestamp);
			return 0;
		}
	}
}