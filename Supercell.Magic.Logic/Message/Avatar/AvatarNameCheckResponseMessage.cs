using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Avatar
{
	public class AvatarNameCheckResponseMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 21156;

		private bool b_invalid;
		private ErrorCode m_errorCode;
		private string s_filteredName;

		public AvatarNameCheckResponseMessage() : this(0)
		{
			// AvatarNameCheckResponseMessage.
		}

		public AvatarNameCheckResponseMessage(short messageVersion) : base(messageVersion)
		{
			// AvatarNameCheckResponseMessage.
		}

		public override void Decode()
		{
			base.Decode();

			b_invalid = m_stream.ReadBoolean();
			m_errorCode = (ErrorCode)m_stream.ReadInt();
			s_filteredName = m_stream.ReadString(900000);
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteBoolean(b_invalid);
			m_stream.WriteInt((int)m_errorCode);
			m_stream.WriteString(s_filteredName);
		}

		public override short GetMessageType()
		{
			return AvatarNameCheckResponseMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();

			b_invalid = false;
			m_errorCode = 0;
			s_filteredName = null;
		}

		public bool IsInvalid()
		{
			return b_invalid;
		}

		public void SetInvalid(bool value)
		{
			b_invalid = value;
		}

		public ErrorCode GetErrorCode()
		{
			return m_errorCode;
		}

		public void SetErrorCode(ErrorCode value)
		{
			m_errorCode = value;
		}

		public string RemoveFilteredName()
		{
			string tmp = s_filteredName;
			s_filteredName = null;
			return tmp;
		}

		public void SetFilteredName(string value)
		{
			s_filteredName = value;
		}

		public enum ErrorCode
		{
			INVALID_NAME = 1,
			NAME_TOO_SHORT = 2,
			NAME_TOO_LONG = 3,
			NAME_ALREADY_CHANGED = 4,
			NAME_TH_LEVEL_TOO_LOW = 5
		}
	}
}