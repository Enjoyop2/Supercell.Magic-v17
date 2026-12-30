using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class DuelReplayStreamEntry : StreamEntry
	{
		private int i_stars;
		private int i_destructionPercentage;
		private int i_starsEnemy;
		private int i_destructionPercentageEnemy;
		private int i_timeLeftSecs;
		private int i_timeLeftSecsEnemy;
		private int i_value136;
		private string s_enemyName;
		private string s_playerAllianceName;
		private int i_playerAllianceBadge;
		private int i_playerAllianceExpLevel;
		private string s_enemyAllianceName;
		private int i_enemyAllianceBadge;
		private int i_value280;
		private LogicLong m_value284;
		private LogicLong m_replayId;
		private int i_replayShardId;
		private int i_majorVersion;
		private int i_minorVersion;
		private int i_contentVersion;
		private LogicLong m_replayIdEnemy;
		private int i_replayShardIdEnemy;
		private int i_majorVersionEnemy;
		private int i_minorVersionEnemy;
		private int i_contentVersionEnemy;
		private LogicLong m_homeIdEnemy;
		private LogicLong m_avatarIdEnemy;

		public DuelReplayStreamEntry()
		{
			i_value136 = -1;
			s_enemyName = string.Empty;
			s_playerAllianceName = string.Empty;
			i_playerAllianceExpLevel = -1;
			s_enemyAllianceName = string.Empty;
			i_value280 = -1;
			m_value284 = new LogicLong();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_stars = stream.ReadInt();
			i_destructionPercentage = stream.ReadInt();
			i_starsEnemy = stream.ReadInt();
			i_destructionPercentageEnemy = stream.ReadInt();
			i_timeLeftSecs = stream.ReadInt();
			i_timeLeftSecsEnemy = stream.ReadInt();
			i_value136 = stream.ReadInt();
			s_enemyName = stream.ReadStringReference(900000);

			if (stream.ReadBoolean())
			{
				s_playerAllianceName = stream.ReadStringReference(900000);
				i_playerAllianceBadge = stream.ReadInt();
				i_playerAllianceExpLevel = stream.ReadInt();
			}

			if (stream.ReadBoolean())
			{
				s_enemyAllianceName = stream.ReadStringReference(900000);
				i_enemyAllianceBadge = stream.ReadInt();
				i_value280 = stream.ReadInt();
				m_value284 = stream.ReadLong();
			}

			if (stream.ReadBoolean())
			{
				m_replayId = stream.ReadLong();
				i_replayShardId = stream.ReadInt();
				i_majorVersion = stream.ReadInt();
				i_minorVersion = stream.ReadInt();
				i_contentVersion = stream.ReadInt();
			}

			if (stream.ReadBoolean())
			{
				m_replayIdEnemy = stream.ReadLong();
				i_replayShardIdEnemy = stream.ReadInt();
				i_majorVersionEnemy = stream.ReadInt();
				i_minorVersionEnemy = stream.ReadInt();
				i_contentVersionEnemy = stream.ReadInt();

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

			encoder.WriteInt(i_stars);
			encoder.WriteInt(i_destructionPercentage);
			encoder.WriteInt(i_starsEnemy);
			encoder.WriteInt(i_destructionPercentageEnemy);
			encoder.WriteInt(i_timeLeftSecs);
			encoder.WriteInt(i_timeLeftSecsEnemy);
			encoder.WriteInt(i_value136);
			encoder.WriteStringReference(s_enemyName);

			if (s_playerAllianceName.Length != 0)
			{
				encoder.WriteBoolean(true);
				encoder.WriteStringReference(s_playerAllianceName);
				encoder.WriteInt(i_playerAllianceBadge);
				encoder.WriteInt(i_playerAllianceExpLevel);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			if (s_enemyAllianceName.Length != 0)
			{
				encoder.WriteBoolean(true);
				encoder.WriteStringReference(s_enemyAllianceName);
				encoder.WriteInt(i_enemyAllianceBadge);
				encoder.WriteInt(i_value280);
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
				encoder.WriteInt(i_replayShardId);
				encoder.WriteInt(i_majorVersion);
				encoder.WriteInt(i_minorVersion);
				encoder.WriteInt(i_contentVersion);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			if (m_replayIdEnemy != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_replayIdEnemy);
				encoder.WriteInt(i_replayShardIdEnemy);
				encoder.WriteInt(i_majorVersionEnemy);
				encoder.WriteInt(i_minorVersionEnemy);
				encoder.WriteInt(i_contentVersionEnemy);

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

			i_stars = 0;
			i_destructionPercentage = 0;
			i_starsEnemy = 0;
			i_destructionPercentageEnemy = 0;
			i_timeLeftSecs = 0;
			i_timeLeftSecsEnemy = 0;
			i_value136 = -1;
			s_enemyName = string.Empty;
			s_playerAllianceName = string.Empty;
			i_playerAllianceBadge = 0;
			i_playerAllianceExpLevel = -1;
			s_enemyAllianceName = string.Empty;
			i_enemyAllianceBadge = 0;
			i_value280 = -1;
			m_value284 = new LogicLong();
			m_replayId = null;
			i_replayShardId = 0;
			i_majorVersion = 0;
			i_minorVersion = 0;
			i_contentVersion = 0;
			m_replayIdEnemy = null;
			i_replayShardIdEnemy = 0;
			i_majorVersionEnemy = 0;
			i_minorVersionEnemy = 0;
			i_contentVersionEnemy = 0;
			m_homeIdEnemy = null;
			m_avatarIdEnemy = null;
		}

		public int GetStars()
		{
			return i_stars;
		}

		public void SetStars(int value)
		{
			i_stars = value;
		}

		public int GetDestructionPercentage()
		{
			return i_destructionPercentage;
		}

		public void SetDestructionPercentage(int value)
		{
			i_destructionPercentage = value;
		}

		public int GetStarsEnemy()
		{
			return i_starsEnemy;
		}

		public void SetStarsEnemy(int value)
		{
			i_starsEnemy = value;
		}

		public int GetDestructionPercentageEnemy()
		{
			return i_destructionPercentageEnemy;
		}

		public void SetDestructionPercentageEnemy(int value)
		{
			i_destructionPercentageEnemy = value;
		}

		public int GetTimeLeftSecs()
		{
			return i_timeLeftSecs;
		}

		public void SetTimeLeftSecs(int value)
		{
			i_timeLeftSecs = value;
		}

		public int GetTimeLeftSecsEnemy()
		{
			return i_timeLeftSecsEnemy;
		}

		public void SetTimeLeftSecsEnemy(int value)
		{
			i_timeLeftSecsEnemy = value;
		}

		public int GetValue136()
		{
			return i_value136;
		}

		public void SetValue136(int value)
		{
			i_value136 = value;
		}

		public string GetEnemyName()
		{
			return s_enemyName;
		}

		public void SetEnemyName(string value)
		{
			s_enemyName = value;
		}

		public string GetPlayerAllianceName()
		{
			return s_playerAllianceName;
		}

		public void SetPlayerAllianceName(string value)
		{
			s_playerAllianceName = value;
		}

		public int GetPlayerAllianceBadge()
		{
			return i_playerAllianceBadge;
		}

		public void SetPlayerAllianceBadge(int value)
		{
			i_playerAllianceBadge = value;
		}

		public int GetPlayerAllianceExpLevel()
		{
			return i_playerAllianceExpLevel;
		}

		public void SetPlayerAllianceExpLevel(int value)
		{
			i_playerAllianceExpLevel = value;
		}

		public string GetEnemyAllianceName()
		{
			return s_enemyAllianceName;
		}

		public void SetEnemyAllianceName(string value)
		{
			s_enemyAllianceName = value;
		}

		public int GetEnemyAllianceBadge()
		{
			return i_enemyAllianceBadge;
		}

		public void SetEnemyAllianceBadge(int value)
		{
			i_enemyAllianceBadge = value;
		}

		public int GetValue280()
		{
			return i_value280;
		}

		public void SetValue280(int value)
		{
			i_value280 = value;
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
			return i_replayShardId;
		}

		public void SetReplayShardId(int value)
		{
			i_replayShardId = value;
		}

		public int GetMajorVersion()
		{
			return i_majorVersion;
		}

		public void SetMajorVersion(int value)
		{
			i_majorVersion = value;
		}

		public int GetMinorVersion()
		{
			return i_minorVersion;
		}

		public void SetMinorVersion(int value)
		{
			i_minorVersion = value;
		}

		public int GetContentVersion()
		{
			return i_contentVersion;
		}

		public void SetContentVersion(int value)
		{
			i_contentVersion = value;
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
			return i_replayShardIdEnemy;
		}

		public void SetReplayShardIdEnemy(int value)
		{
			i_replayShardIdEnemy = value;
		}

		public int GetMajorVersionEnemy()
		{
			return i_majorVersionEnemy;
		}

		public void SetMajorVersionEnemy(int value)
		{
			i_majorVersionEnemy = value;
		}

		public int GetMinorVersionEnemy()
		{
			return i_minorVersionEnemy;
		}

		public void SetMinorVersionEnemy(int value)
		{
			i_minorVersionEnemy = value;
		}

		public int GetContentVersionEnemy()
		{
			return i_contentVersionEnemy;
		}

		public void SetContentVersionEnemy(int value)
		{
			i_contentVersionEnemy = value;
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

			i_stars = jsonObject.GetJSONNumber("attacker_stars").GetIntValue();
			i_destructionPercentage = jsonObject.GetJSONNumber("attacker_destruction_percentage").GetIntValue();
			i_starsEnemy = jsonObject.GetJSONNumber("opponent_stars").GetIntValue();
			i_destructionPercentageEnemy = jsonObject.GetJSONNumber("opponent_destruction_percentage").GetIntValue();
			s_enemyName = jsonObject.GetJSONString("opponent_name").GetStringValue();
			i_timeLeftSecs = LogicJSONHelper.GetInt(jsonObject, "attacker_time_left_secs", 0, false);
			i_timeLeftSecsEnemy = LogicJSONHelper.GetInt(jsonObject, "opponent_time_left_secs", 0, false);
			i_value136 = LogicJSONHelper.GetInt(jsonObject, "value136", -1, false);

			LogicJSONObject attackerAllianceObject = jsonObject.GetJSONObject("attacker_alliance");

			if (attackerAllianceObject != null)
			{
				s_playerAllianceName = attackerAllianceObject.GetJSONString("name").GetStringValue();
				i_playerAllianceExpLevel = attackerAllianceObject.GetJSONNumber("level").GetIntValue();
				i_playerAllianceBadge = attackerAllianceObject.GetJSONNumber("badge_id").GetIntValue();
			}

			LogicJSONObject opponentAllianceObject = jsonObject.GetJSONObject("opponent_alliance");

			if (opponentAllianceObject != null)
			{
				m_value284 = new LogicLong(opponentAllianceObject.GetJSONNumber("id_hi").GetIntValue(), opponentAllianceObject.GetJSONNumber("id_lo").GetIntValue());
				s_enemyAllianceName = opponentAllianceObject.GetJSONString("name").GetStringValue();
				i_value280 = opponentAllianceObject.GetJSONNumber("level").GetIntValue();
				i_enemyAllianceBadge = opponentAllianceObject.GetJSONNumber("badge_id").GetIntValue();
			}

			LogicJSONNumber attackerReplayIdHighNumber = jsonObject.GetJSONNumber("attacker_replay_id_hi");

			if (attackerReplayIdHighNumber != null)
			{
				m_replayId = new LogicLong(attackerReplayIdHighNumber.GetIntValue(), jsonObject.GetJSONNumber("attacker_replay_id_lo").GetIntValue());
				i_replayShardId = jsonObject.GetJSONNumber("attacker_replay_shard_id").GetIntValue();
				i_majorVersion = jsonObject.GetJSONNumber("attacker_replay_major_v").GetIntValue();
				i_minorVersion = jsonObject.GetJSONNumber("attacker_replay_build_v").GetIntValue();
				i_contentVersion = jsonObject.GetJSONNumber("attacker_replay_content_v").GetIntValue();
			}

			LogicJSONNumber opponentReplayIdHighNumber = jsonObject.GetJSONNumber("opponent_replay_id_hi");

			if (opponentReplayIdHighNumber != null)
			{
				m_replayIdEnemy = new LogicLong(opponentReplayIdHighNumber.GetIntValue(), jsonObject.GetJSONNumber("opponent_replay_id_lo").GetIntValue());
				i_replayShardIdEnemy = jsonObject.GetJSONNumber("opponent_replay_shard_id").GetIntValue();
				i_majorVersionEnemy = jsonObject.GetJSONNumber("opponent_replay_major_v").GetIntValue();
				i_minorVersionEnemy = jsonObject.GetJSONNumber("opponent_replay_build_v").GetIntValue();
				i_contentVersionEnemy = jsonObject.GetJSONNumber("opponent_replay_content_v").GetIntValue();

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
			jsonObject.Put("attacker_stars", new LogicJSONNumber(i_stars));
			jsonObject.Put("attacker_destruction_percentage", new LogicJSONNumber(i_destructionPercentage));
			jsonObject.Put("opponent_stars", new LogicJSONNumber(i_starsEnemy));
			jsonObject.Put("opponent_destruction_percentage", new LogicJSONNumber(i_destructionPercentageEnemy));
			jsonObject.Put("opponent_name", new LogicJSONString(s_enemyName));
			jsonObject.Put("attacker_time_left_secs", new LogicJSONNumber(i_timeLeftSecs));
			jsonObject.Put("opponent_time_left_secs", new LogicJSONNumber(i_timeLeftSecsEnemy));
			jsonObject.Put("value136", new LogicJSONNumber(i_value136));

			if (s_playerAllianceName != null)
			{
				LogicJSONObject obj = new LogicJSONObject(3);

				obj.Put("name", new LogicJSONString(s_playerAllianceName));
				obj.Put("level", new LogicJSONNumber(i_playerAllianceExpLevel));
				obj.Put("badge_id", new LogicJSONNumber(i_playerAllianceBadge));

				jsonObject.Put("attacker_alliance", obj);
			}

			if (m_value284 != null)
			{
				LogicJSONObject obj = new LogicJSONObject(5);

				obj.Put("id_hi", new LogicJSONNumber(m_value284.GetHigherInt()));
				obj.Put("id_lo", new LogicJSONNumber(m_value284.GetLowerInt()));
				obj.Put("name", new LogicJSONString(s_enemyAllianceName));
				obj.Put("level", new LogicJSONNumber(i_value280));
				obj.Put("badge_id", new LogicJSONNumber(i_enemyAllianceBadge));

				jsonObject.Put("opponent_alliance", obj);
			}

			if (m_replayId != null)
			{
				jsonObject.Put("attacker_replay_id_hi", new LogicJSONNumber(m_replayId.GetHigherInt()));
				jsonObject.Put("attacker_replay_id_lo", new LogicJSONNumber(m_replayId.GetLowerInt()));
				jsonObject.Put("attacker_replay_shard_id", new LogicJSONNumber(i_replayShardId));
				jsonObject.Put("attacker_replay_major_v", new LogicJSONNumber(i_majorVersion));
				jsonObject.Put("attacker_replay_build_v", new LogicJSONNumber(i_minorVersion));
				jsonObject.Put("attacker_replay_content_v", new LogicJSONNumber(i_contentVersion));
			}

			if (m_replayIdEnemy != null)
			{
				jsonObject.Put("opponent_replay_id_hi", new LogicJSONNumber(m_replayIdEnemy.GetHigherInt()));
				jsonObject.Put("opponent_replay_id_lo", new LogicJSONNumber(m_replayIdEnemy.GetLowerInt()));
				jsonObject.Put("opponent_replay_shard_id", new LogicJSONNumber(i_replayShardIdEnemy));
				jsonObject.Put("opponent_replay_major_v", new LogicJSONNumber(i_majorVersionEnemy));
				jsonObject.Put("opponent_replay_build_v", new LogicJSONNumber(i_minorVersionEnemy));
				jsonObject.Put("opponent_replay_content_v", new LogicJSONNumber(i_contentVersionEnemy));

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