using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class LeagueChangedStreamEntry : StreamEntry
	{
		private int i_value100;
		private int i_value96;
		private int i_value104;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_value100 = stream.ReadInt();
			i_value96 = stream.ReadInt();
			i_value104 = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(i_value100);
			encoder.WriteInt(i_value96);
			encoder.WriteInt(i_value104);
		}

		public override void Destruct()
		{
			base.Destruct();

			i_value100 = 0;
			i_value96 = 0;
			i_value104 = 0;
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