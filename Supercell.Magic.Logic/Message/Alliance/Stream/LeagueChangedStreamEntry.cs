using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class LeagueChangedStreamEntry : StreamEntry
	{
		private int m_value100;
		private int m_value96;
		private int m_value104;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_value100 = stream.ReadInt();
			m_value96 = stream.ReadInt();
			m_value104 = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(m_value100);
			encoder.WriteInt(m_value96);
			encoder.WriteInt(m_value104);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_value100 = 0;
			m_value96 = 0;
			m_value104 = 0;
		}

		public override bool IsReactable()
		{
			return true;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.LEAGUE_CHANGED;
		}
	}
}