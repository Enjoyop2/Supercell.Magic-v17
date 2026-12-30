using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

using LogicCalendarEventNpcData = Supercell.Magic.Logic.Data.LogicNpcData.LogicCalendarEventNpcData;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCampaignChallengeData: one map of a challenge campaign. The map itself comes with the calendar.</summary>
	public class LogicCampaignChallengeData
	{
		private readonly LogicCalendarInlineFile m_challengeData;
		private readonly LogicCalendarInlineFile m_levelJSON;
		private readonly LogicCalendarInlineFile m_deploySteps;
		private readonly string m_leaderboardUrl;

		private LogicCalendarEventNpcData m_npcData;
		private readonly int m_index;
		private readonly int m_eventId;

		public LogicCampaignChallengeData(LogicJSONObject jsonObject, int index, int eventId)
		{
			m_challengeData = LogicCampaignChallengeData.LoadFile(jsonObject, "challengeData");
			m_levelJSON = LogicCampaignChallengeData.LoadFile(jsonObject, "levelJSON");
			m_leaderboardUrl = LogicJSONHelper.GetString(jsonObject, "leaderboardUrl", string.Empty, false);
			m_deploySteps = LogicCampaignChallengeData.LoadFile(jsonObject, "deploySteps");
			m_index = index;
			m_eventId = eventId;
		}

		private static LogicCalendarInlineFile LoadFile(LogicJSONObject jsonObject, string key)
		{
			LogicJSONObject fileObject = jsonObject.GetJSONObject(key);
			return fileObject != null ? new LogicCalendarInlineFile(fileObject) : null;
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			if (m_challengeData != null)
			{
				jsonObject.Put("challengeData", m_challengeData.Save());
			}

			if (m_levelJSON != null)
			{
				jsonObject.Put("levelJSON", m_levelJSON.Save());
			}

			if (m_leaderboardUrl.Length != 0)
			{
				jsonObject.Put("leaderboardUrl", new LogicJSONString(m_leaderboardUrl));
			}

			if (m_deploySteps != null)
			{
				jsonObject.Put("deploySteps", m_deploySteps.Save());
			}

			return jsonObject;
		}

		public LogicCalendarInlineFile GetChallengeData()
		{
			return m_challengeData;
		}

		public LogicCalendarInlineFile GetLevelJSON()
		{
			return m_levelJSON;
		}

		public int GetIndex()
		{
			return m_index;
		}

		public int GetEventId()
		{
			return m_eventId;
		}

		public LogicCalendarEventNpcData GetNpcData()
		{
			if (m_npcData == null)
				ParseNpcDataCSV();

			return m_npcData;
		}

		private void ParseNpcDataCSV()
		{
			m_npcData = GetNpcDataFromCsv(m_challengeData?.GetContent(), ParseDeployStepsCSV());
			if (m_npcData != null)
			{
				m_npcData.SetEventSlot(GetEventSlot());
				m_npcData.SetEventId(m_eventId);
			}
		}

		private LogicArrayList<LogicDeployStepData> ParseDeployStepsCSV()
		{
			string csv = m_deploySteps?.GetContent();
			if (string.IsNullOrEmpty(csv))
				return null;

			CSVTable rows = new CSVNode(csv.Replace("\r\n", "\n").Split('\n'), "deploySteps").GetTable();
			LogicDataTable table = new LogicDataTable(rows, LogicDataType.DEPLOY_STEP);
			var steps = new LogicArrayList<LogicDeployStepData>();
			for (int i = 0; i < rows.GetRowCount(); i++)
			{
				var step = new LogicDeployStepData(rows.GetRowAt(i), table);
				step.CreateReferences();
				step.CreateReferences2();
				steps.Add(step);
			}

			return steps;
		}

		public static LogicCalendarEventNpcData GetNpcDataFromCsv(string csv, LogicArrayList<LogicDeployStepData> steps = null)
		{
			if (string.IsNullOrEmpty(csv))
				return null;

			CSVTable rows = new CSVNode(csv.Replace("\r\n", "\n").Split('\n'), "challengeData").GetTable();
			if (rows.GetRowCount() < 1)
				return null;

			LogicCalendarEventNpcData data = new LogicCalendarEventNpcData(rows.GetRowAt(0), new LogicDataTable(rows, LogicDataType.NPC));
			if (steps != null)
				data.SetDeployStepDatas(steps);
			data.CreateReferences();
			data.CreateReferences2();
			return data;
		}

		/// <summary>The map in npcs.csv that keeps the stars of this one.</summary>
		public LogicNpcData GetEventSlot()
		{
			return LogicDataTables.GetNpcByName("CC_EventSlot_" + m_index, null);
		}
	}
}