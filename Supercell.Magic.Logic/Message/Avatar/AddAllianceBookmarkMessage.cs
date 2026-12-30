using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Avatar
{
	public class AddAllianceBookmarkMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 19780;

		private LogicLong m_allianceId;

		public AddAllianceBookmarkMessage() : this(0)
		{
			// AddAllianceBookmarkMessage.
		}

		public AddAllianceBookmarkMessage(short messageVersion) : base(messageVersion)
		{
			// AddAllianceBookmarkMessage.
		}

		public override void Decode()
		{
			base.Decode();
			m_allianceId = m_stream.ReadLong();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteLong(m_allianceId);
		}

		public override short GetMessageType()
		{
			return AddAllianceBookmarkMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_allianceId = null;
		}

		public LogicLong GetAllianceId()
		{
			return m_allianceId;
		}

		public void SetAllianceId(LogicLong value)
		{
			m_allianceId = value;
		}
	}
}