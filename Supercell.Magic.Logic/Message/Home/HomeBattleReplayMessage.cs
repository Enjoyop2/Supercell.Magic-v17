using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class HomeBattleReplayMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 13677;

		private int m_replayShardId;
		private LogicLong m_replayId;

		public HomeBattleReplayMessage() : this(0)
		{
			// HomeBattleReplayMessage.
		}

		public HomeBattleReplayMessage(short messageVersion) : base(messageVersion)
		{
			m_replayShardId = -1;
		}

		public override void Decode()
		{
			base.Decode();

			m_replayShardId = m_stream.ReadInt();
			m_replayId = m_stream.ReadLong();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(m_replayShardId);
			m_stream.WriteLong(m_replayId);
		}

		public override short GetMessageType()
		{
			return HomeBattleReplayMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_replayShardId = -1;
			m_replayId = null;
		}

		public int GetReplayShardId()
		{
			return m_replayShardId;
		}

		public void SetReplayShardId(int value)
		{
			m_replayShardId = value;
		}

		public LogicLong GetReplayId()
		{
			return m_replayId;
		}

		public void SetReplayId(LogicLong value)
		{
			m_replayId = value;
		}
	}
}