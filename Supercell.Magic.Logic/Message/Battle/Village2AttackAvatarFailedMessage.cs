using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Battle
{
	public sealed class Village2AttackAvatarFailedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 24336;

		private int m_failureCode;

		public override void Decode()
		{
			m_failureCode = m_stream.ReadInt();
		}

		public override void Encode()
		{
			m_stream.WriteInt(m_failureCode);
		}

		public int GetFailureCode() => m_failureCode;

		public void SetFailureCode(int value)
		{
			m_failureCode = value;
		}

		public override void Destruct()
		{
			m_failureCode = 0;
			base.Destruct();
		}

		public Village2AttackAvatarFailedMessage() : base(0)
		{
		}

		public override short GetMessageType() => MESSAGE_TYPE;
		public override int GetServiceNodeType() => 9;
	}
}