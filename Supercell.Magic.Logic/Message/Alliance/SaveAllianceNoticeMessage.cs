using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	// v17.360.13 0x100CBD604 / 0x100CBD65C
	public sealed class SaveAllianceNoticeMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 15715;

		private bool b_useCustomDescription;

		private int i_background;

		private string s_customDescription;

		public SaveAllianceNoticeMessage() : this(0) { }
		public SaveAllianceNoticeMessage(short messageVersion) : base(messageVersion) { }

		public override void Decode()
		{
			base.Decode();
			b_useCustomDescription = m_stream.ReadBoolean();
			i_background = m_stream.ReadVInt();
			s_customDescription = m_stream.ReadString(1024);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(b_useCustomDescription);
			m_stream.WriteVInt(i_background);
			m_stream.WriteString(s_customDescription);
		}

		public override short GetMessageType() => MESSAGE_TYPE;
		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();
			s_customDescription = null;
			b_useCustomDescription = false;
			i_background = 0;
		}

		public string GetCustomDescription() => s_customDescription;
		public void SetCustomDescription(string value) => s_customDescription = value;

		public bool GetUseCustomDescription() => b_useCustomDescription;
		public void SetUseCustomDescription(bool value) => b_useCustomDescription = value;

		public int GetBackground() => i_background;
		public void SetBackground(int value) => i_background = value;
	}
}