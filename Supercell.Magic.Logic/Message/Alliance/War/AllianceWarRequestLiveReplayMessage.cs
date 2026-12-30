using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100ccdba8 / 0x100ccdbd0.</summary>
	public sealed class AllianceWarRequestLiveReplayMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 18762;

		private LogicLong m_targetAvatarId;

		public AllianceWarRequestLiveReplayMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_targetAvatarId = m_stream.ReadLong();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_targetAvatarId);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 25;

		public override void Destruct()
		{
			base.Destruct();

			m_targetAvatarId = null;
		}

		public LogicLong GetTargetAvatarId() => m_targetAvatarId;

		public void SetTargetAvatarId(LogicLong value) => m_targetAvatarId = value;
	}
}