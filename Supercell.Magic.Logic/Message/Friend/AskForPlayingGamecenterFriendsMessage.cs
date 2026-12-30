using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Friend
{
	public sealed class AskForPlayingGamecenterFriendsMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 11371;

		private LogicArrayList<string> m_gamecenterIds;

		public AskForPlayingGamecenterFriendsMessage() : base(0) { }

		public override void Decode()
		{
			base.Decode();
			int count = m_stream.ReadInt();
			m_gamecenterIds = null;
			if (count >= 0 && count <= 10000)
			{
				m_gamecenterIds = new LogicArrayList<string>(count);
				for (int i = 0; i < count; i++)
					m_gamecenterIds.Add(m_stream.ReadString(900000));
			}
		}

		public override void Encode()
		{
			base.Encode();
			int count = m_gamecenterIds?.Size() ?? -1;
			m_stream.WriteInt(count);
			for (int i = 0; i < count; i++)
				m_stream.WriteString(m_gamecenterIds[i]);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 26;

		public LogicArrayList<string> GetGamecenterIds() => m_gamecenterIds;
		public void SetGamecenterIds(LogicArrayList<string> value) => m_gamecenterIds = value;
	}
}