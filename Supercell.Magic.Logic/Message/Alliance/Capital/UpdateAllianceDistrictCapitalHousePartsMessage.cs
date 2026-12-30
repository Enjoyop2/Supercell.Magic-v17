using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 UpdateAllianceDistrictCapitalHousePartsMessage (0x100d5c4bc / 0x100d5c4f8).</summary>
	public sealed class UpdateAllianceDistrictCapitalHousePartsMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 20389;

		private int i_value152;

		private AllianceDistrictCapitalHouseData m_value144;

		public UpdateAllianceDistrictCapitalHousePartsMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 55;

		public AllianceDistrictCapitalHouseData GetValue144() => m_value144;

		public void SetValue144(AllianceDistrictCapitalHouseData value) => m_value144 = value;

		public int GetValue152() => i_value152;

		public void SetValue152(int value) => i_value152 = value;

		public override void Decode()
		{
			base.Decode();
			m_value144 = new AllianceDistrictCapitalHouseData();
			m_value144.Decode(m_stream);
			i_value152 = m_stream.ReadVInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_value144.Encode(m_stream);
			m_stream.WriteVInt(i_value152);
		}
	}
}