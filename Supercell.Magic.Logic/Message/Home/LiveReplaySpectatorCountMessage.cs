using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	// Game.i64 v17.360.13 encode at 0x100da0994.
	public sealed class LiveReplaySpectatorCountMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 24462;

		private int m_attackerSpectatorCount;
		private int m_defenderSpectatorCount;

		public LiveReplaySpectatorCountMessage() : base(0)
		{
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 10;

		public override void Decode()
		{
			base.Decode();
			m_attackerSpectatorCount = m_stream.ReadInt();
			m_defenderSpectatorCount = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteInt(m_attackerSpectatorCount);
			m_stream.WriteInt(m_defenderSpectatorCount);
		}

		public override void Destruct()
		{
			base.Destruct();
			m_attackerSpectatorCount = 0;
			m_defenderSpectatorCount = 0;
		}

		public int GetAttackerSpectatorCount() => m_attackerSpectatorCount;

		public int GetDefenderSpectatorCount() => m_defenderSpectatorCount;
	}
}