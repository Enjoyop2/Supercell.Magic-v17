using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	// Game.i64 v17.360.13 encode at 0x100cf800c.
	public sealed class RespondToChallengeErrorMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23069;

		private int m_value144;

		public RespondToChallengeErrorMessage() : base(0)
		{
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Decode()
		{
			base.Decode();
			m_value144 = m_stream.ReadVInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(m_value144);
		}

		public override void Destruct()
		{
			base.Destruct();
			m_value144 = 0;
		}
	}
}