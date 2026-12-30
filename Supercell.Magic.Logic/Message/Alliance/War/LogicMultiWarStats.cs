using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	public sealed class LogicMultiWarStats : LogicWarStats
	{
		private int i_warCount;
		private int i_warWins;
		private int i_personalMedalsReward;

		public override void Destruct()
		{
			i_warCount = 0;
			i_warWins = 0;
			i_personalMedalsReward = 0;
			base.Destruct();
		}

		/// <summary>LogicMultiWarStats::encode (0x100CD6350).</summary>
		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(i_warCount);
			encoder.WriteInt(i_warWins);
			encoder.WriteInt(i_personalMedalsReward);
		}

		/// <summary>LogicMultiWarStats::decode (0x100CD63AC).</summary>
		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_warCount = stream.ReadInt();
			i_warWins = stream.ReadInt();
			i_personalMedalsReward = stream.ReadInt();
		}

		public int GetWarCount()
		{
			return i_warCount;
		}

		public int GetWarWins()
		{
			return i_warWins;
		}

		public int GetPersonalMedalsReward()
		{
			return i_personalMedalsReward;
		}

		public void SetWarCount(int value) => i_warCount = value;

		public void SetWarWins(int value) => i_warWins = value;

		public void SetPersonalMedalsReward(int value) => i_personalMedalsReward = value;
	}
}