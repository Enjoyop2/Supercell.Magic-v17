using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class LegendBattleStreamEntry : AvatarStreamEntry
	{
		private int m_state;
		private int m_tournamentId;
		private int m_dayNumber;
		private string m_battleLogJSON;
		private string m_replayJSON;
		private int m_majorVersion;
		private int m_minorVersion;
		private int m_contentVersion;
		private string m_allianceName;
		private int m_replayShardId;
		private LogicLong m_replayId;
		private readonly AvatarStreamEntryType m_streamEntryType;

		public LegendBattleStreamEntry(AvatarStreamEntryType streamEntryType)
		{
			m_streamEntryType = streamEntryType;
			m_tournamentId = -1;
			m_dayNumber = -1;
			m_allianceName = string.Empty;
			m_replayShardId = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_state = stream.ReadInt();
			m_tournamentId = stream.ReadInt();
			m_dayNumber = stream.ReadInt();
			m_battleLogJSON = stream.ReadString(900000);
			m_majorVersion = stream.ReadInt();
			m_minorVersion = stream.ReadInt();
			m_contentVersion = stream.ReadInt();
			m_allianceName = stream.ReadStringReference(900000);

			if (stream.ReadBoolean())
			{
				m_replayShardId = stream.ReadInt();
				m_replayId = stream.ReadLong();
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(m_state);
			encoder.WriteInt(m_tournamentId);
			encoder.WriteInt(m_dayNumber);
			encoder.WriteString(m_battleLogJSON);
			encoder.WriteInt(m_majorVersion);
			encoder.WriteInt(m_minorVersion);
			encoder.WriteInt(m_contentVersion);
			encoder.WriteStringReference(m_allianceName);

			if (m_replayId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteInt(m_replayShardId);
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

			m_state = 0;
			m_tournamentId = -1;
			m_dayNumber = -1;
			m_battleLogJSON = null;
			m_replayJSON = null;
			m_majorVersion = 0;
			m_minorVersion = 0;
			m_contentVersion = 0;
			m_allianceName = string.Empty;
			m_replayShardId = -1;
			m_replayId = null;
		}

		public int GetState()
		{
			return m_state;
		}

		public int GetTournamentId()
		{
			return m_tournamentId;
		}

		public int GetDayNumber()
		{
			return m_dayNumber;
		}

		public string GetBattleLogJSON()
		{
			return m_battleLogJSON;
		}

		public string GetReplayJSON()
		{
			return m_replayJSON;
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

		public string GetAllianceName()
		{
			return m_allianceName;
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
			return m_streamEntryType;
		}

		public override void UpdateStateFrom(AvatarStreamEntry entry)
		{
			if (entry.GetStreamEntryType() == AvatarStreamEntryType.LEGEND_DEFENDER_BATTLE || entry.GetStreamEntryType() == AvatarStreamEntryType.LEGEND_ATTACKER_BATTLE)
			{
				LegendBattleStreamEntry legendBattleEntry = (LegendBattleStreamEntry)entry;

				m_state = legendBattleEntry.m_state;
				m_replayShardId = legendBattleEntry.m_replayId != null ? legendBattleEntry.m_replayShardId : -1;
				m_replayId = legendBattleEntry.m_replayId?.Clone();
				m_battleLogJSON = legendBattleEntry.m_battleLogJSON;
				m_majorVersion = legendBattleEntry.m_majorVersion;
				m_minorVersion = legendBattleEntry.m_minorVersion;
				m_contentVersion = legendBattleEntry.m_contentVersion;
			}
		}
	}
}