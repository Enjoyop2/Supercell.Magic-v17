using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	// Game.i64 v17.360.13 encode at 0x100cff770.
	public sealed class UseChallengeCodeMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 13214;

		private LogicLong m_challengeId;

		public UseChallengeCodeMessage() : base(0)
		{
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 23;

		public override void Decode()
		{
			base.Decode();
			m_challengeId = m_stream.ReadLong();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteLong(m_challengeId);
		}

		public override void Destruct()
		{
			base.Destruct();
			m_challengeId = null;
		}

		public void SetChallengeId(LogicLong value) => m_challengeId = value;
	}
}