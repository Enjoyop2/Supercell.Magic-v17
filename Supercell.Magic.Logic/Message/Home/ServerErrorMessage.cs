using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class ServerErrorMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 22040;

		private string s_errorMessage;

		public ServerErrorMessage() : this(0)
		{
			// ServerErrorMessage.
		}

		public ServerErrorMessage(short messageVersion) : base(messageVersion)
		{
			// ServerErrorMessage.
		}

		public override void Decode()
		{
			base.Decode();
			s_errorMessage = m_stream.ReadString(900000);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteString(s_errorMessage);
		}

		public override short GetMessageType()
		{
			return ServerErrorMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 10;
		}

		public override void Destruct()
		{
			base.Destruct();
			s_errorMessage = null;
		}

		public string GetErrorMessage()
		{
			return s_errorMessage;
		}

		public void SetErrorMessage(string value)
		{
			s_errorMessage = value;
		}
	}
}