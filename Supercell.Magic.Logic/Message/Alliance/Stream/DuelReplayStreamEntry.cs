using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class DuelReplayStreamEntry : StreamEntry
	{
		private int m_stars;
		private int m_destructionPercentage;
		private int m_starsEnemy;
		private int m_destructionPercentageEnemy;
		private int m_timeLeftSecs;
		private int m_timeLeftSecsEnemy;
		private int m_value136;
		private string m_enemyName;
		private string m_playerAllianceName;
		private int m_playerAllianceBadge;
		private int m_playerAllianceExpLevel;
		private string m_enemyAllianceName;
		private int m_enemyAllianceBadge;
		private int m_value280;
		private LogicLong m_value284;
		private LogicLong m_replayId;
		private int m_replayShardId;
		private int m_majorVersion;
		private int m_minorVersion;
		private int m_contentVersion;
		private LogicLong m_replayIdEnemy;
		private int m_replayShardIdEnemy;
		private int m_majorVersionEnemy;
		private int m_minorVersionEnemy;
		private int m_contentVersionEnemy;
		private LogicLong m_homeIdEnemy;
		private LogicLong m_avatarIdEnemy;

		public DuelReplayStreamEntry()
		{
			m_value136 = -1;
			m_enemyName = string.Empty;
			m_playerAllianceName = string.Empty;
			m_playerAllianceExpLevel = -1;
			m_enemyAllianceName = string.Empty;
			m_value280 = -1;
			m_value284 = new LogicLong();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_stars = stream.ReadInt();
			m_destructionPercentage = stream.ReadInt();
			m_starsEnemy = stream.ReadInt();
			m_destructionPercentageEnemy = stream.ReadInt();
			m_timeLeftSecs = stream.ReadInt();
			m_timeLeftSecsEnemy = stream.ReadInt();
			m_value136 = stream.ReadInt();
			m_enemyName = stream.ReadStringReference(900000);

			if (stream.ReadBoolean())
			{
				m_playerAllianceName = stream.ReadStringReference(900000);
				m_playerAllianceBadge = stream.ReadInt();
				m_playerAllianceExpLevel = stream.ReadInt();
			}

			if (stream.ReadBoolean())
			{
				m_enemyAllianceName = stream.ReadStringReference(900000);
				m_enemyAllianceBadge = stream.ReadInt();
				m_value280 = stream.ReadInt();
				m_value284 = stream.ReadLong();
			}

			if (stream.ReadBoolean())
			{
				m_replayId = stream.ReadLong();
				m_replayShardId = stream.ReadInt();
				m_majorVersion = stream.ReadInt();
				m_minorVersion = stream.ReadInt();
				m_contentVersion = stream.ReadInt();
			}

			if (stream.ReadBoolean())
			{
				m_replayIdEnemy = stream.ReadLong();
				m_replayShardIdEnemy = stream.ReadInt();
				m_majorVersionEnemy = stream.ReadInt();
				m_minorVersionEnemy = stream.ReadInt();
				m_contentVersionEnemy = stream.ReadInt();

				if (stream.ReadBoolean())
				{
					m_homeIdEnemy = stream.ReadLong();
				}

				if (stream.ReadBoolean())
				{
					m_avatarIdEnemy = stream.ReadLong();
				}
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(m_stars);
			encoder.WriteInt(m_destructionPercentage);
			encoder.WriteInt(m_starsEnemy);
			encoder.WriteInt(m_destructionPercentageEnemy);
			encoder.WriteInt(m_timeLeftSecs);
			encoder.WriteInt(m_timeLeftSecsEnemy);
			encoder.WriteInt(m_value136);
			encoder.WriteStringReference(m_enemyName);

			if (m_playerAllianceName.Length != 0)
			{
				encoder.WriteBoolean(true);
				encoder.WriteStringReference(m_playerAllianceName);
				encoder.WriteInt(m_playerAllianceBadge);
				encoder.WriteInt(m_playerAllianceExpLevel);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			if (m_enemyAllianceName.Length != 0)
			{
				encoder.WriteBoolean(true);
				encoder.WriteStringReference(m_enemyAllianceName);
				encoder.WriteInt(m_enemyAllianceBadge);
				encoder.WriteInt(m_value280);
				encoder.WriteLong(m_value284);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			if (m_replayId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_replayId);
				encoder.WriteInt(m_replayShardId);
				encoder.WriteInt(m_majorVersion);
				encoder.WriteInt(m_minorVersion);
				encoder.WriteInt(m_contentVersion);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			if (m_replayIdEnemy != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_replayIdEnemy);
				encoder.WriteInt(m_replayShardIdEnemy);
				encoder.WriteInt(m_majorVersionEnemy);
				encoder.WriteInt(m_minorVersionEnemy);
				encoder.WriteInt(m_contentVersionEnemy);

				if (m_homeIdEnemy != null)
				{
					encoder.WriteBoolean(true);
					encoder.WriteLong(m_homeIdEnemy);
				}
				else
				{
					encoder.WriteBoolean(false);
				}

				if (m_avatarIdEnemy != null)
				{
					encoder.WriteBoolean(true);
					encoder.WriteLong(m_avatarIdEnemy);
				}
				else
				{
					encoder.WriteBoolean(false);
				}
			}
			else
			{
				encoder.WriteBoolean(false);
			}
		}

		public override void Destruct()
		{
			base.Destruct();

			m_stars = 0;
			m_destructionPercentage = 0;
			m_starsEnemy = 0;
			m_destructionPercentageEnemy = 0;
			m_timeLeftSecs = 0;
			m_timeLeftSecsEnemy = 0;
			m_value136 = -1;
			m_enemyName = string.Empty;
			m_playerAllianceName = string.Empty;
			m_playerAllianceBadge = 0;
			m_playerAllianceExpLevel = -1;
			m_enemyAllianceName = string.Empty;
			m_enemyAllianceBadge = 0;
			m_value280 = -1;
			m_value284 = new LogicLong();
			m_replayId = null;
			m_replayShardId = 0;
			m_majorVersion = 0;
			m_minorVersion = 0;
			m_contentVersion = 0;
			m_replayIdEnemy = null;
			m_replayShardIdEnemy = 0;
			m_majorVersionEnemy = 0;
			m_minorVersionEnemy = 0;
			m_contentVersionEnemy = 0;
			m_homeIdEnemy = null;
			m_avatarIdEnemy = null;
		}

		public int GetStars()
		{
			return m_stars;
		}

		public void SetStars(int value)
		{
			m_stars = value;
		}

		public int GetDestructionPercentage()
		{
			return m_destructionPercentage;
		}

		public void SetDestructionPercentage(int value)
		{
			m_destructionPercentage = value;
		}

		public int GetStarsEnemy()
		{
			return m_starsEnemy;
		}

		public void SetStarsEnemy(int value)
		{
			m_starsEnemy = value;
		}

		public int GetDestructionPercentageEnemy()
		{
			return m_destructionPercentageEnemy;
		}

		public void SetDestructionPercentageEnemy(int value)
		{
			m_destructionPercentageEnemy = value;
		}

		public int GetTimeLeftSecs()
		{
			return m_timeLeftSecs;
		}

		public void SetTimeLeftSecs(int value)
		{
			m_timeLeftSecs = value;
		}

		public int GetTimeLeftSecsEnemy()
		{
			return m_timeLeftSecsEnemy;
		}

		public void SetTimeLeftSecsEnemy(int value)
		{
			m_timeLeftSecsEnemy = value;
		}

		public int GetValue136()
		{
			return m_value136;
		}

		public void SetValue136(int value)
		{
			m_value136 = value;
		}

		public string GetEnemyName()
		{
			return m_enemyName;
		}

		public void SetEnemyName(string value)
		{
			m_enemyName = value;
		}

		public string GetPlayerAllianceName()
		{
			return m_playerAllianceName;
		}

		public void SetPlayerAllianceName(string value)
		{
			m_playerAllianceName = value;
		}

		public int GetPlayerAllianceBadge()
		{
			return m_playerAllianceBadge;
		}

		public void SetPlayerAllianceBadge(int value)
		{
			m_playerAllianceBadge = value;
		}

		public int GetPlayerAllianceExpLevel()
		{
			return m_playerAllianceExpLevel;
		}

		public void SetPlayerAllianceExpLevel(int value)
		{
			m_playerAllianceExpLevel = value;
		}

		public string GetEnemyAllianceName()
		{
			return m_enemyAllianceName;
		}

		public void SetEnemyAllianceName(string value)
		{
			m_enemyAllianceName = value;
		}

		public int GetEnemyAllianceBadge()
		{
			return m_enemyAllianceBadge;
		}

		public void SetEnemyAllianceBadge(int value)
		{
			m_enemyAllianceBadge = value;
		}

		public int GetValue280()
		{
			return m_value280;
		}

		public void SetValue280(int value)
		{
			m_value280 = value;
		}

		public LogicLong GetValue284()
		{
			return m_value284;
		}

		public void SetValue284(LogicLong value)
		{
			m_value284 = value;
		}

		public LogicLong GetReplayId()
		{
			return m_replayId;
		}

		public void SetReplayId(LogicLong value)
		{
			m_replayId = value;
		}

		public int GetReplayShardId()
		{
			return m_replayShardId;
		}

		public void SetReplayShardId(int value)
		{
			m_replayShardId = value;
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

		public LogicLong GetReplayIdEnemy()
		{
			return m_replayIdEnemy;
		}

		public void SetReplayIdEnemy(LogicLong value)
		{
			m_replayIdEnemy = value;
		}

		public int GetReplayShardIdEnemy()
		{
			return m_replayShardIdEnemy;
		}

		public void SetReplayShardIdEnemy(int value)
		{
			m_replayShardIdEnemy = value;
		}

		public int GetMajorVersionEnemy()
		{
			return m_majorVersionEnemy;
		}

		public void SetMajorVersionEnemy(int value)
		{
			m_majorVersionEnemy = value;
		}

		public int GetMinorVersionEnemy()
		{
			return m_minorVersionEnemy;
		}

		public void SetMinorVersionEnemy(int value)
		{
			m_minorVersionEnemy = value;
		}

		public int GetContentVersionEnemy()
		{
			return m_contentVersionEnemy;
		}

		public void SetContentVersionEnemy(int value)
		{
			m_contentVersionEnemy = value;
		}

		public LogicLong GetHomeIdEnemy()
		{
			return m_homeIdEnemy;
		}

		public void SetHomeIdEnemy(LogicLong value)
		{
			m_homeIdEnemy = value;
		}

		public LogicLong GetAvatarIdEnemy()
		{
			return m_avatarIdEnemy;
		}

		public void SetAvatarIdEnemy(LogicLong value)
		{
			m_avatarIdEnemy = value;
		}

		public override bool IsReactable()
		{
			return true;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.DUEL_REPLAY;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

			if (baseObject == null)
			{
				Debugger.Error("DuelReplayStreamEntry::load base is NULL");
			}

			base.Load(baseObject);

			m_stars = jsonObject.GetJSONNumber("attacker_stars").GetIntValue();
			m_destructionPercentage = jsonObject.GetJSONNumber("attacker_destruction_percentage").GetIntValue();
			m_starsEnemy = jsonObject.GetJSONNumber("opponent_stars").GetIntValue();
			m_destructionPercentageEnemy = jsonObject.GetJSONNumber("opponent_destruction_percentage").GetIntValue();
			m_enemyName = jsonObject.GetJSONString("opponent_name").GetStringValue();
			m_timeLeftSecs = LogicJSONHelper.GetInt(jsonObject, "attacker_time_left_secs", 0, false);
			m_timeLeftSecsEnemy = LogicJSONHelper.GetInt(jsonObject, "opponent_time_left_secs", 0, false);
			m_value136 = LogicJSONHelper.GetInt(jsonObject, "value136", -1, false);

			LogicJSONObject attackerAllianceObject = jsonObject.GetJSONObject("attacker_alliance");

			if (attackerAllianceObject != null)
			{
				m_playerAllianceName = attackerAllianceObject.GetJSONString("name").GetStringValue();
				m_playerAllianceExpLevel = attackerAllianceObject.GetJSONNumber("level").GetIntValue();
				m_playerAllianceBadge = attackerAllianceObject.GetJSONNumber("badge_id").GetIntValue();
			}

			LogicJSONObject opponentAllianceObject = jsonObject.GetJSONObject("opponent_alliance");

			if (opponentAllianceObject != null)
			{
				m_value284 = new LogicLong(opponentAllianceObject.GetJSONNumber("id_hi").GetIntValue(), opponentAllianceObject.GetJSONNumber("id_lo").GetIntValue());
				m_enemyAllianceName = opponentAllianceObject.GetJSONString("name").GetStringValue();
				m_value280 = opponentAllianceObject.GetJSONNumber("level").GetIntValue();
				m_enemyAllianceBadge = opponentAllianceObject.GetJSONNumber("badge_id").GetIntValue();
			}

			LogicJSONNumber attackerReplayIdHighNumber = jsonObject.GetJSONNumber("attacker_replay_id_hi");

			if (attackerReplayIdHighNumber != null)
			{
				m_replayId = new LogicLong(attackerReplayIdHighNumber.GetIntValue(), jsonObject.GetJSONNumber("attacker_replay_id_lo").GetIntValue());
				m_replayShardId = jsonObject.GetJSONNumber("attacker_replay_shard_id").GetIntValue();
				m_majorVersion = jsonObject.GetJSONNumber("attacker_replay_major_v").GetIntValue();
				m_minorVersion = jsonObject.GetJSONNumber("attacker_replay_build_v").GetIntValue();
				m_contentVersion = jsonObject.GetJSONNumber("attacker_replay_content_v").GetIntValue();
			}

			LogicJSONNumber opponentReplayIdHighNumber = jsonObject.GetJSONNumber("opponent_replay_id_hi");

			if (opponentReplayIdHighNumber != null)
			{
				m_replayIdEnemy = new LogicLong(opponentReplayIdHighNumber.GetIntValue(), jsonObject.GetJSONNumber("opponent_replay_id_lo").GetIntValue());
				m_replayShardIdEnemy = jsonObject.GetJSONNumber("opponent_replay_shard_id").GetIntValue();
				m_majorVersionEnemy = jsonObject.GetJSONNumber("opponent_replay_major_v").GetIntValue();
				m_minorVersionEnemy = jsonObject.GetJSONNumber("opponent_replay_build_v").GetIntValue();
				m_contentVersionEnemy = jsonObject.GetJSONNumber("opponent_replay_content_v").GetIntValue();

				LogicJSONNumber opponentHomeIdHighNumber = jsonObject.GetJSONNumber("opponent_home_id_high");

				if (opponentHomeIdHighNumber != null)
				{
					m_homeIdEnemy = new LogicLong(opponentHomeIdHighNumber.GetIntValue(), jsonObject.GetJSONNumber("opponent_home_id_low").GetIntValue());
				}

				LogicJSONNumber opponentAvatarIdHighNumber = jsonObject.GetJSONNumber("opponent_avatar_id_high");

				if (opponentAvatarIdHighNumber != null)
				{
					m_avatarIdEnemy = new LogicLong(opponentAvatarIdHighNumber.GetIntValue(), jsonObject.GetJSONNumber("opponent_avatar_id_low").GetIntValue());
				}
			}
		}

		public override void Save(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = new LogicJSONObject();

			base.Save(baseObject);

			jsonObject.Put("base", baseObject);
			jsonObject.Put("attacker_stars", new LogicJSONNumber(m_stars));
			jsonObject.Put("attacker_destruction_percentage", new LogicJSONNumber(m_destructionPercentage));
			jsonObject.Put("opponent_stars", new LogicJSONNumber(m_starsEnemy));
			jsonObject.Put("opponent_destruction_percentage", new LogicJSONNumber(m_destructionPercentageEnemy));
			jsonObject.Put("opponent_name", new LogicJSONString(m_enemyName));
			jsonObject.Put("attacker_time_left_secs", new LogicJSONNumber(m_timeLeftSecs));
			jsonObject.Put("opponent_time_left_secs", new LogicJSONNumber(m_timeLeftSecsEnemy));
			jsonObject.Put("value136", new LogicJSONNumber(m_value136));

			if (m_playerAllianceName != null)
			{
				LogicJSONObject obj = new LogicJSONObject(3);

				obj.Put("name", new LogicJSONString(m_playerAllianceName));
				obj.Put("level", new LogicJSONNumber(m_playerAllianceExpLevel));
				obj.Put("badge_id", new LogicJSONNumber(m_playerAllianceBadge));

				jsonObject.Put("attacker_alliance", obj);
			}

			if (m_value284 != null)
			{
				LogicJSONObject obj = new LogicJSONObject(5);

				obj.Put("id_hi", new LogicJSONNumber(m_value284.GetHigherInt()));
				obj.Put("id_lo", new LogicJSONNumber(m_value284.GetLowerInt()));
				obj.Put("name", new LogicJSONString(m_enemyAllianceName));
				obj.Put("level", new LogicJSONNumber(m_value280));
				obj.Put("badge_id", new LogicJSONNumber(m_enemyAllianceBadge));

				jsonObject.Put("opponent_alliance", obj);
			}

			if (m_replayId != null)
			{
				jsonObject.Put("attacker_replay_id_hi", new LogicJSONNumber(m_replayId.GetHigherInt()));
				jsonObject.Put("attacker_replay_id_lo", new LogicJSONNumber(m_replayId.GetLowerInt()));
				jsonObject.Put("attacker_replay_shard_id", new LogicJSONNumber(m_replayShardId));
				jsonObject.Put("attacker_replay_major_v", new LogicJSONNumber(m_majorVersion));
				jsonObject.Put("attacker_replay_build_v", new LogicJSONNumber(m_minorVersion));
				jsonObject.Put("attacker_replay_content_v", new LogicJSONNumber(m_contentVersion));
			}

			if (m_replayIdEnemy != null)
			{
				jsonObject.Put("opponent_replay_id_hi", new LogicJSONNumber(m_replayIdEnemy.GetHigherInt()));
				jsonObject.Put("opponent_replay_id_lo", new LogicJSONNumber(m_replayIdEnemy.GetLowerInt()));
				jsonObject.Put("opponent_replay_shard_id", new LogicJSONNumber(m_replayShardIdEnemy));
				jsonObject.Put("opponent_replay_major_v", new LogicJSONNumber(m_majorVersionEnemy));
				jsonObject.Put("opponent_replay_build_v", new LogicJSONNumber(m_minorVersionEnemy));
				jsonObject.Put("opponent_replay_content_v", new LogicJSONNumber(m_contentVersionEnemy));

				if (m_homeIdEnemy != null)
				{
					jsonObject.Put("opponent_home_id_high", new LogicJSONNumber(m_homeIdEnemy.GetHigherInt()));
					jsonObject.Put("opponent_home_id_low", new LogicJSONNumber(m_homeIdEnemy.GetLowerInt()));
				}

				if (m_avatarIdEnemy != null)
				{
					jsonObject.Put("opponent_avatar_id_high", new LogicJSONNumber(m_avatarIdEnemy.GetHigherInt()));
					jsonObject.Put("opponent_avatar_id_low", new LogicJSONNumber(m_avatarIdEnemy.GetLowerInt()));
				}
			}
		}
	}
}