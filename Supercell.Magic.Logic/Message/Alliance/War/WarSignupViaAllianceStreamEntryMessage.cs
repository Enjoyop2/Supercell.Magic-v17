using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100cb1b30 / 0x100cb1b9c.</summary>
	public sealed class WarSignupViaAllianceStreamEntryMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 11614;

		private bool m_value152;
		private LogicLong m_streamEntryId;

		public WarSignupViaAllianceStreamEntryMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_value152 = m_stream.ReadBoolean();
			m_streamEntryId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteBoolean(m_value152);
			m_stream.WriteBoolean(m_streamEntryId != null);

			if (m_streamEntryId != null)
			{
				m_stream.WriteLong(m_streamEntryId);
			}
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();

			m_value152 = false;
			m_streamEntryId = null;
		}

		public bool GetValue152() => m_value152;

		public void SetValue152(bool value) => m_value152 = value;

		public LogicLong GetStreamEntryId() => m_streamEntryId;

		public void SetStreamEntryId(LogicLong value) => m_streamEntryId = value;
	}
}