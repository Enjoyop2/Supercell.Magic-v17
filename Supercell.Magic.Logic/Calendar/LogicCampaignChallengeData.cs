namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;
    using LogicCalendarEventNpcData = Supercell.Magic.Logic.Data.LogicNpcData.LogicCalendarEventNpcData;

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
            this.m_challengeData = LogicCampaignChallengeData.LoadFile(jsonObject, "challengeData");
            this.m_levelJSON = LogicCampaignChallengeData.LoadFile(jsonObject, "levelJSON");
            this.m_leaderboardUrl = LogicJSONHelper.GetString(jsonObject, "leaderboardUrl", string.Empty, false);
            this.m_deploySteps = LogicCampaignChallengeData.LoadFile(jsonObject, "deploySteps");
            this.m_index = index;
            this.m_eventId = eventId;
        }

        private static LogicCalendarInlineFile LoadFile(LogicJSONObject jsonObject, string key)
        {
            LogicJSONObject fileObject = jsonObject.GetJSONObject(key);
            return fileObject != null ? new LogicCalendarInlineFile(fileObject) : null;
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_challengeData != null)
            {
                jsonObject.Put("challengeData", this.m_challengeData.Save());
            }

            if (this.m_levelJSON != null)
            {
                jsonObject.Put("levelJSON", this.m_levelJSON.Save());
            }

            if (this.m_leaderboardUrl.Length != 0)
            {
                jsonObject.Put("leaderboardUrl", new LogicJSONString(this.m_leaderboardUrl));
            }

            if (this.m_deploySteps != null)
            {
                jsonObject.Put("deploySteps", this.m_deploySteps.Save());
            }

            return jsonObject;
        }

        public LogicCalendarInlineFile GetChallengeData()
        {
            return this.m_challengeData;
        }

        public LogicCalendarInlineFile GetLevelJSON()
        {
            return this.m_levelJSON;
        }

        public int GetIndex()
        {
            return this.m_index;
        }

        public int GetEventId()
        {
            return this.m_eventId;
        }

        public LogicCalendarEventNpcData GetNpcData()
        {
            if (this.m_npcData == null)
                this.ParseNpcDataCSV();

            return this.m_npcData;
        }

        private void ParseNpcDataCSV()
        {
            this.m_npcData = GetNpcDataFromCsv(this.m_challengeData?.GetContent(), this.ParseDeployStepsCSV());
            if (this.m_npcData != null)
            {
                this.m_npcData.SetEventSlot(this.GetEventSlot());
                this.m_npcData.SetEventId(this.m_eventId);
            }
        }

        private LogicArrayList<LogicDeployStepData> ParseDeployStepsCSV()
        {
            string csv = this.m_deploySteps?.GetContent();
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
            return LogicDataTables.GetNpcByName("CC_EventSlot_" + this.m_index, null);
        }
    }
}
