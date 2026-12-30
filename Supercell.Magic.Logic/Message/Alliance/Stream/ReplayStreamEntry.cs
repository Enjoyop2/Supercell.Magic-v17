using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class ReplayStreamEntry : StreamEntry
	{
		private int i_replayShardId;
		private LogicLong m_replayId;
		private bool b_attack;
		private string s_message;
		private string s_opponentName;
		private string s_battleJSON;
		private int i_majorVersion;
		private int i_minorVersion;
		private int i_contentVersion;

		public ReplayStreamEntry()
		{
			s_opponentName = string.Empty;
			s_battleJSON = string.Empty;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_replayShardId = stream.ReadInt();
			m_replayId = stream.ReadLong();
			b_attack = stream.ReadBoolean();
			s_message = stream.ReadString(900000);
			s_opponentName = stream.ReadStringReference(900000);
			s_battleJSON = stream.ReadString(900000) ?? string.Empty;
			i_majorVersion = stream.ReadInt();
			i_minorVersion = stream.ReadInt();
			i_contentVersion = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(i_replayShardId);
			encoder.WriteLong(m_replayId);
			encoder.WriteBoolean(b_attack);
			encoder.WriteString(s_message);
			encoder.WriteStringReference(s_opponentName);
			encoder.WriteString(s_battleJSON);
			encoder.WriteInt(i_majorVersion);
			encoder.WriteInt(i_minorVersion);
			encoder.WriteInt(i_contentVersion);
		}

		public override void Destruct()
		{
			base.Destruct();

			i_replayShardId = 0;
			m_replayId = null;
			b_attack = false;
			s_message = null;
			s_opponentName = string.Empty;
			s_battleJSON = string.Empty;
			i_majorVersion = 0;
			i_minorVersion = 0;
			i_contentVersion = 0;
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

		public bool IsAttack()
		{
			return b_attack;
		}

		public void SetAttack(bool value)
		{
			b_attack = value;
		}

		public string GetMessage()
		{
			return s_message;
		}

		public void SetMessage(string value)
		{
			s_message = value;
		}

		public string GetOpponentName()
		{
			return s_opponentName;
		}

		public void SetOpponentName(string value)
		{
			s_opponentName = value;
		}

		public string GetBattleJSON()
		{
			return s_battleJSON;
		}

		public void SetBattleJSON(string value)
		{
			s_battleJSON = value;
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

			s_battleJSON = jsonObject.GetJSONString("battleLog").GetStringValue();
			s_message = jsonObject.GetJSONString("message").GetStringValue();
			s_opponentName = jsonObject.GetJSONString("opponent_name").GetStringValue();
			b_attack = jsonObject.GetJSONBoolean("attack").IsTrue();
			i_majorVersion = jsonObject.GetJSONNumber("replay_major_v").GetIntValue();
			i_minorVersion = jsonObject.GetJSONNumber("replay_build_v").GetIntValue();
			i_contentVersion = jsonObject.GetJSONNumber("replay_content_v").GetIntValue();

			LogicJSONNumber replayShardId = jsonObject.GetJSONNumber("replay_shard_id");

			if (replayShardId != null)
			{
				i_replayShardId = replayShardId.GetIntValue();
				m_replayId = new LogicLong(jsonObject.GetJSONNumber("replay_id_hi").GetIntValue(), jsonObject.GetJSONNumber("replay_id_lo").GetIntValue());
			}
		}

		public override void Save(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = new LogicJSONObject();

			base.Save(baseObject);

			jsonObject.Put("base", baseObject);
			jsonObject.Put("battleLog", new LogicJSONString(s_battleJSON));
			jsonObject.Put("message", new LogicJSONString(s_message));
			jsonObject.Put("opponent_name", new LogicJSONString(s_opponentName));
			jsonObject.Put("attack", new LogicJSONBoolean(b_attack));
			jsonObject.Put("replay_major_v", new LogicJSONNumber(i_majorVersion));
			jsonObject.Put("replay_build_v", new LogicJSONNumber(i_minorVersion));
			jsonObject.Put("replay_content_v", new LogicJSONNumber(i_contentVersion));

			if (m_replayId != null)
			{
				jsonObject.Put("replay_shard_id", new LogicJSONNumber(i_replayShardId));
				jsonObject.Put("replay_id_hi", new LogicJSONNumber(m_replayId.GetHigherInt()));
				jsonObject.Put("replay_id_lo", new LogicJSONNumber(m_replayId.GetLowerInt()));
			}
		}
	}
}