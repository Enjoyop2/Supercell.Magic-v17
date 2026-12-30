using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 AllianceDistrictBattleReplayFailedMessage (0x100c1f6c8 / 0x100c1f6f8).</summary>
	public sealed class AllianceDistrictBattleReplayFailedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 24184;

		private int m_value144;

		public AllianceDistrictBattleReplayFailedMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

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