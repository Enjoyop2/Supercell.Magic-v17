using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 UpdateAllianceCapitalUpgradeMessage (0x100c6da94 / 0x100c6db28).</summary>
	public sealed class UpdateAllianceCapitalUpgradeMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23215;

		private string m_value152 = string.Empty;
		private int i_value168;
		private int i_value172;
		private AllianceCapitalUpgradeEntry m_value144;

		public UpdateAllianceCapitalUpgradeMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public string GetValue152() => m_value152;

		public void SetValue152(string value) => m_value152 = value;

		public int GetValue168() => i_value168;

		public void SetValue168(int value) => i_value168 = value;

		public int GetValue172() => i_value172;

		public void SetValue172(int value) => i_value172 = value;

		public AllianceCapitalUpgradeEntry GetValue144() => m_value144;

		public void SetValue144(AllianceCapitalUpgradeEntry value) => m_value144 = value;

		public override void Decode()
		{
			base.Decode();
			m_value152 = m_stream.ReadStringReference(900000);
			i_value168 = m_stream.ReadVInt();
			i_value172 = m_stream.ReadVInt();
			m_value144 = m_stream.ReadBoolean() ? new AllianceCapitalUpgradeEntry() : null;
			m_value144?.Decode(m_stream);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteStringReference(m_value152);
			m_stream.WriteVInt(i_value168);
			m_stream.WriteVInt(i_value172);
			m_stream.WriteBoolean(m_value144 != null);
			m_value144?.Encode(m_stream);
		}
	}
}