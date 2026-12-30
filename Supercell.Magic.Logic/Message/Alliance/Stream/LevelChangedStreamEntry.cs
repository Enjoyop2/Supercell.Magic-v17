using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class LevelChangedStreamEntry : StreamEntry
	{
		private int i_value96;
		private int i_value100;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_value96 = stream.ReadInt();
			i_value100 = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(i_value96);
			encoder.WriteInt(i_value100);
		}

		public override void Destruct()
		{
			base.Destruct();

			i_value96 = 0;
			i_value100 = 0;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.LEVEL_CHANGED;
		}
	}
}