using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	// Game.i64 v17.360.13 encode at 0x100ce5eb4.
	public sealed class AcceptChallengeMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 16008;

		private int m_layout = -1;

		private LogicLong m_entryId;

		public AcceptChallengeMessage() : base(0)
		{
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Decode()
		{
			base.Decode();
			m_entryId = m_stream.ReadLong();
			m_layout = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteLong(m_entryId);
			m_stream.WriteInt(m_layout);
		}

		public override void Destruct()
		{
			base.Destruct();
			m_entryId = null;
			m_layout = -1;
		}

		public void SetEntryId(LogicLong value) => m_entryId = value;

		public void SetLayout(int value) => m_layout = value;
	}
}