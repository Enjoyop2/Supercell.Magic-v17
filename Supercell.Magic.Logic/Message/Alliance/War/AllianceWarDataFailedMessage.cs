using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	public class AllianceWarDataFailedMessage : PiranhaMessage
	{
		public const int WAR_DATA_ERROR_INTERNAL = 2;
		public const int WAR_DATA_ERROR_INVALID_WAR = 1;
		public const int WAR_DATA_ERROR_ERROR_NO_LONGER_AVAILABLE = 0;
		public const int MESSAGE_TYPE = 29600;

		private int m_reason;

		public AllianceWarDataFailedMessage() : this(0)
		{
			// AllianceWarDataFailedMessage.
		}

		public AllianceWarDataFailedMessage(short messageVersion) : base(messageVersion)
		{
			// AllianceWarDataFailedMessage.
		}

		public override void Decode()
		{
			base.Decode();
			m_reason = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteInt(m_reason);
		}

		public override short GetMessageType()
		{
			return AllianceWarDataFailedMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_reason = 0;
		}

		public int GetReason()
		{
			return m_reason;
		}

		public void SetReason(int value)
		{
			m_reason = value;
		}
	}
}