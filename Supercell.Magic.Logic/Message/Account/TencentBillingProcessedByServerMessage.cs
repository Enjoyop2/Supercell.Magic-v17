using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public sealed class TencentBillingProcessedByServerMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 21962;

		private string m_value144 = string.Empty;
		private string m_value160 = string.Empty;
		private int m_value176 = -1;

		public TencentBillingProcessedByServerMessage() : base(0) { }

		public override void Decode()
		{
			base.Decode();
			m_value144 = m_stream.ReadStringReference(900000);
			m_value160 = m_stream.ReadStringReference(900000);
			m_value176 = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteStringReference(m_value144);
			m_stream.WriteStringReference(m_value160);
			m_stream.WriteInt(m_value176);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 1;

		public string GetValue144() => m_value144;
		public void SetValue144(string value) => m_value144 = value;
		public string GetValue160() => m_value160;
		public void SetValue160(string value) => m_value160 = value;
		public int GetValue176() => m_value176;
		public void SetValue176(int value) => m_value176 = value;
	}
}