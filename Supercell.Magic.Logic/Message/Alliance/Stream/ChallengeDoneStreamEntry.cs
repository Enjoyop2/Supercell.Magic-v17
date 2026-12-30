using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class ChallengeDoneStreamEntry : StreamEntry
	{
		private string m_battleLogJSON;
		private int m_majorVersion;
		private int m_minorVersion;
		private int m_contentVersion;
		private int m_value128;
		private bool m_value132;
		private LogicLong m_replayId;
		private int m_replayShardId;

		public ChallengeDoneStreamEntry()
		{
			m_replayShardId = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_battleLogJSON = stream.ReadString(900000);
			m_majorVersion = stream.ReadVInt();
			m_minorVersion = stream.ReadVInt();
			m_contentVersion = stream.ReadVInt();
			m_value128 = stream.ReadVInt();
			m_value132 = stream.ReadBoolean();

			if (stream.ReadBoolean())
			{
				m_replayShardId = stream.ReadVInt();
				m_replayId = stream.ReadLong();
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteString(m_battleLogJSON);
			encoder.WriteVInt(m_majorVersion);
			encoder.WriteVInt(m_minorVersion);
			encoder.WriteVInt(m_contentVersion);
			encoder.WriteVInt(m_value128);
			encoder.WriteBoolean(m_value132);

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

			m_battleLogJSON = null;
			m_majorVersion = 0;
			m_minorVersion = 0;
			m_contentVersion = 0;
			m_value128 = 0;
			m_value132 = false;
			m_replayId = null;
			m_replayShardId = -1;
		}

		public string GetBattleLogJSON()
		{
			return m_battleLogJSON;
		}

		public void SetBattleLogJSON(string value)
		{
			m_battleLogJSON = value;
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

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.CHALLENGE_DONE;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

			if (baseObject == null)
			{
				Debugger.Error("ChallengeDoneStreamEntry::load base is NULL");
			}

			base.Load(baseObject);

			m_battleLogJSON = jsonObject.GetJSONString("battleLog").GetStringValue();
			m_majorVersion = jsonObject.GetJSONNumber("replay_major_v").GetIntValue();
			m_minorVersion = jsonObject.GetJSONNumber("replay_build_v").GetIntValue();
			m_contentVersion = jsonObject.GetJSONNumber("replay_content_v").GetIntValue();

			m_value128 = LogicJSONHelper.GetInt(jsonObject, "value128", 0, false);
			m_value132 = LogicJSONHelper.GetBool(jsonObject, "value132");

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
			jsonObject.Put("battleLog", new LogicJSONString(m_battleLogJSON));
			jsonObject.Put("replay_major_v", new LogicJSONNumber(m_majorVersion));
			jsonObject.Put("replay_build_v", new LogicJSONNumber(m_minorVersion));
			jsonObject.Put("replay_content_v", new LogicJSONNumber(m_contentVersion));
			jsonObject.Put("value128", new LogicJSONNumber(m_value128));
			jsonObject.Put("value132", new LogicJSONBoolean(m_value132));

			if (m_replayId != null)
			{
				jsonObject.Put("replay_shard_id", new LogicJSONNumber(m_replayShardId));
				jsonObject.Put("replay_id_hi", new LogicJSONNumber(m_replayId.GetHigherInt()));
				jsonObject.Put("replay_id_lo", new LogicJSONNumber(m_replayId.GetLowerInt()));
			}
		}
	}
}