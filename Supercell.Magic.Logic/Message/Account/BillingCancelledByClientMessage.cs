using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Account
{
	public sealed class BillingCancelledByClientMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 10570;

		private LogicArrayList<string> m_productNames;

		public BillingCancelledByClientMessage() : base(0) { }

		public override void Decode()
		{
			base.Decode();
			int count = m_stream.ReadInt();
			m_productNames = null;
			if (count >= 0 && count <= 100)
			{
				m_productNames = new LogicArrayList<string>(count);
				for (int i = 0; i < count; i++)
					m_productNames.Add(m_stream.ReadString(900000));
			}
		}

		public override void Encode()
		{
			base.Encode();
			int count = m_productNames?.Size() ?? -1;
			m_stream.WriteInt(count);
			for (int i = 0; i < count; i++)
				m_stream.WriteString(m_productNames[i]);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 9;

		public LogicArrayList<string> GetProductNames() => m_productNames;
		public void SetProductNames(LogicArrayList<string> value) => m_productNames = value;
	}
}