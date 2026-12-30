using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	/// <summary>v17.360.13, StartLegendDefenceLiveSpectateMessage::encode at 0x100daa278.</summary>
	public sealed class StartLegendDefenceLiveSpectateMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 18958;

		private LogicLong m_attackerAvatarId;

		public StartLegendDefenceLiveSpectateMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			m_attackerAvatarId = m_stream.ReadLong();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteLong(m_attackerAvatarId);
		}

		public void SetAttackerAvatarId(LogicLong id)
		{
			m_attackerAvatarId = id;
		}

		public override short GetMessageType()
		{
			return StartLegendDefenceLiveSpectateMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();
			m_attackerAvatarId = null;
		}
	}
}