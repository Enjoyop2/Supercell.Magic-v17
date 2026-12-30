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
		private bool
			b_closed,
			b_warLayout;

		private int
			i_value120,
			i_liveViewers,
			i_validityInSeconds;

		private string
			s_message,
			s_value104;

		private LogicData m_battleModifierData;
		private byte[] m_snapshotHomeJSON;
		private LogicLong m_liveReplayId;

		public ChallengeStreamEntry()
		{
			s_value104 = string.Empty;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			s_message = stream.ReadString(900000);
			s_value104 = stream.ReadStringReference(900000);
			i_value120 = stream.ReadVInt();
			i_liveViewers = stream.ReadVInt();
			b_closed = stream.ReadBoolean();
			i_validityInSeconds = stream.ReadVInt();

			if (!stream.IsAtEnd())
			{
				m_battleModifierData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER);
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteString(s_message);
			encoder.WriteStringReference(s_value104);
			encoder.WriteVInt(i_value120);
			encoder.WriteVInt(i_liveViewers);
			encoder.WriteBoolean(b_closed);
			encoder.WriteVInt(i_validityInSeconds);
			ByteStreamHelper.WriteDataReference(encoder, m_battleModifierData);
		}

		public override void Destruct()
		{
			base.Destruct();

			s_message = null;
			s_value104 = string.Empty;
			i_value120 = 0;
			i_liveViewers = 0;
			b_closed = false;
			i_validityInSeconds = 0;
			m_battleModifierData = null;
			b_warLayout = false;
			m_snapshotHomeJSON = null;
			m_liveReplayId = null;
		}

		public string GetMessage() =>
			s_message;

		public void SetMessage(string value)
		{
			s_message = value;
		}

		public int GetLiveViewers() =>
			i_liveViewers;

		public void SetLiveViewers(int value)
		{
			i_liveViewers = value;
		}

		public bool GetClosed() =>
			b_closed;

		public void SetClosed(bool value)
		{
			b_closed = value;
		}

		public int GetValidityInSeconds() =>
			i_validityInSeconds;

		public void SetValidityInSeconds(int value)
		{
			i_validityInSeconds = value;
		}

		public LogicData GetBattleModifierData() =>
			m_battleModifierData;

		public void SetBattleModifierData(LogicData value)
		{
			m_battleModifierData = value;
		}

		public bool IsWarLayout() =>
			b_warLayout;

		public void SetWarLayout(bool value)
		{
			b_warLayout = value;
		}

		public byte[] GetSnapshotHomeJSON() =>
			m_snapshotHomeJSON;

		public void SetSnapshotHomeJSON(byte[] value)
		{
			m_snapshotHomeJSON = value;
		}

		public LogicLong GetLiveReplayId() =>
			m_liveReplayId;

		public void SetLiveReplayId(LogicLong value)
		{
			m_liveReplayId = value;
		}

		public override StreamEntryType GetStreamEntryType() =>
			StreamEntryType.CHALLENGE;

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

			if (baseObject == null)
			{
				Debugger.Error("ChallengeStreamEntry::load base is NULL");
			}

			base.Load(baseObject);

			s_message = jsonObject.GetJSONString("message").GetStringValue();
			m_snapshotHomeJSON = Convert.FromBase64String(jsonObject.GetJSONString("snapshot_home").GetStringValue());
			b_warLayout = jsonObject.GetJSONBoolean("war_layout").IsTrue();
			m_battleModifierData = LogicJSONHelper.GetLogicData(jsonObject, "battle_modifier", null);
		}

		public override void Save(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = new LogicJSONObject();

			base.Save(baseObject);

			jsonObject.Put("base", baseObject);
			jsonObject.Put("message", new LogicJSONString(s_message));
			jsonObject.Put("snapshot_home", new LogicJSONString(Convert.ToBase64String(m_snapshotHomeJSON)));
			jsonObject.Put("war_layout", new LogicJSONBoolean(b_warLayout));

			if (m_battleModifierData != null)
			{
				jsonObject.Put("battle_modifier", new LogicJSONNumber(m_battleModifierData.GetGlobalID()));
			}
		}
	}
}