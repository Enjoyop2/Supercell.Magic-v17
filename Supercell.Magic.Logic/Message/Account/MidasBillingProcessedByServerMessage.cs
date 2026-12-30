using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public sealed class MidasBillingProcessedByServerMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 29432;

		private int m_value176 = -1;
		private string m_value144 = string.Empty;
		private string m_value160 = string.Empty;

		public MidasBillingProcessedByServerMessage() : base(0) { }

		public override void Decode()
		{
			base.Decode();
			m_value176 = m_stream.ReadVInt();
			m_value144 = m_stream.ReadStringReference(2048);
			m_value160 = m_stream.ReadStringReference(2048);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(m_value176);
			m_stream.WriteStringReference(m_value144);
			m_stream.WriteStringReference(m_value160);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 1;

		public int GetValue176() => m_value176;
		public void SetValue176(int value) => m_value176 = value;
		public string GetValue144() => m_value144;
		public void SetValue144(string value) => m_value144 = value;
		public string GetValue160() => m_value160;
		public void SetValue160(string value) => m_value160 = value;
	}
}