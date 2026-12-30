using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	/// <summary>Game.i64 encode at 0x100c486e4.</summary>
	public sealed class AskForAllianceGamesResultsMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 17580;

		private int m_data;

		public AskForAllianceGamesResultsMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			m_data = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteInt(m_data);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();
			m_data = 0;
		}

		public int GetData() => m_data;

		public void SetData(int value) => m_data = value;
	}
}