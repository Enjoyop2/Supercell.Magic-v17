using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidSignupFailedMessage (0x100d3f440 / 0x100d3f470).</summary>
	public sealed class CapitalRaidSignupFailedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 27301;

		private int i_value144;

		public CapitalRaidSignupFailedMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public int GetValue144() => i_value144;

		public void SetValue144(int value) => i_value144 = value;

		public override void Decode()
		{
			base.Decode();
			i_value144 = m_stream.ReadVInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(i_value144);
		}
	}
}