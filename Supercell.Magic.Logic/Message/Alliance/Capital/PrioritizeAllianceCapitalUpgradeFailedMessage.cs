using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 PrioritizeAllianceCapitalUpgradeFailedMessage (0x100c5f280 / 0x100c5f2b0).</summary>
	public sealed class PrioritizeAllianceCapitalUpgradeFailedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 29790;

		private int i_value144;

		public PrioritizeAllianceCapitalUpgradeFailedMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public int GetValue144() => i_value144;

		public void SetValue144(int value) => i_value144 = value;

		public override void Decode()
		{
			base.Decode();
			i_value144 = m_stream.ReadVInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(i_value144);
		}
	}
}