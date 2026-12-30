using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class HomeBattleReplayMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 13677;

		private int i_replayShardId;
		private LogicLong m_replayId;

		public HomeBattleReplayMessage() : this(0)
		{
			// HomeBattleReplayMessage.
		}

		public HomeBattleReplayMessage(short messageVersion) : base(messageVersion)
		{
			i_replayShardId = -1;
		}

		public override void Decode()
		{
			base.Decode();

			i_replayShardId = m_stream.ReadInt();
			m_replayId = m_stream.ReadLong();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(i_replayShardId);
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

			i_replayShardId = -1;
			m_replayId = null;
		}

		public int GetReplayShardId()
		{
			return i_replayShardId;
		}

		public void SetReplayShardId(int value)
		{
			i_replayShardId = value;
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