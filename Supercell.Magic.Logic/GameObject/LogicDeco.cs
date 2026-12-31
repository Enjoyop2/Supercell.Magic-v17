namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicDeco : LogicGameObject
    {
        private int m_animationIndex;
        private bool m_miniLeveled;
        private bool m_buildingMode;

        public LogicDeco(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
        {
            this.AddComponent(new LogicLayoutComponent(this));
            this.m_level.GetOfferManager().RefreshStatus();
        }

        public void OnDecoPlaced()
        {
            this.m_level.GetOfferManager().RefreshStatus();
        }

        public LogicDecoData GetDecoData()
        {
            return (LogicDecoData) this.m_data;
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            base.Save(jsonObject, villageType);
            this.SaveDecoration(jsonObject);
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            base.SaveToSnapshot(jsonObject, layoutId, saveState);
            this.SaveDecoration(jsonObject);
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.LoadDecoration(jsonObject);
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            base.LoadFromSnapshot(jsonObject, loadState);
            this.LoadDecoration(jsonObject);
        }

        private void SaveDecoration(LogicJSONObject jsonObject)
        {
            jsonObject.Put("ai", new LogicJSONNumber(this.m_animationIndex));
            jsonObject.Put("miniLeveled", new LogicJSONBoolean(this.m_miniLeveled));
            jsonObject.Put("ed", new LogicJSONBoolean(this.m_buildingMode));
        }

        private void LoadDecoration(LogicJSONObject jsonObject)
        {
            this.m_animationIndex = LogicJSONHelper.GetInt(jsonObject, "ai", 0);
            this.m_miniLeveled = LogicJSONHelper.GetBool(jsonObject, "miniLeveled");
            this.m_buildingMode = LogicJSONHelper.GetBool(jsonObject, "ed");
        }

        public override LogicGameObjectType GetGameObjectType()
        {
            return LogicGameObjectType.DECO;
        }

        public override int GetWidthInTiles()
        {
            return this.GetDecoData().GetWidth();
        }

        public override int GetHeightInTiles()
        {
            return this.GetDecoData().GetHeight();
        }

        public override int PassableSubtilesAtEdge()
        {
            return this.GetDecoData().GetPassableSubtilesAtEdge();
        }

        public override bool IsPassable()
        {
            LogicDecoData data = this.GetDecoData();

            return data.IsFadedAndPassableInCombat() && this.m_level.IsInCombatState() || data.IsPassable();
        }

        public bool IsMiniLeveled()
        {
            return this.m_miniLeveled;
        }

        public bool CanActivateMiniLevel()
        {
            return this.m_level.IsMiniLevelUnlocked() && this.m_villageType == 0 && !this.IsCapitalObject() && !this.m_miniLeveled;
        }

        public void ActivateMiniLevel()
        {
            this.m_miniLeveled = true;
        }

        public void ToggleBuildingMode()
        {
            this.m_buildingMode = !this.m_buildingMode;
        }

        public bool IsStoringAllowed()
        {
            return !this.IsCapitalObject();
        }

        public void SetSelectedAnimIndex(int index)
        {
            this.m_animationIndex = index;
        }

        public int GetSelectedAnimIndex()
        {
            return this.m_animationIndex;
        }
    }
}