using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class BattleReportStreamEntry : AvatarStreamEntry
	{
		private string m_battleLogJSON;
		private string m_replayJSON;
		private bool m_revengeUsed;
		private int m_value76;
		private int m_majorVersion;
		private int m_minorVersion;
		private int m_contentVersion;
		private string m_allianceName;
		private int m_replayShardId;
		private LogicLong m_replayId;
		private bool m_value124;
		private readonly AvatarStreamEntryType m_streamEntryType;

		public BattleReportStreamEntry(AvatarStreamEntryType streamEntryType)
		{
			m_streamEntryType = streamEntryType;
			m_allianceName = string.Empty;
			m_replayShardId = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_battleLogJSON = stream.ReadString(900000);
			m_revengeUsed = stream.ReadBoolean();
			m_value76 = stream.ReadInt();
			m_majorVersion = stream.ReadInt();
			m_minorVersion = stream.ReadInt();
			m_contentVersion = stream.ReadInt();
			m_allianceName = stream.ReadStringReference(900000);

			if (stream.ReadBoolean())
			{
				m_replayShardId = stream.ReadInt();
				m_replayId = stream.ReadLong();
			}

			m_value124 = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteString(m_battleLogJSON);
			encoder.WriteBoolean(m_revengeUsed);
			encoder.WriteInt(m_value76);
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

			encoder.WriteBoolean(m_value124);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_battleLogJSON = null;
			m_replayJSON = null;
			m_revengeUsed = false;
			m_value76 = 0;
			m_majorVersion = 0;
			m_minorVersion = 0;
			m_contentVersion = 0;
			m_allianceName = string.Empty;
			m_replayShardId = -1;
			m_replayId = null;
			m_value124 = false;
		}

		public string GetBattleLogJSON()
		{
			return m_battleLogJSON;
		}

		public void SetBattleLogJSON(string value)
		{
			m_battleLogJSON = value;
		}

		public string GetReplayJSON()
		{
			return m_replayJSON;
		}

		public bool IsRevengeUsed()
		{
			return m_revengeUsed;
		}

		public void SetRevengeUsed(bool value)
		{
			m_revengeUsed = value;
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

		public string GetAllianceName()
		{
			return m_allianceName;
		}

		public void SetAllianceName(string value)
		{
			m_allianceName = value;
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

				m_revengeUsed = battleReportEntry.m_revengeUsed;
				m_replayShardId = battleReportEntry.m_replayId != null ? battleReportEntry.m_replayShardId : -1;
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

			m_battleLogJSON = jsonObject.GetJSONString("battle_log").GetStringValue();
			m_majorVersion = jsonObject.GetJSONNumber("major_v").GetIntValue();
			m_minorVersion = jsonObject.GetJSONNumber("build_v").GetIntValue();
			m_contentVersion = jsonObject.GetJSONNumber("content_v").GetIntValue();
			m_replayShardId = jsonObject.GetJSONNumber("replay_shard_id").GetIntValue();
			m_revengeUsed = jsonObject.GetJSONBoolean("revenge_used").IsTrue();
			m_allianceName = LogicJSONHelper.GetString(jsonObject, "alli_name", string.Empty, false);
			m_value76 = LogicJSONHelper.GetInt(jsonObject, "value76", 0);
			m_value124 = LogicJSONHelper.GetBool(jsonObject, "value124");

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
			jsonObject.Put("battle_log", new LogicJSONString(m_battleLogJSON));
			jsonObject.Put("major_v", new LogicJSONNumber(m_majorVersion));
			jsonObject.Put("build_v", new LogicJSONNumber(m_minorVersion));
			jsonObject.Put("content_v", new LogicJSONNumber(m_contentVersion));
			jsonObject.Put("replay_shard_id", new LogicJSONNumber(m_replayShardId));
			jsonObject.Put("revenge_used", new LogicJSONBoolean(m_revengeUsed));
			jsonObject.Put("alli_name", new LogicJSONString(m_allianceName));
			jsonObject.Put("value76", new LogicJSONNumber(m_value76));
			jsonObject.Put("value124", new LogicJSONBoolean(m_value124));

			if (m_replayId != null)
			{
				jsonObject.Put("replay_id_hi", new LogicJSONNumber(m_replayId.GetHigherInt()));
				jsonObject.Put("replay_id_lo", new LogicJSONNumber(m_replayId.GetLowerInt()));
			}
		}
	}
}