namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;

    public class LogicWorkerConf
    {
        private readonly LogicAnimationData m_animation;
        private readonly string m_exportName;
        private readonly string m_icon;
        private readonly bool m_dontModifyDataIcons;
        private readonly bool m_dontModifyBattleHut;
        private readonly bool m_limitToLvl1;

        public LogicWorkerConf(LogicAnimationData animation, string exportName, string icon, bool dontModifyDataIcons, bool dontModifyBattleHut, bool limitToLvl1)
        {
            this.m_animation = animation;
            this.m_exportName = exportName;
            this.m_icon = icon;
            this.m_dontModifyDataIcons = dontModifyDataIcons;
            this.m_dontModifyBattleHut = dontModifyBattleHut;
            this.m_limitToLvl1 = limitToLvl1;
        }

        public LogicAnimationData GetAnimation() => this.m_animation;
        public string GetExportName() => this.m_exportName;
        public string GetIcon() => this.m_icon;
        public bool GetDontModifyDataIcons() => this.m_dontModifyDataIcons;
        public bool GetDontModifyBattleHut() => this.m_dontModifyBattleHut;
        public bool IsLimitedToLevelOne() => this.m_limitToLvl1;
    }
}
