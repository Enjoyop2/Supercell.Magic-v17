using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class AllianceOnlineStatusUpdatedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 27349;

		private int i_memberCount;
		private int i_onlineMemberCount;

		public AllianceOnlineStatusUpdatedMessage() : this(0)
		{
			// AllianceOnlineStatusUpdatedMessage.
		}

		public AllianceOnlineStatusUpdatedMessage(short messageVersion) : base(messageVersion)
		{
			// AllianceOnlineStatusUpdatedMessage.
		}

		public override void Decode()
		{
			base.Decode();

			i_onlineMemberCount = m_stream.ReadVInt();
			i_memberCount = m_stream.ReadVInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteVInt(i_onlineMemberCount);
			m_stream.WriteVInt(i_memberCount);
		}

		public override short GetMessageType()
		{
			return AllianceOnlineStatusUpdatedMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public int GetMembersOnline()
		{
			return i_onlineMemberCount;
		}

		public void SetMembersOnline(int value)
		{
			i_onlineMemberCount = value;
		}

		public int GetMembersCount()
		{
			return i_memberCount;
		}

		public void SetMembersCount(int value)
		{
			i_memberCount = value;
		}
	}
}