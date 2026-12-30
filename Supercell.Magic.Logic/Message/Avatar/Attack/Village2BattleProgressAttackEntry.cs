using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Attack
{
	public class Village2BattleProgressAttackEntry : Village2AttackEntry
	{
		private int i_resultType;

		private int i_attackerStars;
		private int i_attackerDestructionPercentage;

		private int i_opponentStars;
		private int i_opponentDestructionPercentage;

		private int i_goldCount;
		private int i_elixirCount;
		private int i_scoreCount;

		private int i_attackerReplayShardId;
		private int i_opponentReplayShardId;

		private int i_attackerReplayMajorVersion;
		private int i_attackerReplayBuildVersion;
		private int i_attackerReplayContentVersion;

		private int i_opponentReplayMajorVersion;
		private int i_opponentReplayBuildVersion;
		private int i_opponentReplayContentVersion;

		private LogicLong m_attackerReplayId;
		private LogicLong m_opponentReplayId;

		private string s_attackerBattleLog;
		private string s_opponentBattleLog;

		private bool b_battleEnded;

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_resultType);
			encoder.WriteInt(i_attackerStars);
			encoder.WriteInt(i_attackerDestructionPercentage);
			encoder.WriteInt(i_opponentStars);
			encoder.WriteInt(i_opponentDestructionPercentage);
			encoder.WriteInt(i_goldCount);
			encoder.WriteInt(i_elixirCount);
			encoder.WriteInt(i_scoreCount);
			encoder.WriteBoolean(b_battleEnded);

			if (m_attackerReplayId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_attackerReplayId);
				encoder.WriteInt(i_attackerReplayShardId);
				encoder.WriteInt(i_attackerReplayMajorVersion);
				encoder.WriteInt(i_attackerReplayBuildVersion);
				encoder.WriteInt(i_attackerReplayContentVersion);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			if (m_opponentReplayId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_opponentReplayId);
				encoder.WriteInt(i_opponentReplayShardId);
				encoder.WriteInt(i_opponentReplayMajorVersion);
				encoder.WriteInt(i_opponentReplayBuildVersion);
				encoder.WriteInt(i_opponentReplayContentVersion);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteInt(0);
			encoder.WriteString(s_attackerBattleLog);
			encoder.WriteString(s_opponentBattleLog);
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_resultType = stream.ReadVInt();

			i_attackerStars = stream.ReadInt();
			i_attackerDestructionPercentage = stream.ReadInt();
			i_opponentStars = stream.ReadInt();
			i_opponentDestructionPercentage = stream.ReadInt();
			i_goldCount = stream.ReadInt();
			i_elixirCount = stream.ReadInt();
			i_scoreCount = stream.ReadInt();
			b_battleEnded = stream.ReadBoolean();

			if (stream.ReadBoolean())
			{
				m_attackerReplayId = stream.ReadLong();
				i_attackerReplayShardId = stream.ReadInt();
				i_attackerReplayMajorVersion = stream.ReadInt();
				i_attackerReplayBuildVersion = stream.ReadInt();
				i_attackerReplayContentVersion = stream.ReadInt();
			}

			if (stream.ReadBoolean())
			{
				m_opponentReplayId = stream.ReadLong();
				i_opponentReplayShardId = stream.ReadInt();
				i_opponentReplayMajorVersion = stream.ReadInt();
				i_opponentReplayBuildVersion = stream.ReadInt();
				i_opponentReplayContentVersion = stream.ReadInt();
			}

			stream.ReadInt();

			s_attackerBattleLog = stream.ReadString(900000);
			s_opponentBattleLog = stream.ReadString(900000);
		}

		public override int GetAttackEntryType()
		{
			return Village2AttackEntry.ATTACK_ENTRY_TYPE_BATTLE_PROGRESS;
		}

		public bool IsBattleEnded()
		{
			return b_battleEnded;
		}

		public void SetBattleEnded(bool ended)
		{
			b_battleEnded = ended;
		}

		public int GetResultType()
		{
			return i_resultType;
		}

		public void SetResultType(int value)
		{
			i_resultType = value;
		}

		public int GetAttackerStars()
		{
			return i_attackerStars;
		}

		public void SetAttackerStars(int value)
		{
			i_attackerStars = value;
		}

		public int GetAttackerDestructionPercentage()
		{
			return i_attackerDestructionPercentage;
		}

		public void SetAttackerDestructionPercentage(int value)
		{
			i_attackerDestructionPercentage = value;
		}

		public int GetOpponentStars()
		{
			return i_opponentStars;
		}

		public void SetOpponentStars(int value)
		{
			i_opponentStars = value;
		}

		public int GetOpponentDestructionPercentage()
		{
			return i_opponentDestructionPercentage;
		}

		public void SetOpponentDestructionPercentage(int value)
		{
			i_opponentDestructionPercentage = value;
		}

		public int GetGoldCount()
		{
			return i_goldCount;
		}

		public void SetGoldCount(int value)
		{
			i_goldCount = value;
		}

		public int GetElixirCount()
		{
			return i_elixirCount;
		}

		public void SetElixirCount(int value)
		{
			i_elixirCount = value;
		}

		public int GetScoreCount()
		{
			return i_scoreCount;
		}

		public void SetScoreCount(int value)
		{
			i_scoreCount = value;
		}

		public int GetAttackerReplayShardId()
		{
			return i_attackerReplayShardId;
		}

		public void SetAttackerReplayShardId(int value)
		{
			i_attackerReplayShardId = value;
		}

		public int GetOpponentReplayShardId()
		{
			return i_opponentReplayShardId;
		}

		public void SetOpponentReplayShardId(int value)
		{
			i_opponentReplayShardId = value;
		}

		public int GetAttackerReplayMajorVersion()
		{
			return i_attackerReplayMajorVersion;
		}

		public void SetAttackerReplayMajorVersion(int value)
		{
			i_attackerReplayMajorVersion = value;
		}

		public int GetAttackerReplayBuildVersion()
		{
			return i_attackerReplayBuildVersion;
		}

		public void SetAttackerReplayBuildVersion(int value)
		{
			i_attackerReplayBuildVersion = value;
		}

		public int GetAttackerReplayContentVersion()
		{
			return i_attackerReplayContentVersion;
		}

		public void SetAttackerReplayContentVersion(int value)
		{
			i_attackerReplayContentVersion = value;
		}

		public int GetOpponentReplayMajorVersion()
		{
			return i_opponentReplayMajorVersion;
		}

		public void SetOpponentReplayMajorVersion(int value)
		{
			i_opponentReplayMajorVersion = value;
		}

		public int GetOpponentReplayBuildVersion()
		{
			return i_opponentReplayBuildVersion;
		}

		public void SetOpponentReplayBuildVersion(int value)
		{
			i_opponentReplayBuildVersion = value;
		}

		public int GetOpponentReplayContentVersion()
		{
			return i_opponentReplayContentVersion;
		}

		public void SetOpponentReplayContentVersion(int value)
		{
			i_opponentReplayContentVersion = value;
		}

		public LogicLong GetAttackerReplayId()
		{
			return m_attackerReplayId;
		}

		public void SetAttackerReplayId(LogicLong value)
		{
			m_attackerReplayId = value;
		}

		public LogicLong GetOpponentReplayId()
		{
			return m_opponentReplayId;
		}

		public void SetOpponentReplayId(LogicLong value)
		{
			m_opponentReplayId = value;
		}

		public string GetAttackerBattleLog()
		{
			return s_attackerBattleLog;
		}

		public void SetAttackerBattleLog(string value)
		{
			s_attackerBattleLog = value;
		}

		public string GetOpponentBattleLog()
		{
			return s_opponentBattleLog;
		}

		public void SetOpponentBattleLog(string value)
		{
			s_opponentBattleLog = value;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject.GetJSONObject("base"));

			i_resultType = jsonObject.GetJSONNumber("battle_result").GetIntValue();
			i_attackerStars = jsonObject.GetJSONNumber("attacker_stars").GetIntValue();
			i_attackerDestructionPercentage = jsonObject.GetJSONNumber("attacker_destruction_percentage").GetIntValue();
			i_opponentStars = jsonObject.GetJSONNumber("opponent_stars").GetIntValue();
			i_opponentDestructionPercentage = jsonObject.GetJSONNumber("opponent_destruction_percentage").GetIntValue();
			i_goldCount = jsonObject.GetJSONNumber("golds").GetIntValue();
			i_elixirCount = jsonObject.GetJSONNumber("elixirs").GetIntValue();
			i_scoreCount = jsonObject.GetJSONNumber("scores").GetIntValue();
			b_battleEnded = jsonObject.GetJSONBoolean("battle_ended").IsTrue();

			LogicJSONNumber attackerReplayIdHighNumber = jsonObject.GetJSONNumber("attacker_replay_id_hi");

			if (attackerReplayIdHighNumber != null)
			{
				m_attackerReplayId = new LogicLong(attackerReplayIdHighNumber.GetIntValue(), jsonObject.GetJSONNumber("attacker_replay_id_lo").GetIntValue());
				i_attackerReplayShardId = jsonObject.GetJSONNumber("attacker_replay_shard_id").GetIntValue();
				i_attackerReplayMajorVersion = jsonObject.GetJSONNumber("attacker_replay_major_v").GetIntValue();
				i_attackerReplayBuildVersion = jsonObject.GetJSONNumber("attacker_replay_build_v").GetIntValue();
				i_attackerReplayContentVersion = jsonObject.GetJSONNumber("attacker_replay_content_v").GetIntValue();
			}

			LogicJSONNumber opponentReplayIdHighNumber = jsonObject.GetJSONNumber("opponent_replay_id_hi");

			if (opponentReplayIdHighNumber != null)
			{
				m_attackerReplayId = new LogicLong(opponentReplayIdHighNumber.GetIntValue(), jsonObject.GetJSONNumber("opponent_replay_id_lo").GetIntValue());
				i_attackerReplayShardId = jsonObject.GetJSONNumber("opponent_replay_shard_id").GetIntValue();
				i_attackerReplayMajorVersion = jsonObject.GetJSONNumber("opponent_replay_major_v").GetIntValue();
				i_attackerReplayBuildVersion = jsonObject.GetJSONNumber("opponent_replay_build_v").GetIntValue();
				i_attackerReplayContentVersion = jsonObject.GetJSONNumber("opponent_replay_content_v").GetIntValue();
			}

			s_attackerBattleLog = jsonObject.GetJSONString("attacker_battleLog").GetStringValue();
			s_opponentBattleLog = jsonObject.GetJSONString("opponent_battleLog").GetStringValue();
		}

		public override void Save(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = new LogicJSONObject();

			base.Save(baseObject);

			jsonObject.Put("base", baseObject);
			jsonObject.Put("battle_result", new LogicJSONNumber(i_resultType));
			jsonObject.Put("attacker_stars", new LogicJSONNumber(i_attackerStars));
			jsonObject.Put("attacker_destruction_percentage", new LogicJSONNumber(i_attackerDestructionPercentage));
			jsonObject.Put("opponent_stars", new LogicJSONNumber(i_opponentStars));
			jsonObject.Put("opponent_destruction_percentage", new LogicJSONNumber(i_opponentDestructionPercentage));
			jsonObject.Put("golds", new LogicJSONNumber(i_goldCount));
			jsonObject.Put("elixirs", new LogicJSONNumber(i_elixirCount));
			jsonObject.Put("scores", new LogicJSONNumber(i_scoreCount));
			jsonObject.Put("battle_ended", new LogicJSONBoolean(b_battleEnded));

			if (m_attackerReplayId != null)
			{
				jsonObject.Put("attacker_replay_id_hi", new LogicJSONNumber(m_attackerReplayId.GetHigherInt()));
				jsonObject.Put("attacker_replay_id_lo", new LogicJSONNumber(m_attackerReplayId.GetLowerInt()));
				jsonObject.Put("attacker_replay_shard_id", new LogicJSONNumber(i_attackerReplayShardId));
				jsonObject.Put("attacker_replay_major_v", new LogicJSONNumber(i_attackerReplayMajorVersion));
				jsonObject.Put("attacker_replay_build_v", new LogicJSONNumber(i_attackerReplayBuildVersion));
				jsonObject.Put("attacker_replay_content_v", new LogicJSONNumber(i_attackerReplayContentVersion));
			}

			if (m_opponentReplayId != null)
			{
				jsonObject.Put("opponent_replay_id_hi", new LogicJSONNumber(m_opponentReplayId.GetHigherInt()));
				jsonObject.Put("opponent_replay_id_lo", new LogicJSONNumber(m_opponentReplayId.GetLowerInt()));
				jsonObject.Put("opponent_replay_shard_id", new LogicJSONNumber(i_opponentReplayShardId));
				jsonObject.Put("opponent_replay_major_v", new LogicJSONNumber(i_opponentReplayMajorVersion));
				jsonObject.Put("opponent_replay_build_v", new LogicJSONNumber(i_opponentReplayBuildVersion));
				jsonObject.Put("opponent_replay_content_v", new LogicJSONNumber(i_opponentReplayContentVersion));
			}

			jsonObject.Put("attacker_battleLog", new LogicJSONString(s_attackerBattleLog));
			jsonObject.Put("opponent_battleLog", new LogicJSONString(s_opponentBattleLog));
		}
	}
}