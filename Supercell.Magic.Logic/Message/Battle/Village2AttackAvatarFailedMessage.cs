using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Battle
{
	public sealed class Village2AttackAvatarFailedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 24336;

		private int i_failureCode;

		public override void Decode()
		{
			i_failureCode = m_stream.ReadInt();
		}

		public override void Encode()
		{
			m_stream.WriteInt(i_failureCode);
		}

		public int GetFailureCode() => i_failureCode;

		public void SetFailureCode(int value)
		{
			i_failureCode = value;
		}

		public override void Destruct()
		{
			i_failureCode = 0;
			base.Destruct();
		}

		public Village2AttackAvatarFailedMessage() : base(0)
		{
		}

		public override short GetMessageType() => MESSAGE_TYPE;
		public override int GetServiceNodeType() => 9;
	}
}