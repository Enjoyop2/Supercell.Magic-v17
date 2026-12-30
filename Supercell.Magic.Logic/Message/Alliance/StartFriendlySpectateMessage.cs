using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	// Game.i64 v17.360.13 encode at 0x100cfe768.
	public sealed class StartFriendlySpectateMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 15758;

		private int i_type;

		private LogicLong m_challengeEntryId;

		public StartFriendlySpectateMessage() : base(0)
		{
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Decode()
		{
			base.Decode();
			i_type = m_stream.ReadInt();
			m_challengeEntryId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteInt(i_type);
			m_stream.WriteBoolean(m_challengeEntryId != null);
			if (m_challengeEntryId != null)
				m_stream.WriteLong(m_challengeEntryId);
		}

		public override void Destruct()
		{
			base.Destruct();
			i_type = 0;
			m_challengeEntryId = null;
		}

		public void SetType(int value) => i_type = value;

		public void SetChallengeEntryId(LogicLong value) => m_challengeEntryId = value;
	}
}