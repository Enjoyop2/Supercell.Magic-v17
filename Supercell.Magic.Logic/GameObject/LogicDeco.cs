namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicDeco : LogicGameObject
    {
        // The look of a decoration that has several.
        private int m_animationIndex;

        public LogicDeco(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
        {
            this.AddComponent(new LogicLayoutComponent(this));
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
            jsonObject.Put("ai", new LogicJSONNumber(this.m_animationIndex));
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            base.SaveToSnapshot(jsonObject, layoutId, saveState);
            jsonObject.Put("ai", new LogicJSONNumber(this.m_animationIndex));
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_animationIndex = LogicJSONHelper.GetInt(jsonObject, "ai", 0);
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            base.LoadFromSnapshot(jsonObject, loadState);
            this.m_animationIndex = LogicJSONHelper.GetInt(jsonObject, "ai", 0);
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
            // v17.360.13 LogicDeco::isPassable (0x100AF8D28)
            LogicDecoData data = this.GetDecoData();

            return data.IsFadedAndPassableInCombat() && this.m_level.IsInCombatState() || data.IsPassable();
        }

        public bool IsStoringAllowed()
        {
            // v17.360.13 LogicDeco::isStoringAllowed (0x100AF8F64)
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