using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class ChallengeDoneStreamEntry : StreamEntry
	{
		private string s_battleLogJSON;
		private int i_majorVersion;
		private int i_minorVersion;
		private int i_contentVersion;
		private int i_value128;
		private bool b_value132;
		private LogicLong m_replayId;
		private int i_replayShardId;

		public ChallengeDoneStreamEntry()
		{
			i_replayShardId = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			s_battleLogJSON = stream.ReadString(900000);
			i_majorVersion = stream.ReadVInt();
			i_minorVersion = stream.ReadVInt();
			i_contentVersion = stream.ReadVInt();
			i_value128 = stream.ReadVInt();
			b_value132 = stream.ReadBoolean();

			if (stream.ReadBoolean())
			{
				i_replayShardId = stream.ReadVInt();
				m_replayId = stream.ReadLong();
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteString(s_battleLogJSON);
			encoder.WriteVInt(i_majorVersion);
			encoder.WriteVInt(i_minorVersion);
			encoder.WriteVInt(i_contentVersion);
			encoder.WriteVInt(i_value128);
			encoder.WriteBoolean(b_value132);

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

			s_battleLogJSON = null;
			i_majorVersion = 0;
			i_minorVersion = 0;
			i_contentVersion = 0;
			i_value128 = 0;
			b_value132 = false;
			m_replayId = null;
			i_replayShardId = -1;
		}

		public string GetBattleLogJSON()
		{
			return s_battleLogJSON;
		}

		public void SetBattleLogJSON(string value)
		{
			s_battleLogJSON = value;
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

			s_battleLogJSON = jsonObject.GetJSONString("battleLog").GetStringValue();
			i_majorVersion = jsonObject.GetJSONNumber("replay_major_v").GetIntValue();
			i_minorVersion = jsonObject.GetJSONNumber("replay_build_v").GetIntValue();
			i_contentVersion = jsonObject.GetJSONNumber("replay_content_v").GetIntValue();

			i_value128 = LogicJSONHelper.GetInt(jsonObject, "value128", 0, false);
			b_value132 = LogicJSONHelper.GetBool(jsonObject, "value132");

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
			jsonObject.Put("battleLog", new LogicJSONString(s_battleLogJSON));
			jsonObject.Put("replay_major_v", new LogicJSONNumber(i_majorVersion));
			jsonObject.Put("replay_build_v", new LogicJSONNumber(i_minorVersion));
			jsonObject.Put("replay_content_v", new LogicJSONNumber(i_contentVersion));
			jsonObject.Put("value128", new LogicJSONNumber(i_value128));
			jsonObject.Put("value132", new LogicJSONBoolean(b_value132));

			if (m_replayId != null)
			{
				jsonObject.Put("replay_shard_id", new LogicJSONNumber(i_replayShardId));
				jsonObject.Put("replay_id_hi", new LogicJSONNumber(m_replayId.GetHigherInt()));
				jsonObject.Put("replay_id_lo", new LogicJSONNumber(m_replayId.GetLowerInt()));
			}
		}
	}
}