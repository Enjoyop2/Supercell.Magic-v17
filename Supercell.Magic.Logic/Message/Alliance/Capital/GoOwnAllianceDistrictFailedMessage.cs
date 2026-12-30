using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 GoOwnAllianceDistrictFailedMessage (0x100d5829c / 0x100d582cc).</summary>
	public sealed class GoOwnAllianceDistrictFailedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 28817;

		private int m_value144;

		public GoOwnAllianceDistrictFailedMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 55;

		public int GetValue144() => m_value144;

		public void SetValue144(int value) => m_value144 = value;

		public override void Decode()
		{
			base.Decode();
			m_value144 = m_stream.ReadVInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(m_value144);
		}
	}
}