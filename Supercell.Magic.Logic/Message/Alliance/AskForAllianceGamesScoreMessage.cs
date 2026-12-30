using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	/// <summary>Game.i64 encode at 0x100c4962c.</summary>
	public sealed class AskForAllianceGamesScoreMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 17579;

		private int i_data;

		public AskForAllianceGamesScoreMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			i_data = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteInt(i_data);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();
			i_data = 0;
		}

		public int GetData() => i_data;

		public void SetData(int value) => i_data = value;
	}
}