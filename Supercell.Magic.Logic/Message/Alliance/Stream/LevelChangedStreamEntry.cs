using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class LevelChangedStreamEntry : StreamEntry
	{
		private int m_value96;
		private int m_value100;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_value96 = stream.ReadInt();
			m_value100 = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(m_value96);
			encoder.WriteInt(m_value100);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_value96 = 0;
			m_value100 = 0;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.LEVEL_CHANGED;
		}
	}
}