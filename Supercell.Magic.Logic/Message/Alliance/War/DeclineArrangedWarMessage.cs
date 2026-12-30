using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100c8b764 / 0x100c8b78c.</summary>
	public sealed class DeclineArrangedWarMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 12673;

		private LogicLong m_streamId;

		public DeclineArrangedWarMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_streamId = m_stream.ReadLong();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_streamId);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();

			m_streamId = null;
		}

		public LogicLong GetStreamId() => m_streamId;

		public void SetStreamId(LogicLong value) => m_streamId = value;
	}
}