using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class BattleReportStreamEntry : AvatarStreamEntry
	{
		private string s_battleLogJSON;
		private string s_replayJSON;
		private bool b_revengeUsed;
		private int i_value76;
		private int i_majorVersion;
		private int i_minorVersion;
		private int i_contentVersion;
		private string s_allianceName;
		private int i_replayShardId;
		private LogicLong m_replayId;
		private bool b_value124;
		private readonly AvatarStreamEntryType m_streamEntryType;

		public BattleReportStreamEntry(AvatarStreamEntryType streamEntryType)
		{
			m_streamEntryType = streamEntryType;
			s_allianceName = string.Empty;
			i_replayShardId = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			s_battleLogJSON = stream.ReadString(900000);
			b_revengeUsed = stream.ReadBoolean();
			i_value76 = stream.ReadInt();
			i_majorVersion = stream.ReadInt();
			i_minorVersion = stream.ReadInt();
			i_contentVersion = stream.ReadInt();
			s_allianceName = stream.ReadStringReference(900000);

			if (stream.ReadBoolean())
			{
				i_replayShardId = stream.ReadInt();
				m_replayId = stream.ReadLong();
			}

			b_value124 = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteString(s_battleLogJSON);
			encoder.WriteBoolean(b_revengeUsed);
			encoder.WriteInt(i_value76);
			encoder.WriteInt(i_majorVersion);
			encoder.WriteInt(i_minorVersion);
			encoder.WriteInt(i_contentVersion);
			encoder.WriteStringReference(s_allianceName);

			if (m_replayId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteInt(i_replayShardId);
				encoder.WriteLong(m_replayId);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteBoolean(b_value124);
		}

		public override void Destruct()
		{
			base.Destruct();

			s_battleLogJSON = null;
			s_replayJSON = null;
			b_revengeUsed = false;
			i_value76 = 0;
			i_majorVersion = 0;
			i_minorVersion = 0;
			i_contentVersion = 0;
			s_allianceName = string.Empty;
			i_replayShardId = -1;
			m_replayId = null;
			b_value124 = false;
		}

		public string GetBattleLogJSON()
		{
			return s_battleLogJSON;
		}

		public void SetBattleLogJSON(string value)
		{
			s_battleLogJSON = value;
		}

		public string GetReplayJSON()
		{
			return s_replayJSON;
		}

		public bool IsRevengeUsed()
		{
			return b_revengeUsed;
		}

		public void SetRevengeUsed(bool value)
		{
			b_revengeUsed = value;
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

		public string GetAllianceName()
		{
			return s_allianceName;
		}

		public void SetAllianceName(string value)
		{
			s_allianceName = value;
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

		public override AvatarStreamEntryType GetStreamEntryType()
		{
			return m_streamEntryType;
		}

		public override void UpdateStateFrom(AvatarStreamEntry entry)
		{
			if (entry.GetStreamEntryType() == AvatarStreamEntryType.DEFENDER_BATTLE_REPORT ||
				entry.GetStreamEntryType() == AvatarStreamEntryType.ATTACKER_BATTLE_REPORT)
			{
				BattleReportStreamEntry battleReportEntry = (BattleReportStreamEntry)entry;

				b_revengeUsed = battleReportEntry.b_revengeUsed;
				i_replayShardId = battleReportEntry.m_replayId != null ? battleReportEntry.i_replayShardId : -1;
				m_replayId = battleReportEntry.m_replayId?.Clone();
			}
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

			if (baseObject == null)
			{
				Debugger.Error("BattleReportStreamEntry::load base is NULL");
			}

			base.Load(baseObject);

			s_battleLogJSON = jsonObject.GetJSONString("battle_log").GetStringValue();
			i_majorVersion = jsonObject.GetJSONNumber("major_v").GetIntValue();
			i_minorVersion = jsonObject.GetJSONNumber("build_v").GetIntValue();
			i_contentVersion = jsonObject.GetJSONNumber("content_v").GetIntValue();
			i_replayShardId = jsonObject.GetJSONNumber("replay_shard_id").GetIntValue();
			b_revengeUsed = jsonObject.GetJSONBoolean("revenge_used").IsTrue();
			s_allianceName = LogicJSONHelper.GetString(jsonObject, "alli_name", string.Empty, false);
			i_value76 = LogicJSONHelper.GetInt(jsonObject, "value76", 0);
			b_value124 = LogicJSONHelper.GetBool(jsonObject, "value124");

			LogicJSONNumber replayIdHigh = jsonObject.GetJSONNumber("replay_id_hi");

			if (replayIdHigh != null)
			{
				m_replayId = new LogicLong(replayIdHigh.GetIntValue(), jsonObject.GetJSONNumber("replay_id_lo").GetIntValue());
			}
		}

		public override void Save(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = new LogicJSONObject();

			base.Save(baseObject);

			jsonObject.Put("base", baseObject);
			jsonObject.Put("battle_log", new LogicJSONString(s_battleLogJSON));
			jsonObject.Put("major_v", new LogicJSONNumber(i_majorVersion));
			jsonObject.Put("build_v", new LogicJSONNumber(i_minorVersion));
			jsonObject.Put("content_v", new LogicJSONNumber(i_contentVersion));
			jsonObject.Put("replay_shard_id", new LogicJSONNumber(i_replayShardId));
			jsonObject.Put("revenge_used", new LogicJSONBoolean(b_revengeUsed));
			jsonObject.Put("alli_name", new LogicJSONString(s_allianceName));
			jsonObject.Put("value76", new LogicJSONNumber(i_value76));
			jsonObject.Put("value124", new LogicJSONBoolean(b_value124));

			if (m_replayId != null)
			{
				jsonObject.Put("replay_id_hi", new LogicJSONNumber(m_replayId.GetHigherInt()));
				jsonObject.Put("replay_id_lo", new LogicJSONNumber(m_replayId.GetLowerInt()));
			}
		}
	}
}