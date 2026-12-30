using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class FriendlyChallengeDoneAvatarStreamEntry : AvatarStreamEntry
	{
		private int
			i_majorVersion,
			i_minorVersion,
			i_contentVersion,
			i_replayShardId;

		private string s_battleLogJSON;

		private LogicLong m_value48;
		private LogicLong m_replayId;

		public FriendlyChallengeDoneAvatarStreamEntry()
		{
			i_replayShardId = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_value48 = stream.ReadLong();
			s_battleLogJSON = stream.ReadString(900000);
			i_majorVersion = stream.ReadVInt();
			i_minorVersion = stream.ReadVInt();
			i_contentVersion = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				i_replayShardId = stream.ReadVInt();
				m_replayId = stream.ReadLong();
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteLong(m_value48);
			encoder.WriteString(s_battleLogJSON);
			encoder.WriteVInt(i_majorVersion);
			encoder.WriteVInt(i_minorVersion);
			encoder.WriteVInt(i_contentVersion);

			if (m_replayId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteVInt(i_replayShardId);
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
			s_battleLogJSON = null;
			i_majorVersion = 0;
			i_minorVersion = 0;
			i_contentVersion = 0;
			i_replayShardId = -1;
			m_replayId = null;
		}

		public string GetBattleLogJSON() =>
			s_battleLogJSON;

		public int GetMajorVersion() =>
			i_majorVersion;

		public int GetMinorVersion() =>
			i_minorVersion;

		public int GetContentVersion() =>
			i_contentVersion;

		public int GetReplayShardId() =>
			i_replayShardId;

		public LogicLong GetReplayId() =>
			m_replayId;

		public override AvatarStreamEntryType GetStreamEntryType() =>
			AvatarStreamEntryType.FRIENDLY_CHALLENGE_DONE;

		public override void UpdateStateFrom(AvatarStreamEntry entry)
		{
		}
	}
}