using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	/// <summary>Game.i64 encode at 0x100c2a7a4.</summary>
	public sealed class AllianceGamesTaskRemovedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 21595;

		private int m_taskId = -1;

		public AllianceGamesTaskRemovedMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			m_taskId = m_stream.ReadVInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(m_taskId);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			m_taskId = -1;
			base.Destruct();
		}

		public int GetTaskId() => m_taskId;

		public void SetTaskId(int value) => m_taskId = value;
	}
}