using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100ca3068 / 0x100ca30c0.</summary>
	public sealed class RemoveWarSignupSelectionInAllianceStreamEntryMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 17635;

		private LogicLong m_streamEntryId;

		public RemoveWarSignupSelectionInAllianceStreamEntryMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_streamEntryId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();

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

			m_streamEntryId = null;
		}

		public LogicLong GetStreamEntryId() => m_streamEntryId;

		public void SetStreamEntryId(LogicLong value) => m_streamEntryId = value;
	}
}