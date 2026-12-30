using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Scoring
{
	/// <summary>v17.360.13, AskForLastAvatarTournamentResultsMessage::encode at 0x100dd3488.</summary>
	public sealed class AskForLastAvatarTournamentResultsMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 12461;

		private LogicLong m_avatarId;

		public AskForLastAvatarTournamentResultsMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			if (m_stream.ReadBoolean())
				m_avatarId = m_stream.ReadLong();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_avatarId != null);
			if (m_avatarId != null)
				m_stream.WriteLong(m_avatarId);
		}

		public void SetAvatarId(LogicLong id)
		{
			m_avatarId = id;
		}

		public override short GetMessageType()
		{
			return AskForLastAvatarTournamentResultsMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 13;
		}

		public override void Destruct()
		{
			base.Destruct();
			m_avatarId = null;
		}
	}
}