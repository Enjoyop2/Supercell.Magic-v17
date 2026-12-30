using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class ReplayStreamEntry : StreamEntry
	{
		private int m_replayShardId;
		private LogicLong m_replayId;
		private bool m_attack;
		private string m_message;
		private string m_opponentName;
		private string m_battleJSON;
		private int m_majorVersion;
		private int m_minorVersion;
		private int m_contentVersion;

		public ReplayStreamEntry()
		{
			m_opponentName = string.Empty;
			m_battleJSON = string.Empty;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_replayShardId = stream.ReadInt();
			m_replayId = stream.ReadLong();
			m_attack = stream.ReadBoolean();
			m_message = stream.ReadString(900000);
			m_opponentName = stream.ReadStringReference(900000);
			m_battleJSON = stream.ReadString(900000) ?? string.Empty;
			m_majorVersion = stream.ReadInt();
			m_minorVersion = stream.ReadInt();
			m_contentVersion = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(m_replayShardId);
			encoder.WriteLong(m_replayId);
			encoder.WriteBoolean(m_attack);
			encoder.WriteString(m_message);
			encoder.WriteStringReference(m_opponentName);
			encoder.WriteString(m_battleJSON);
			encoder.WriteInt(m_majorVersion);
			encoder.WriteInt(m_minorVersion);
			encoder.WriteInt(m_contentVersion);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_replayShardId = 0;
			m_replayId = null;
			m_attack = false;
			m_message = null;
			m_opponentName = string.Empty;
			m_battleJSON = string.Empty;
			m_majorVersion = 0;
			m_minorVersion = 0;
			m_contentVersion = 0;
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

		public bool IsAttack()
		{
			return m_attack;
		}

		public void SetAttack(bool value)
		{
			m_attack = value;
		}

		public string GetMessage()
		{
			return m_message;
		}

		public void SetMessage(string value)
		{
			m_message = value;
		}

		public string GetOpponentName()
		{
			return m_opponentName;
		}

		public void SetOpponentName(string value)
		{
			m_opponentName = value;
		}

		public string GetBattleJSON()
		{
			return m_battleJSON;
		}

		public void SetBattleJSON(string value)
		{
			m_battleJSON = value;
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

		public override bool IsReactable()
		{
			return true;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.REPLAY;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

			if (baseObject == null)
			{
				Debugger.Error("ReplayStreamEntry::load base is NULL");
			}

			base.Load(baseObject);

			m_battleJSON = jsonObject.GetJSONString("battleLog").GetStringValue();
			m_message = jsonObject.GetJSONString("message").GetStringValue();
			m_opponentName = jsonObject.GetJSONString("opponent_name").GetStringValue();
			m_attack = jsonObject.GetJSONBoolean("attack").IsTrue();
			m_majorVersion = jsonObject.GetJSONNumber("replay_major_v").GetIntValue();
			m_minorVersion = jsonObject.GetJSONNumber("replay_build_v").GetIntValue();
			m_contentVersion = jsonObject.GetJSONNumber("replay_content_v").GetIntValue();

			LogicJSONNumber replayShardId = jsonObject.GetJSONNumber("replay_shard_id");

			if (replayShardId != null)
			{
				m_replayShardId = replayShardId.GetIntValue();
				m_replayId = new LogicLong(jsonObject.GetJSONNumber("replay_id_hi").GetIntValue(), jsonObject.GetJSONNumber("replay_id_lo").GetIntValue());
			}
		}

		public override void Save(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = new LogicJSONObject();

			base.Save(baseObject);

			jsonObject.Put("base", baseObject);
			jsonObject.Put("battleLog", new LogicJSONString(m_battleJSON));
			jsonObject.Put("message", new LogicJSONString(m_message));
			jsonObject.Put("opponent_name", new LogicJSONString(m_opponentName));
			jsonObject.Put("attack", new LogicJSONBoolean(m_attack));
			jsonObject.Put("replay_major_v", new LogicJSONNumber(m_majorVersion));
			jsonObject.Put("replay_build_v", new LogicJSONNumber(m_minorVersion));
			jsonObject.Put("replay_content_v", new LogicJSONNumber(m_contentVersion));

			if (m_replayId != null)
			{
				jsonObject.Put("replay_shard_id", new LogicJSONNumber(m_replayShardId));
				jsonObject.Put("replay_id_hi", new LogicJSONNumber(m_replayId.GetHigherInt()));
				jsonObject.Put("replay_id_lo", new LogicJSONNumber(m_replayId.GetLowerInt()));
			}
		}
	}
}