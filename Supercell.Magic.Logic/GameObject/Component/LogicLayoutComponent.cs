namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicLayoutComponent : LogicComponent
    {
        private readonly LogicVector2[] m_layoutPosition;
        private readonly LogicVector2[] m_editModeLayoutPosition;
        private readonly int[] m_layoutStage;
        private readonly int[] m_editModeLayoutStage;

        public LogicLayoutComponent(LogicGameObject gameObject) : base(gameObject)
        {
            this.m_layoutPosition = new LogicVector2[LogicLevel.LAYOUT_COUNT];
            this.m_editModeLayoutPosition = new LogicVector2[LogicLevel.LAYOUT_COUNT];
            this.m_layoutStage = new int[LogicLevel.LAYOUT_COUNT];
            this.m_editModeLayoutStage = new int[LogicLevel.LAYOUT_COUNT];

            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                this.m_layoutPosition[i] = new LogicVector2(-1, -1);
                this.m_editModeLayoutPosition[i] = new LogicVector2(-1, -1);
            }
        }

        public override void Destruct()
        {
            base.Destruct();

            for (int i = 0; i < this.m_layoutPosition.Length; i++)
            {
                if (this.m_layoutPosition[i] != null)
                {
                    this.m_layoutPosition[i].Destruct();
                    this.m_layoutPosition[i] = null;
                }
            }

            for (int i = 0; i < this.m_editModeLayoutPosition.Length; i++)
            {
                if (this.m_editModeLayoutPosition[i] != null)
                {
                    this.m_editModeLayoutPosition[i].Destruct();
                    this.m_editModeLayoutPosition[i] = null;
                }
            }
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.LAYOUT;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            LogicLevel level = this.m_parent.GetLevel();

            int villageType = this.m_parent.GetVillageType();
            int activeLayout = level.GetActiveLayout(villageType);

            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                if (i == activeLayout)
                {
                    this.m_layoutPosition[i].Set(this.m_parent.GetTileX(), this.m_parent.GetTileY());
                    this.m_layoutStage[i] = this.m_parent.GetStage();
                }
                else
                {
                    this.LoadPos(jsonObject, i, false, this.m_layoutPosition[i], ref this.m_layoutStage[i]);
                }
            }

            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                if (level.GetLayoutState(i, villageType) == 1)
                {
                    this.LoadPos(jsonObject, i, true, this.m_editModeLayoutPosition[i], ref this.m_editModeLayoutStage[i]);
                }
            }
        }

        /// <summary>v17 writes one [x, y] or [x, y, stage] array under the x name; older homes have separate x and y numbers.</summary>
        private bool LoadPos(LogicJSONObject jsonObject, int layoutId, bool draft, LogicVector2 position, ref int stage)
        {
            LogicJSONNode node = jsonObject.Get(this.GetLayoutVariableNameX(layoutId, draft));

            if (node == null)
            {
                return false;
            }

            LogicJSONNumber xNumber;
            LogicJSONNumber yNumber;
            LogicJSONNumber stageNumber = null;

            if (node.GetJSONNodeType() == LogicJSONNodeType.ARRAY)
            {
                LogicJSONArray array = (LogicJSONArray) node;

                if (array.Size() < 2)
                {
                    return false;
                }

                xNumber = array.GetJSONNumber(0);
                yNumber = array.GetJSONNumber(1);

                if (array.Size() > 2)
                {
                    stageNumber = array.GetJSONNumber(2);
                }
            }
            else
            {
                xNumber = jsonObject.GetJSONNumber(this.GetLayoutVariableNameX(layoutId, draft));
                yNumber = jsonObject.GetJSONNumber(this.GetLayoutVariableNameY(layoutId, draft));
            }

            if (xNumber == null || yNumber == null)
            {
                return false;
            }

            position.Set(xNumber.GetIntValue(), yNumber.GetIntValue());
            stage = stageNumber != null ? stageNumber.GetIntValue() : 0;
            return true;
        }

        private void SavePos(LogicJSONObject jsonObject, int layoutId, bool draft, LogicVector2 position, int stage)
        {
            if (position.m_x != -1 && position.m_y != -1)
            {
                LogicJSONArray array = new LogicJSONArray(3);

                array.Add(new LogicJSONNumber(position.m_x));
                array.Add(new LogicJSONNumber(position.m_y));

                if (stage >= 1)
                {
                    array.Add(new LogicJSONNumber(stage));
                }

                jsonObject.Put(this.GetLayoutVariableNameX(layoutId, draft), array);
            }
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            LogicLevel level = this.m_parent.GetLevel();
            LogicGameMode gameMode = level.GetGameMode();

            if (gameMode.GetVisitType() == 1 ||
                gameMode.GetVisitType() == 4 ||
                gameMode.GetVisitType() == 5)
            {
                int idx = 7;

                if (gameMode.GetVisitType() != 4 || !level.GetArrangedWarBase())
                {
                    int warLayout = level.GetWarLayout();

                    if (warLayout < 0 || !level.IsWarBase())
                    {
                        idx = level.GetActiveLayout(0);
                    }
                    else
                    {
                        idx = warLayout;
                    }
                }

                LogicVector2 position = this.m_layoutPosition[idx];

                if (this.LoadPos(jsonObject, idx, false, position, ref this.m_layoutStage[idx]))
                {
                    this.m_parent.SetStage(this.m_layoutStage[idx]);
                    this.m_parent.SetInitialPosition(position.m_x << 9, position.m_y << 9);
                }
            }
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            LogicLevel level = this.m_parent.GetLevel();

            int activeLayout = level.GetActiveLayout(villageType);

            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                if (!level.IsLayoutLocked(i) && level.GetLayoutState(i, villageType) == 1)
                {
                    this.SavePos(jsonObject, i, true, this.m_editModeLayoutPosition[i], this.m_editModeLayoutStage[i]);
                }
            }

            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                if (i != activeLayout && !level.IsLayoutLocked(i))
                {
                    this.SavePos(jsonObject, i, false, this.m_layoutPosition[i], this.m_layoutStage[i]);
                }
            }
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            if (this.m_parent.GetLevel().IsWarBase() || !LogicLayoutComponent.IsWarLayout(layoutId))
            {
                LogicLayoutComponent.SavePosToSnapshot(jsonObject, this.m_layoutPosition[layoutId].m_x, this.m_layoutPosition[layoutId].m_y, this.m_layoutStage[layoutId]);
            }
            else
            {
                LogicLayoutComponent.SavePosToSnapshot(jsonObject, this.m_parent.GetTileX(), this.m_parent.GetTileY(), this.m_parent.GetStage());
            }
        }

        private static void SavePosToSnapshot(LogicJSONObject jsonObject, int x, int y, int stage)
        {
            jsonObject.Put("x", new LogicJSONNumber(x));
            jsonObject.Put("y", new LogicJSONNumber(y));

            if (stage >= 1)
            {
                jsonObject.Put("s", new LogicJSONNumber(stage));
            }
        }

        public static bool IsWarLayout(int layoutId)
        {
            return layoutId == 1 || layoutId == 4 || layoutId == 5 || layoutId >= 8 && layoutId <= 11;
        }

        public LogicVector2 GetPositionLayout(int idx)
        {
            return this.m_layoutPosition[idx];
        }

        public LogicVector2 GetEditModePositionLayout(int idx)
        {
            return this.m_editModeLayoutPosition[idx];
        }

        public int GetStageLayout(int idx)
        {
            return this.m_layoutStage[idx];
        }

        public int GetEditModeStageLayout(int idx)
        {
            return this.m_editModeLayoutStage[idx];
        }

        public string GetLayoutVariableNameX(int idx, bool draft)
        {
            if (idx < 0 || idx >= LogicLevel.LAYOUT_COUNT)
            {
                Debugger.Error("Layout index out of bounds");
            }

            switch (idx)
            {
                case 1: return draft ? "e1x" : "l1x";
                case int layoutId when layoutId >= 2 && layoutId < LogicLevel.LAYOUT_COUNT: return (draft ? "e" : "l") + layoutId + "x";
                default: return draft ? "emx" : "lmx";
            }
        }

        public string GetLayoutVariableNameY(int idx, bool draft)
        {
            if (idx < 0 || idx >= LogicLevel.LAYOUT_COUNT)
            {
                Debugger.Error("Layout index out of bounds");
            }

            switch (idx)
            {
                case 1: return draft ? "e1y" : "l1y";
                case int layoutId when layoutId >= 2 && layoutId < LogicLevel.LAYOUT_COUNT: return (draft ? "e" : "l") + layoutId + "y";
                default: return draft ? "emy" : "lmy";
            }
        }

        public string GetLayoutVariableNameTrapDirection(int idx, bool draft)
        {
            if (idx < 0 || idx >= LogicLevel.LAYOUT_COUNT)
            {
                Debugger.Error("Layout index out of bounds");
            }

            switch (idx)
            {
                case 1: return draft ? "trapd_draft_war" : "trapd_war";
                case int layoutId when layoutId >= 2 && layoutId < LogicLevel.LAYOUT_COUNT: return (draft ? "trapd_d" : "trapd") + layoutId;
                default: return draft ? "trapd_draft" : "trapd";
            }
        }

        public string GetLayoutVariableNameAirMode(int idx, bool draft)
        {
            if (idx < 0 || idx >= LogicLevel.LAYOUT_COUNT)
            {
                Debugger.Error("Layout index out of bounds");
            }

            switch (idx)
            {
                case 1: return draft ? "air_mode_draft_war" : "air_mode_war";
                case int layoutId when layoutId >= 2 && layoutId < LogicLevel.LAYOUT_COUNT: return (draft ? "air_mode_d" : "air_mode") + layoutId;
                default: return draft ? "air_mode_draft" : "air_mode";
            }
        }

        public string GetHeroVariableName(int idx, bool draft)
        {
            if (idx < 0 || idx >= LogicLevel.LAYOUT_COUNT)
            {
                Debugger.Error("Layout index out of bounds");
            }

            return (draft ? "m_defendingHeroDraft_" : "m_defendingHero_") + idx;
        }

        public void SetPositionLayout(int idx, int x, int y, int stage)
        {
            this.m_layoutPosition[idx].Set(x, y);
            this.m_layoutStage[idx] = stage;
        }

        public void SetEditModePositionLayout(int idx, int x, int y, int stage)
        {
            this.m_editModeLayoutPosition[idx].Set(x, y);
            this.m_editModeLayoutStage[idx] = stage;
        }

        public static string GetGateVariableName(int idx, bool draft)
        {
            // v17.360.13 LogicLayoutComponent::getGateVariableName (0x100B65D18)
            switch (idx)
            {
                case 1: return draft ? "gate_draft_war" : "gate_war";
                case int layoutId when layoutId >= 2 && layoutId < LogicLevel.LAYOUT_COUNT: return (draft ? "gate_d" : "gate") + layoutId;
                default: return draft ? "gate_draft" : "gate";
            }
        }
    }
}