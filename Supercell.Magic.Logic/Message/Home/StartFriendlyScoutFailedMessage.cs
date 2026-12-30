using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	// Game.i64 v17.360.13 encode at 0x100cfc854.
	public sealed class StartFriendlyScoutFailedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 24132;

		private int m_value144;

		public StartFriendlyScoutFailedMessage() : base(0)
		{
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 9;

		public override void Decode()
		{
			base.Decode();
			m_value144 = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteInt(m_value144);
		}

		public override void Destruct()
		{
			base.Destruct();
			m_value144 = 0;
		}
	}
}