using System;

using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class ChallengeStreamEntry : StreamEntry
	{
		private string m_message;
		private string m_value104;
		private int m_value120;
		private int m_liveViewers;
		private bool m_closed;
		private int m_validityInSeconds;
		private LogicData m_battleModifierData;
		private bool m_warLayout;
		private byte[] m_snapshotHomeJSON;
		private LogicLong m_liveReplayId;

		public ChallengeStreamEntry()
		{
			m_value104 = string.Empty;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_message = stream.ReadString(900000);
			m_value104 = stream.ReadStringReference(900000);
			m_value120 = stream.ReadVInt();
			m_liveViewers = stream.ReadVInt();
			m_closed = stream.ReadBoolean();
			m_validityInSeconds = stream.ReadVInt();

			if (!stream.IsAtEnd())
			{
				m_battleModifierData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER);
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteString(m_message);
			encoder.WriteStringReference(m_value104);
			encoder.WriteVInt(m_value120);
			encoder.WriteVInt(m_liveViewers);
			encoder.WriteBoolean(m_closed);
			encoder.WriteVInt(m_validityInSeconds);
			ByteStreamHelper.WriteDataReference(encoder, m_battleModifierData);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_message = null;
			m_value104 = string.Empty;
			m_value120 = 0;
			m_liveViewers = 0;
			m_closed = false;
			m_validityInSeconds = 0;
			m_battleModifierData = null;
			m_warLayout = false;
			m_snapshotHomeJSON = null;
			m_liveReplayId = null;
		}

		public string GetMessage()
		{
			return m_message;
		}

		public void SetMessage(string value)
		{
			m_message = value;
		}

		public int GetLiveViewers()
		{
			return m_liveViewers;
		}

		public void SetLiveViewers(int value)
		{
			m_liveViewers = value;
		}

		public bool GetClosed()
		{
			return m_closed;
		}

		public void SetClosed(bool value)
		{
			m_closed = value;
		}

		public int GetValidityInSeconds()
		{
			return m_validityInSeconds;
		}

		public void SetValidityInSeconds(int value)
		{
			m_validityInSeconds = value;
		}

		public LogicData GetBattleModifierData()
		{
			return m_battleModifierData;
		}

		public void SetBattleModifierData(LogicData value)
		{
			m_battleModifierData = value;
		}

		public bool IsWarLayout()
		{
			return m_warLayout;
		}

		public void SetWarLayout(bool value)
		{
			m_warLayout = value;
		}

		public byte[] GetSnapshotHomeJSON()
		{
			return m_snapshotHomeJSON;
		}

		public void SetSnapshotHomeJSON(byte[] value)
		{
			m_snapshotHomeJSON = value;
		}

		public LogicLong GetLiveReplayId()
		{
			return m_liveReplayId;
		}

		public void SetLiveReplayId(LogicLong value)
		{
			m_liveReplayId = value;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.CHALLENGE;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

			if (baseObject == null)
			{
				Debugger.Error("ChallengeStreamEntry::load base is NULL");
			}

			base.Load(baseObject);

			m_message = jsonObject.GetJSONString("message").GetStringValue();
			m_snapshotHomeJSON = Convert.FromBase64String(jsonObject.GetJSONString("snapshot_home").GetStringValue());
			m_warLayout = jsonObject.GetJSONBoolean("war_layout").IsTrue();
			m_battleModifierData = LogicJSONHelper.GetLogicData(jsonObject, "battle_modifier", null);
		}

		public override void Save(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = new LogicJSONObject();

			base.Save(baseObject);

			jsonObject.Put("base", baseObject);
			jsonObject.Put("message", new LogicJSONString(m_message));
			jsonObject.Put("snapshot_home", new LogicJSONString(Convert.ToBase64String(m_snapshotHomeJSON)));
			jsonObject.Put("war_layout", new LogicJSONBoolean(m_warLayout));

			if (m_battleModifierData != null)
			{
				jsonObject.Put("battle_modifier", new LogicJSONNumber(m_battleModifierData.GetGlobalID()));
			}
		}
	}
}