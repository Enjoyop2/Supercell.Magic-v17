using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	public sealed class LogicMultiWarStats : LogicWarStats
	{
		private int m_warCount;
		private int m_warWins;
		private int m_personalMedalsReward;

		public override void Destruct()
		{
			m_warCount = 0;
			m_warWins = 0;
			m_personalMedalsReward = 0;
			base.Destruct();
		}

		/// <summary>LogicMultiWarStats::encode (0x100CD6350).</summary>
		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(m_warCount);
			encoder.WriteInt(m_warWins);
			encoder.WriteInt(m_personalMedalsReward);
		}

		/// <summary>LogicMultiWarStats::decode (0x100CD63AC).</summary>
		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_warCount = stream.ReadInt();
			m_warWins = stream.ReadInt();
			m_personalMedalsReward = stream.ReadInt();
		}

		public int GetWarCount()
		{
			return m_warCount;
		}

		public int GetWarWins()
		{
			return m_warWins;
		}

		public int GetPersonalMedalsReward()
		{
			return m_personalMedalsReward;
		}

		public void SetWarCount(int value) => m_warCount = value;

		public void SetWarWins(int value) => m_warWins = value;

		public void SetPersonalMedalsReward(int value) => m_personalMedalsReward = value;
	}
}