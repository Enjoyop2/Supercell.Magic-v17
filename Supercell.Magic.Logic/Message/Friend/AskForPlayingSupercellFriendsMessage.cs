using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Friend
{
	public sealed class AskForPlayingSupercellFriendsMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 10517;

		private LogicArrayList<string> m_supercellIds;

		public AskForPlayingSupercellFriendsMessage() : base(0) { }

		public override void Decode()
		{
			base.Decode();
			int count = m_stream.ReadInt();
			m_supercellIds = null;
			if (count >= 0 && count <= 10000)
			{
				m_supercellIds = new LogicArrayList<string>(count);
				for (int i = 0; i < count; i++)
					m_supercellIds.Add(m_stream.ReadString(900000));
			}
		}

		public override void Encode()
		{
			base.Encode();
			int count = m_supercellIds?.Size() ?? -1;
			m_stream.WriteInt(count);
			for (int i = 0; i < count; i++)
				m_stream.WriteString(m_supercellIds[i]);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 26;

		public LogicArrayList<string> GetSupercellIds() => m_supercellIds;
		public void SetSupercellIds(LogicArrayList<string> value) => m_supercellIds = value;
	}
}