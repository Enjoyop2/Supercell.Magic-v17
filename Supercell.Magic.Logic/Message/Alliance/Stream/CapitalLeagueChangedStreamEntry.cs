using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class CapitalLeagueChangedStreamEntry : StreamEntry
	{
		private int m_value100;
		private int m_value104;
		private int m_value96;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_value100 = stream.ReadVInt();
			m_value104 = stream.ReadVInt();
			m_value96 = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_value100);
			encoder.WriteVInt(m_value104);
			encoder.WriteVInt(m_value96);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_value100 = 0;
			m_value104 = 0;
			m_value96 = 0;
		}

		public override bool IsReactable()
		{
			return true;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.CAPITAL_LEAGUE_CHANGED;
		}
	}
}