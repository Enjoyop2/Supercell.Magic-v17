namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    /// <summary>The troops that one troop of the Clan Capital brings.</summary>
    public class LogicCapitalSquadData : LogicData
    {
        private LogicArrayList<LogicUnitSlot> m_value136; // the level of a slot is the distance to the place of the squad

        public LogicCapitalSquadData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicCapitalSquadData.
        }

        /// <summary>v17.360.13 LogicCapitalSquadData::createReferences (0x1009EE168) and createReferencesCustom (0x1009EDD4C).</summary>
        public override void CreateReferences()
        {
            base.CreateReferences();

            int size = this.GetArraySize("Character");
            this.m_value136 = new LogicArrayList<LogicUnitSlot>(size);

            for (int i = 0; i < size; i++)
            {
                string name = this.GetValue("Character", i);
                int count = this.GetIntegerValue("Count", i);

                if (count >= 1 && name.Length != 0)
                {
                    LogicCapitalCharacterData character = LogicDataTables.GetCapitalCharacterByName(name, null);

                    if (character != null)
                    {
                        this.m_value136.Add(new LogicUnitSlot(character, this.GetIntegerValue("Distance", i), count));
                    }
                    else
                    {
                        Debugger.Error("capital_squads.csv - invalid capital character reference: " + name);
                    }
                }
            }
        }

        public LogicArrayList<LogicUnitSlot> GetValue136()
        {
            return this.m_value136;
        }
    }
}
