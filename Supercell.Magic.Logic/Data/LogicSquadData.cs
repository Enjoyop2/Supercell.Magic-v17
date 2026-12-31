namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Logic.Util;

    public class LogicSquadData : LogicData
    {
        protected LogicArrayList<LogicUnitSlot> m_members;

        public LogicSquadData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public override void CreateReferences()
        {
            base.CreateReferences();
            if (this.m_row.GetColumnIndexByName("Characters") < 0)
                return;

            string[] characters = this.GetValue("Characters", 0).Split(';', System.StringSplitOptions.RemoveEmptyEntries);
            string[] counts = this.GetValue("Counts", 0).Split(';');
            string[] distances = this.GetValue("Distances", 0).Split(';');
            if (characters.Length != counts.Length || characters.Length != distances.Length)
                Supercell.Magic.Titan.Debug.Debugger.Error($"Mismatched squad members in {this.GetName()}");

            this.m_members = new LogicArrayList<LogicUnitSlot>(characters.Length);
            for (int i = 0; i < characters.Length; i++)
            {
                LogicCharacterData character = LogicDataTables.GetCharacterByName(characters[i], this);
                this.m_members.Add(new LogicUnitSlot(character, int.Parse(distances[i]), int.Parse(counts[i])));
            }
        }

        public LogicArrayList<LogicUnitSlot> GetMembers() => this.m_members;
        public bool GetUseAvatarLevels() => this.GetBooleanValue("UseAvatarLevels", 0);
        public string GetSquadSpecialAbilities(int index) => this.GetClampedValue("SquadSpecialAbilities", index);
        public string GetSquadSpecialAbilitiesLevel(int index) => this.GetClampedValue("SquadSpecialAbilitiesLevel", index);
        public string GetMemberSpecialAbilities() => this.GetValue("MemberSpecialAbilities", 0);
        public string GetMemberSpecialAbilitiesLevel() => this.GetValue("MemberSpecialAbilitiesLevel", 0);
        public string GetSpawnPatterns() => this.GetValue("SpawnPatterns", 0);
        public string GetSpawnDelays() => this.GetValue("SpawnDelays", 0);
        public string GetFrontDirection() => this.GetValue("FrontDirection", 0);
        public string GetDeployEffect() => this.GetValue("DeployEffect", 0);
        public string GetMemberDeployEffects() => this.GetValue("MemberDeployEffects", 0);
    }
}
