namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicHeroFlag : LogicGameObject
    {
        internal const int DEFENSE_LAYOUT_COUNT = 14;

        private readonly LogicHeroData[] m_defendingHero;
        private readonly LogicHeroData[] m_defendingHeroDraft;
        private readonly LogicResourceData[] m_lootResource;
        private readonly int[] m_lootAmount;
        private bool m_lootOnKill;
        private LogicArrayList<LogicVector2> m_patrolPath;

        public LogicHeroFlag(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
        {
            this.AddComponent(new LogicLayoutComponent(this));

            this.m_defendingHero = new LogicHeroData[DEFENSE_LAYOUT_COUNT];
            this.m_defendingHeroDraft = new LogicHeroData[DEFENSE_LAYOUT_COUNT];
            this.m_lootResource = new LogicResourceData[DEFENSE_LAYOUT_COUNT];
            this.m_lootAmount = new int[DEFENSE_LAYOUT_COUNT];
        }

        public static bool IsEnabled(LogicLevel level)
        {
            int matchType = level.GetMatchType();

            return matchType == 2 || matchType == 3 && level.GetAllowDirectHeroControls() ||
                   level.GetHomeOwnerAvatar() != null && level.GetHomeOwnerAvatar().GetTownHallLevel(0) > 5;
        }

        public LogicHeroFlagData GetHeroFlagData()
        {
            return (LogicHeroFlagData) this.m_data;
        }

        public LogicHeroData GetDefendingHero(int layout, bool draft)
        {
            if (!LogicHeroFlag.IsEnabled(this.m_level))
            {
                return null;
            }

            return draft ? this.m_defendingHeroDraft[layout] : this.m_defendingHero[layout];
        }

        public void SetDefendingHero(LogicHeroData hero, int layout, bool draft)
        {
            (draft ? this.m_defendingHeroDraft : this.m_defendingHero)[layout] = hero;
            this.m_listener.RefreshState();
        }

        public void SetLoot(LogicResourceData resource, int amount, bool lootOnKill, int layout)
        {
            this.m_lootResource[layout] = resource;
            this.m_lootAmount[layout] = amount;
            this.m_lootOnKill = lootOnKill;
        }

        public LogicResourceData GetLootResource(int layout)
        {
            return this.m_lootResource[layout];
        }

        public int GetLootAmount(int layout)
        {
            return this.m_lootAmount[layout];
        }

        public LogicArrayList<LogicVector2> GetPatrolPath()
        {
            return this.m_patrolPath;
        }

        public void RefreshPatrolPath(bool chooseStartPoint)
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

                    movementComponent.SetBaseBuilding(this);

                    if (chooseStartPoint)
                    {
                        LogicHeroBaseComponent.SetInitialPatrolPosition(this.m_level, this.m_patrolPath, character);
                    }
                    else
                    {
                        LogicVector2 point = this.m_patrolPath[movementComponent.GetClosestPatrolPoint(character.GetX(), character.GetY(), this.m_patrolPath)];
                        character.SetInitialPosition(point.m_x, point.m_y);
                    }

                    movementComponent.GetMovementSystem().ClearPath();
                    return;
                }
            }
        }

        public void SetInitialHero(bool draft, int layout)
        {
            if (!LogicHeroFlag.IsEnabled(this.m_level) || this.GetDefendingHero(layout, draft) != null)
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
            int layout = this.m_level.GetActiveLayout(this.m_villageType);
            LogicHeroData hero = this.GetDefendingHero(layout, false);

            if (hero != null && this.m_level.IsInCombatState() && this.m_villageType == this.m_level.GetVillageType())
            {
                this.m_patrolPath = LogicHeroBaseComponent.CreatePatrolPath(hero, this);

                if ((this.m_level.GetMatchType() == 2 || this.m_level.GetMatchType() == 3 && this.m_level.GetAllowDirectHeroControls() ||
                     this.m_level.GetHomeOwnerAvatar().GetHeroState(hero) == 3) && !this.m_level.IsBorrowedArmyAttack() &&
                    hero.GetVillageType() == this.m_level.GetVillageType())
                {
                    LogicCharacter character = LogicHeroBaseComponent.AddDefendingHero(this.m_level, this.m_patrolPath, hero, this);
                    character?.SetLoot(this.m_lootResource[layout], this.m_lootAmount[layout], this.m_lootOnKill);
                }
            }

            base.LoadingFinished();
        }

        private void LoadCommon(LogicJSONObject jsonObject)
        {
            for (int i = 0; i < DEFENSE_LAYOUT_COUNT; i++)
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
            LogicHeroData hero = this.m_defendingHero[layoutId];

            if (hero != null)
            {
                jsonObject.Put(this.GetLayoutComponent().GetHeroVariableName(0, false), new LogicJSONNumber(hero.GetGlobalID()));
            }

            base.SaveToSnapshot(jsonObject, layoutId, saveState);
        }

        private void SaveHeroes(LogicJSONObject jsonObject, bool draft)
        {
            for (int i = 0; i < DEFENSE_LAYOUT_COUNT; i++)
            {
                LogicHeroData hero = draft ? this.m_defendingHeroDraft[i] : this.m_defendingHero[i];

                if (hero != null && !this.m_level.IsLayoutLocked(i))
                {
                    jsonObject.Put(this.GetLayoutComponent().GetHeroVariableName(i, draft), new LogicJSONNumber(hero.GetGlobalID()));
                }
            }
        }
    }
}
