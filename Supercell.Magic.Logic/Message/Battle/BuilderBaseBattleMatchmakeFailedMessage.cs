using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Battle
{
	public sealed class BuilderBaseBattleMatchmakeFailedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 28342;

		private int m_value144;

		public override void Decode()
		{
			m_value144 = m_stream.ReadVInt();
		}

		public override void Encode()
		{
			m_stream.WriteVInt(m_value144);
		}

		public BuilderBaseBattleMatchmakeFailedMessage() : base(0)
		{
		}

		public override short GetMessageType() => MESSAGE_TYPE;
		public override int GetServiceNodeType() => 9;
	}
}