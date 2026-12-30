using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidAttackDistrictFailedMessage (0x100d25bb8 / 0x100d25be8).</summary>
	public sealed class CapitalRaidAttackDistrictFailedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 25349;

		private int m_value144;

		public CapitalRaidAttackDistrictFailedMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 63;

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