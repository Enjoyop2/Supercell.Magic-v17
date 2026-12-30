using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class CapitalLeagueChangedStreamEntry : StreamEntry
	{
		private int i_value100;
		private int i_value104;
		private int i_value96;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_value100 = stream.ReadVInt();
			i_value104 = stream.ReadVInt();
			i_value96 = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_value100);
			encoder.WriteVInt(i_value104);
			encoder.WriteVInt(i_value96);
		}

		public override void Destruct()
		{
			base.Destruct();

			i_value100 = 0;
			i_value104 = 0;
			i_value96 = 0;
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