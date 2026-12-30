using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class FriendlyChallengeDoneAvatarStreamEntry : AvatarStreamEntry
	{
		private LogicLong m_value48;
		private string m_battleLogJSON;
		private int m_majorVersion;
		private int m_minorVersion;
		private int m_contentVersion;
		private int m_replayShardId;
		private LogicLong m_replayId;

		public FriendlyChallengeDoneAvatarStreamEntry()
		{
			m_replayShardId = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_value48 = stream.ReadLong();
			m_battleLogJSON = stream.ReadString(900000);
			m_majorVersion = stream.ReadVInt();
			m_minorVersion = stream.ReadVInt();
			m_contentVersion = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_replayShardId = stream.ReadVInt();
				m_replayId = stream.ReadLong();
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteLong(m_value48);
			encoder.WriteString(m_battleLogJSON);
			encoder.WriteVInt(m_majorVersion);
			encoder.WriteVInt(m_minorVersion);
			encoder.WriteVInt(m_contentVersion);

			if (m_replayId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteVInt(m_replayShardId);
				encoder.WriteLong(m_replayId);
			}
			else
			{
				encoder.WriteBoolean(false);
			}
		}

		public override void Destruct()
		{
			base.Destruct();

			m_value48 = null;
			m_battleLogJSON = null;
			m_majorVersion = 0;
			m_minorVersion = 0;
			m_contentVersion = 0;
			m_replayShardId = -1;
			m_replayId = null;
		}

		public string GetBattleLogJSON()
		{
			return m_battleLogJSON;
		}

		public int GetMajorVersion()
		{
			return m_majorVersion;
		}

		public int GetMinorVersion()
		{
			return m_minorVersion;
		}

		public int GetContentVersion()
		{
			return m_contentVersion;
		}

		public int GetReplayShardId()
		{
			return m_replayShardId;
		}

		public LogicLong GetReplayId()
		{
			return m_replayId;
		}

		public override AvatarStreamEntryType GetStreamEntryType()
		{
			return AvatarStreamEntryType.FRIENDLY_CHALLENGE_DONE;
		}

		public override void UpdateStateFrom(AvatarStreamEntry entry)
		{
		}
	}
}