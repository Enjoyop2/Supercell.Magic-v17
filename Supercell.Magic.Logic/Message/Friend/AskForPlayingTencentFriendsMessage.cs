using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Friend
{
	public sealed class AskForPlayingTencentFriendsMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 10366;

		private LogicArrayList<string> m_value144;

		public AskForPlayingTencentFriendsMessage() : base(0) { }

		public override void Decode()
		{
			base.Decode();
			int count = m_stream.ReadVInt();
			m_value144 = null;
			if (count >= 0 && count <= 10000)
			{
				m_value144 = new LogicArrayList<string>(count);
				for (int i = 0; i < count; i++)
					m_value144.Add(m_stream.ReadStringReference(900000));
			}
		}

		public override void Encode()
		{
			base.Encode();
			int count = m_value144?.Size() ?? -1;
			m_stream.WriteVInt(count);
			for (int i = 0; i < count; i++)
				m_stream.WriteStringReference(m_value144[i]);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 26;

		public LogicArrayList<string> GetValue144() => m_value144;
		public void SetValue144(LogicArrayList<string> value) => m_value144 = value;
	}
}