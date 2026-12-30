using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidAttackReplayEntry (0x100d4594c / 0x100d45a28).</summary>
	public sealed class CapitalRaidAttackReplayEntry
	{
		private LogicLong m_raidId;
		private LogicLong m_replayId;
		private int m_value40;
		private LogicLong m_streamId;
		private int m_value32;
		private int m_value36;

		public LogicLong GetRaidId() => m_raidId;

		public void SetRaidId(LogicLong value) => m_raidId = value;

		public LogicLong GetReplayId() => m_replayId;

		public void SetReplayId(LogicLong value) => m_replayId = value;

		public int GetValue40() => m_value40;

		public void SetValue40(int value) => m_value40 = value;

		public LogicLong GetStreamId() => m_streamId;

		public void SetStreamId(LogicLong value) => m_streamId = value;

		public int GetValue32() => m_value32;

		public void SetValue32(int value) => m_value32 = value;

		public int GetValue36() => m_value36;

		public void SetValue36(int value) => m_value36 = value;

		public void Decode(ByteStream stream)
		{
			m_raidId = stream.ReadBoolean() ? stream.ReadLong() : null;
			m_replayId = stream.ReadBoolean() ? stream.ReadLong() : null;
			m_value40 = stream.ReadVInt();
			m_streamId = stream.ReadBoolean() ? stream.ReadLong() : null;
			m_value32 = stream.ReadVInt();
			m_value36 = stream.ReadVInt();
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteBoolean(m_raidId != null);
			if (m_raidId != null)
				encoder.WriteLong(m_raidId);
			encoder.WriteBoolean(m_replayId != null);
			if (m_replayId != null)
				encoder.WriteLong(m_replayId);
			encoder.WriteVInt(m_value40);
			encoder.WriteBoolean(m_streamId != null);
			if (m_streamId != null)
				encoder.WriteLong(m_streamId);
			encoder.WriteVInt(m_value32);
			encoder.WriteVInt(m_value36);
		}
	}
}