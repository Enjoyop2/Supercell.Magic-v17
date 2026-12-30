using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 AllianceDistrictBattleReplayDataMessage (0x100c1e5fc / 0x100c1e688).</summary>
	public sealed class AllianceDistrictBattleReplayDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 22018;

		private int i_value144;

		private byte[] m_compressedReplayDataJSON;
		private CapitalLoadingContext m_capitalContext;
		private LogicLong m_entryId;
		private LogicLong m_value176;

		public AllianceDistrictBattleReplayDataMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public byte[] GetCompressedReplayDataJSON() => m_compressedReplayDataJSON;

		public void SetCompressedReplayDataJSON(byte[] value)
		{
			m_compressedReplayDataJSON = value;
			i_value144 = value?.Length ?? -1;
		}

		public CapitalLoadingContext GetCapitalContext() => m_capitalContext;

		public void SetCapitalContext(CapitalLoadingContext value) => m_capitalContext = value;

		public LogicLong GetEntryId() => m_entryId;

		public void SetEntryId(LogicLong value) => m_entryId = value;

		public LogicLong GetValue176() => m_value176;

		public void SetValue176(LogicLong value) => m_value176 = value;

		public override void Decode()
		{
			base.Decode();
			i_value144 = m_stream.ReadBytesLength();
			m_compressedReplayDataJSON = m_stream.ReadBytes(i_value144, 900000);
			m_capitalContext = new CapitalLoadingContext();
			m_capitalContext.Decode(m_stream);
			m_entryId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
			m_value176 = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBytes(m_compressedReplayDataJSON, i_value144);
			m_capitalContext.Encode(m_stream);
			m_stream.WriteBoolean(m_entryId != null);
			if (m_entryId != null)
				m_stream.WriteLong(m_entryId);
			m_stream.WriteBoolean(m_value176 != null);
			if (m_value176 != null)
				m_stream.WriteLong(m_value176);
		}
	}
}