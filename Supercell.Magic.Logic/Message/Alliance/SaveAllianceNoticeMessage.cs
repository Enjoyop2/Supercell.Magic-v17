using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	// v17.360.13 0x100CBD604 / 0x100CBD65C
	public sealed class SaveAllianceNoticeMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 15715;
		private string m_customDescription;
		private bool m_useCustomDescription;
		private int m_background;

		public SaveAllianceNoticeMessage() : this(0) { }
		public SaveAllianceNoticeMessage(short messageVersion) : base(messageVersion) { }

		public override void Decode()
		{
			base.Decode();
			m_useCustomDescription = m_stream.ReadBoolean();
			m_background = m_stream.ReadVInt();
			m_customDescription = m_stream.ReadString(1024);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_useCustomDescription);
			m_stream.WriteVInt(m_background);
			m_stream.WriteString(m_customDescription);
		}

		public override short GetMessageType() => MESSAGE_TYPE;
		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();
			m_customDescription = null;
			m_useCustomDescription = false;
			m_background = 0;
		}

		public string GetCustomDescription() => m_customDescription;
		public void SetCustomDescription(string value) => m_customDescription = value;

		public bool GetUseCustomDescription() => m_useCustomDescription;
		public void SetUseCustomDescription(bool value) => m_useCustomDescription = value;

		public int GetBackground() => m_background;
		public void SetBackground(int value) => m_background = value;
	}
}