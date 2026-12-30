using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 ChangeAllianceCapitalScoreDebugMessage (0x100c4f71c / 0x100c4f760).</summary>
	public sealed class ChangeAllianceCapitalScoreDebugMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 15520;

		private int m_value148;
		private int m_value144;

		public ChangeAllianceCapitalScoreDebugMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public int GetValue148() => m_value148;

		public void SetValue148(int value) => m_value148 = value;

		public int GetValue144() => m_value144;

		public void SetValue144(int value) => m_value144 = value;

		public override void Decode()
		{
			base.Decode();
			m_value148 = m_stream.ReadVInt();
			m_value144 = m_stream.ReadVInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(m_value148);
			m_stream.WriteVInt(m_value144);
		}
	}
}