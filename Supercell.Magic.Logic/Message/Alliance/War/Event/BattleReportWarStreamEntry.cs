using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.War.Event
{
	public class BattleReportWarStreamEntry : WarStreamEntry
	{
		private LogicLong m_attackerAllianceId;
		private LogicLong m_attackerAvatarId;
		private LogicLong m_defenderAllianceId;
		private LogicLong m_defenderAvatarId;
		private string m_value56;
		private string m_defenderName;
		private int m_stars;
		private int m_newStars;
		private int m_destructionPercentage;
		private int m_duration;
		private int m_majorVersion;
		private int m_minorVersion;
		private int m_contentVersion;
		private int m_replayShardId;
		private LogicLong m_replayId;
		private int m_value132;

		public BattleReportWarStreamEntry()
		{
			m_value56 = string.Empty;
			m_defenderName = string.Empty;
			m_replayShardId = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_attackerAllianceId = stream.ReadLong();
			m_attackerAvatarId = stream.ReadLong();
			m_defenderAllianceId = stream.ReadLong();
			m_defenderAvatarId = stream.ReadLong();
			m_value56 = stream.ReadString(900000) ?? string.Empty;
			m_defenderName = stream.ReadString(900000) ?? string.Empty;
			m_stars = stream.ReadInt();
			m_newStars = stream.ReadInt();
			m_destructionPercentage = stream.ReadInt();
			m_duration = stream.ReadInt();
			m_majorVersion = stream.ReadInt();
			m_minorVersion = stream.ReadInt();
			m_contentVersion = stream.ReadInt();

			m_replayId = null;

			if (stream.ReadBoolean())
			{
				m_replayShardId = stream.ReadInt();
				m_replayId = stream.ReadLong();
			}

			m_value132 = stream.ReadInt();
		}

		public override void Encode(ByteStream stream)
		{
			base.Encode(stream);

			stream.WriteLong(m_attackerAllianceId);
			stream.WriteLong(m_attackerAvatarId);
			stream.WriteLong(m_defenderAllianceId);
			stream.WriteLong(m_defenderAvatarId);
			stream.WriteString(m_value56);
			stream.WriteString(m_defenderName);
			stream.WriteInt(m_stars);
			stream.WriteInt(m_newStars);
			stream.WriteInt(m_destructionPercentage);
			stream.WriteInt(m_duration);
			stream.WriteInt(m_majorVersion);
			stream.WriteInt(m_minorVersion);
			stream.WriteInt(m_contentVersion);

			if (m_replayId != null)
			{
				stream.WriteBoolean(true);
				stream.WriteInt(m_replayShardId);
				stream.WriteLong(m_replayId);
			}
			else
			{
				stream.WriteBoolean(false);
			}

			stream.WriteInt(m_value132);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_attackerAllianceId = null;
			m_attackerAvatarId = null;
			m_defenderAllianceId = null;
			m_defenderAvatarId = null;
			m_value56 = string.Empty;
			m_defenderName = string.Empty;
			m_stars = 0;
			m_newStars = 0;
			m_destructionPercentage = 0;
			m_duration = 0;
			m_majorVersion = 0;
			m_minorVersion = 0;
			m_contentVersion = 0;
			m_replayShardId = -1;
			m_replayId = null;
			m_value132 = 0;
		}

		public LogicLong GetAttackerAllianceId()
		{
			return m_attackerAllianceId;
		}

		public void SetAttackerAllianceId(LogicLong value)
		{
			m_attackerAllianceId = value;
		}

		public LogicLong GetAttackerAvatarId()
		{
			return m_attackerAvatarId;
		}

		public void SetAttackerAvatarId(LogicLong value)
		{
			m_attackerAvatarId = value;
		}

		public LogicLong GetDefenderAllianceId()
		{
			return m_defenderAllianceId;
		}

		public void SetDefenderAllianceId(LogicLong value)
		{
			m_defenderAllianceId = value;
		}

		public LogicLong GetDefenderAvatarId()
		{
			return m_defenderAvatarId;
		}

		public void SetDefenderAvatarId(LogicLong value)
		{
			m_defenderAvatarId = value;
		}

		public void SetValue56(string value) => m_value56 = value;

		public string GetDefenderName()
		{
			return m_defenderName;
		}

		public void SetDefenderName(string value)
		{
			m_defenderName = value;
		}

		public int GetStars()
		{
			return m_stars;
		}

		public void SetStars(int value)
		{
			m_stars = value;
		}

		public int GetNewStars()
		{
			return m_newStars;
		}

		public void SetNewStars(int value)
		{
			m_newStars = value;
		}

		public int GetDestructionPercentage()
		{
			return m_destructionPercentage;
		}

		public void SetDestructionPercentage(int value)
		{
			m_destructionPercentage = value;
		}

		public int GetDuration()
		{
			return m_duration;
		}

		public void SetDuration(int value)
		{
			m_duration = value;
		}

		public int GetMajorVersion()
		{
			return m_majorVersion;
		}

		public void SetMajorVersion(int value)
		{
			m_majorVersion = value;
		}

		public int GetMinorVersion()
		{
			return m_minorVersion;
		}

		public void SetMinorVersion(int value)
		{
			m_minorVersion = value;
		}

		public int GetContentVersion()
		{
			return m_contentVersion;
		}

		public void SetContentVersion(int value)
		{
			m_contentVersion = value;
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

		public void SetValue132(int value) => m_value132 = value;

		public override int GetWarStreamEntryType()
		{
			return WarStreamEntry.WAR_STREAM_ENTRY_TYPE_BATTLE_REPORT;
		}
	}
}