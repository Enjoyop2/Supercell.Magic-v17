namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicHeroFlag: where a hero stands when it defends the village.</summary>
    public class LogicHeroFlag : LogicGameObject
    {
        private readonly LogicHeroData[] m_defendingHero;
        private readonly LogicHeroData[] m_defendingHeroDraft;
        private LogicArrayList<LogicVector2> m_patrolPath;

        public LogicHeroFlag(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
        {
            this.AddComponent(new LogicLayoutComponent(this));

            this.m_defendingHero = new LogicHeroData[LogicLevel.LAYOUT_COUNT];
            this.m_defendingHeroDraft = new LogicHeroData[LogicLevel.LAYOUT_COUNT];
        }

        public LogicHeroFlagData GetHeroFlagData()
        {
            return (LogicHeroFlagData) this.m_data;
        }

        /// <summary>The hero that defends in a layout, or in its draft.</summary>
        public LogicHeroData GetDefendingHero(int layout, bool draft)
        {
            return draft ? this.m_defendingHeroDraft[layout] : this.m_defendingHero[layout];
        }

        public void SetDefendingHero(LogicHeroData hero, int layout, bool draft)
        {
            (draft ? this.m_defendingHeroDraft : this.m_defendingHero)[layout] = hero;
            this.m_listener.RefreshState();
        }

        public LogicArrayList<LogicVector2> GetPatrolPath()
        {
            return this.m_patrolPath;
        }

        /// <summary>Takes over the hero that is already on the map, at the nearest point of the flag's path.</summary>
        public void RefreshPatrolPath()
        {
            LogicHeroData hero = this.GetDefendingHero(this.m_level.GetActiveLayout(this.m_villageType), false);
            LogicArrayList<LogicGameObject> characters = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);

            if (hero == null)
            {
                return;
            }

            this.m_patrolPath = LogicHeroBaseComponent.CreatePatrolPath(hero, this);

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = (LogicCharacter) characters[i];

                if (character.GetData() == hero)
                {
                    LogicMovementComponent movementComponent = character.GetMovementComponent();
                    LogicVector2 point = this.m_patrolPath[movementComponent.GetClosestPatrolPoint(character.GetX(), character.GetY(), this.m_patrolPath)];

                    movementComponent.SetBaseBuilding(this);
                    character.SetInitialPosition(point.m_x, point.m_y);
                    movementComponent.GetMovementSystem().ClearPath();
                    return;
                }
            }
        }

        /// <summary>A flag without a hero gets the first unlocked home hero that no other flag has in the layout.</summary>
        public void SetInitialHero(bool draft, int layout)
        {
            if (this.GetDefendingHero(layout, draft) != null)
            {
                return;
            }

            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.HERO);
            LogicArrayList<LogicGameObject> flags = this.m_level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.HERO_FLAG);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicHeroData hero = (LogicHeroData) table.GetItemAt(i);

                if (hero.GetVillageType() == 0 && this.m_level.GetPlayerAvatar().GetHeroState(hero) != 0)
                {
                    bool taken = false;

                    for (int j = 0; j < flags.Size(); j++)
                    {
                        taken |= ((LogicHeroFlag) flags[j]).GetDefendingHero(layout, draft) == hero;
                    }

                    if (!taken)
                    {
                        this.SetDefendingHero(hero, layout, draft);
                        return;
                    }
                }
            }
        }

        public override LogicGameObjectType GetGameObjectType()
        {
            return LogicGameObjectType.HERO_FLAG;
        }

        public override int GetWidthInTiles()
        {
            return this.GetHeroFlagData().GetWidth();
        }

        public override int GetHeightInTiles()
        {
            return this.GetHeroFlagData().GetHeight();
        }

        public override int PassableSubtilesAtEdge()
        {
            return this.GetHeroFlagData().GetPassableSubtilesAtEdge();
        }

        public override bool IsPassable()
        {
            return false;
        }

        public override bool IsUnbuildable()
        {
            return true;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            this.LoadCommon(jsonObject);
            base.Load(jsonObject);
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            this.LoadCommon(jsonObject);
            base.LoadFromSnapshot(jsonObject, loadState);
        }

        public override void LoadingFinished()
        {
            LogicHeroData hero = this.GetDefendingHero(this.m_level.GetActiveLayout(this.m_villageType), false);

            if (hero != null && this.m_level.IsInCombatState() && this.m_villageType == this.m_level.GetVillageType())
            {
                this.m_patrolPath = LogicHeroBaseComponent.CreatePatrolPath(hero, this);

                // The heroes of goblins have no state.
                if ((this.m_level.GetMatchType() == 2 || this.m_level.GetMatchType() == 3 && this.m_level.GetAllowDirectHeroControls() ||
                     this.m_level.GetHomeOwnerAvatar().GetHeroState(hero) == 3) && !this.m_level.GetValue1216())
                {
                    LogicHeroBaseComponent.AddDefendingHero(this.m_level, this.m_patrolPath, hero, this);
                }
            }

            base.LoadingFinished();
        }

        /// <summary>A draft without its own hero has the hero of the layout.</summary>
        private void LoadCommon(LogicJSONObject jsonObject)
        {
            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                this.m_defendingHero[i] = this.LoadHero(jsonObject, i, false);
                this.m_defendingHeroDraft[i] = this.LoadHero(jsonObject, i, true) ?? this.m_defendingHero[i];
            }
        }

        private LogicHeroData LoadHero(LogicJSONObject jsonObject, int layout, bool draft)
        {
            LogicJSONNumber number = jsonObject.GetJSONNumber(this.GetLayoutComponent().GetHeroVariableName(layout, draft));
            return number != null ? (LogicHeroData) LogicDataTables.GetDataById(number.GetIntValue(), LogicDataType.HERO) : null;
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            this.SaveHeroes(jsonObject, false);
            this.SaveHeroes(jsonObject, true);

            base.Save(jsonObject, villageType);
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            LogicHeroData hero = this.GetDefendingHero(layoutId, false);

            if (hero != null)
            {
                jsonObject.Put(this.GetLayoutComponent().GetHeroVariableName(0, false), new LogicJSONNumber(hero.GetGlobalID()));
            }

            base.SaveToSnapshot(jsonObject, layoutId, saveState);
        }

        private void SaveHeroes(LogicJSONObject jsonObject, bool draft)
        {
            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                LogicHeroData hero = this.GetDefendingHero(i, draft);

                if (hero != null && !this.m_level.IsLayoutLocked(i))
                {
                    jsonObject.Put(this.GetLayoutComponent().GetHeroVariableName(i, draft), new LogicJSONNumber(hero.GetGlobalID()));
                }
            }
        }
    }
}
