namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicCalendarEventEconomyValueOverride : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 67;

        private string m_overrideType = string.Empty;
        private readonly LogicArrayList<string> m_updateTargets = new LogicArrayList<string>();
        private readonly LogicArrayList<int> m_updatedValues = new LogicArrayList<int>();

        public override int GetCalendarEventType() => EVENT_TYPE;

        public override bool HasEventEntry() => false;

        public string GetOverrideType()
        {
            return this.m_overrideType;
        }

        public int GetOverrideCount()
        {
            return this.m_updateTargets.Size();
        }

        public string GetUpdateTarget(int idx)
        {
            return this.m_updateTargets[idx];
        }

        public int GetUpdatedValue(int idx)
        {
            return this.m_updatedValues[idx];
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_overrideType = LogicJSONHelper.GetString(jsonObject, "overrideType", string.Empty, false);
            this.m_updateTargets.Clear();
            this.m_updatedValues.Clear();

            LogicJSONArray overrides = jsonObject.GetJSONArray("overrides");

            for (int i = 0; overrides != null && i < overrides.Size(); i++)
            {
                if (overrides.Get(i) is LogicJSONObject entry)
                {
                    this.m_updateTargets.Add(LogicJSONHelper.GetString(entry, "updateTarget", string.Empty, false));
                    this.m_updatedValues.Add(LogicJSONHelper.GetInt(entry, "updatedValue", 0));
                }
            }

            for (int i = 0; i < this.m_updateTargets.Size(); i++)
            {
                string[] targets = LogicCalendarEventEconomyValueOverride.GetValidTargets(this.m_overrideType);

                if (targets == null)
                {
                    this.DoFieldAssert(this.m_overrideType.Length == 0, "overrideType", $"Unknown override type '{this.m_overrideType}'");
                    return;
                }

                this.DoFieldAssert(System.Array.IndexOf(targets, this.m_updateTargets[i]) != -1, "overrides", $"Invalid target '{this.m_updateTargets[i]}'");
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();
            jsonObject.Put("overrideType", new LogicJSONString(this.m_overrideType));

            LogicJSONArray overrides = new LogicJSONArray(this.m_updateTargets.Size());

            for (int i = 0; i < this.m_updateTargets.Size(); i++)
            {
                LogicJSONObject entry = new LogicJSONObject();
                entry.Put("updateTarget", new LogicJSONString(this.m_updateTargets[i]));
                entry.Put("updatedValue", new LogicJSONNumber(this.m_updatedValues[i]));
                overrides.Add(entry);
            }

            jsonObject.Put("overrides", overrides);

            return jsonObject;
        }

        private static string[] GetValidTargets(string overrideType)
        {
            switch (overrideType)
            {
                case "WorkerCost": return new[] { "2", "3", "4", "5" };
                case "SpeedUpDiamondCost": return new[] { "1_MIN", "1_HOUR", "24_HOURS", "1_WEEK" };
                case "ResourceDiamondCost": return new[] { "100", "1000", "10000", "100000", "1000000", "10000000" };
                case "DarkElixirDiamondCost": return new[] { "1", "10", "100", "1000", "10000", "100000" };
                case "OreDiamondCost": return new[] { "COMMON_ORE_1", "COMMON_ORE_10", "COMMON_ORE_100", "RARE_ORE", "EPIC_ORE" };
                default: return null;
            }
        }
    }
}
