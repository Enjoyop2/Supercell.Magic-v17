namespace Supercell.Magic.Logic.GameObject.Component
{
    using System;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicGuardianComponent : LogicComponent
    {
        private readonly LogicGuardianData[] m_guardians = new LogicGuardianData[LogicLevel.LAYOUT_COUNT];
        private readonly LogicGuardianData[] m_draftGuardians = new LogicGuardianData[LogicLevel.LAYOUT_COUNT];
        private readonly LogicArrayList<LogicCharacter> m_characters = new LogicArrayList<LogicCharacter>();
        private readonly LogicArrayList<bool> m_activated = new LogicArrayList<bool>();

        private LogicArrayList<LogicVector2> m_patrolPath;
        private int m_value68 = -1;
        private bool m_allActivated;
        private bool m_airTargets;
        private bool m_groundTargets;

        public LogicGuardianComponent(LogicBuilding parent) : base(parent)
        {
            LogicGuardianData guardian = GetDefaultGuardian();
            Array.Fill(this.m_guardians, guardian);
            Array.Fill(this.m_draftGuardians, guardian);
        }

        private static LogicGuardianData GetDefaultGuardian()
        {
            var table = LogicDataTables.GetTable(LogicDataType.GUARDIAN);
            for (int i = 0; i < table.GetItemCount(); i++)
                if (table.GetItemAt(i) is LogicGuardianData guardian && guardian.IsDefault())
                    return guardian;
            return null;
        }

        public override LogicComponentType GetComponentType() => LogicComponentType.GUARDIAN;

        public LogicGuardianData GetGuardian(int layout, bool draft) => (draft ? this.m_draftGuardians : this.m_guardians)[layout];

        public void SetGuardian(LogicGuardianData guardian, int layout, bool draft)
        {
            (draft ? this.m_draftGuardians : this.m_guardians)[layout] = guardian;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            var defaultGuardian = GetDefaultGuardian();
            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                this.m_guardians[i] = jsonObject.Get("m_currentGuardians_" + i) is LogicJSONNumber live
                    ? LogicDataTables.GetDataById(live.GetIntValue()) as LogicGuardianData : defaultGuardian;
                this.m_draftGuardians[i] = jsonObject.Get("m_currentGuardiansDraft_" + i) is LogicJSONNumber draft
                    ? LogicDataTables.GetDataById(draft.GetIntValue()) as LogicGuardianData : null;
            }
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false) => this.Load(jsonObject);

        public override void LoadingFinished()
        {
            var defaultGuardian = GetDefaultGuardian();
            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                if (this.m_guardians[i] == null || this.m_guardians[i].IsDeprecated())
                    this.m_guardians[i] = defaultGuardian;
                if (this.m_draftGuardians[i] == null || this.m_draftGuardians[i].IsDeprecated())
                    this.m_draftGuardians[i] = defaultGuardian;
            }

            this.AddGuardianCharacters();
        }

        public LogicArrayList<LogicVector2> GetPatrolPath() => this.m_patrolPath;

        public void RefreshPatrolPath()
        {
            LogicLevel level = this.m_parent.GetLevel();
            LogicGuardianData guardian = level.IsInCombatState() ? this.GetGuardian(level.GetLayoutIndex(), false) : null;

            this.m_patrolPath = guardian != null ? LogicHeroBaseComponent.CreatePatrolPath(guardian.GetPatrolRadius(), this.m_parent) : null;
        }

        private void AddGuardianCharacters()
        {
            LogicLevel level = this.m_parent.GetLevel();
            LogicGuardianData guardian = this.GetGuardian(level.GetLayoutIndex(), false);

            if (guardian == null || !level.IsInCombatState() || level.GetVillageType() != 0 || level.GetCapitalDistrict() != null)
            {
                return;
            }

            LogicGuardianManager guardianManager = level.GetGuardianManager();

            if (guardianManager.HasGuardian(guardian) && !guardianManager.IsUpgrading(guardian))
            {
                int upgLevel = guardianManager.GetUpgradeLevel(guardian);
                int totalAmount = 0;

                for (int i = 0; i < guardian.GetCharacterCount(upgLevel); i++)
                {
                    totalAmount += guardian.GetSpawnAmount(upgLevel, i);
                }

                for (int i = 0; i < guardian.GetCharacterCount(upgLevel); i++)
                {
                    LogicCharacterData data = guardian.GetCharacter(upgLevel, i);
                    int characterLevel = guardian.GetCharacterLevel(upgLevel, i);

                    for (int j = 0; j < guardian.GetSpawnAmount(upgLevel, i); j++)
                    {
                        int offsetX = 0;
                        int offsetY = 0;

                        if (totalAmount >= 2)
                        {
                            int angle = 360 * j / totalAmount;

                            offsetX = LogicMath.Cos(angle) >> 1;
                            offsetY = LogicMath.Sin(angle) >> 1;
                        }

                        LogicCharacter character = (LogicCharacter) LogicGameObjectFactory.CreateGameObject(data, level, data.GetVillageType(), level.GetCurrentStage());

                        character.RemoveComponent(LogicComponentType.MOVEMENT);
                        character.GetHitpointComponent().SetTeam(1);
                        character.SetUpgradeLevel(characterLevel);
                        character.SetInitialPosition(this.m_parent.GetMidX() + offsetX, this.m_parent.GetMidY() + offsetY);
                        character.GetCombatComponent().SetUntargettable(5400);

                        level.GetGameObjectManagerAt(level.GetVillageType()).AddGameObject(character, -1);

                        this.m_characters.Add(character);
                        this.m_activated.Add(false);
                    }

                    LogicAttackerItemData attackerData = data.GetAttackerItemData(characterLevel);

                    this.m_airTargets |= attackerData.GetTrackAirTargets(false);
                    this.m_groundTargets |= attackerData.GetTrackGroundTargets(false);
                }
            }

            this.m_patrolPath = LogicHeroBaseComponent.CreatePatrolPath(guardian.GetPatrolRadius(), this.m_parent);
        }

        public override void RemoveGameObjectReferences(LogicGameObject gameObject)
        {
            for (int i = 0; i < this.m_characters.Size(); i++)
            {
                if (this.m_characters[i] == gameObject)
                {
                    this.m_characters.Remove(i);
                    this.m_activated.Remove(i);
                    break;
                }
            }
        }

        public override void Tick()
        {
            LogicLevel level = this.m_parent.GetLevel();

            if (level.GetCapitalDistrict() != null || !level.IsInCombatState() || this.m_allActivated)
            {
                return;
            }

            int modulo = LogicDataTables.GetGlobals().GetGuardianTickModulo();

            if (modulo >= 1)
            {
                if (this.m_value68 == -1)
                {
                    if (this.m_parent.GetGlobalID() == 0)
                    {
                        return;
                    }

                    this.m_value68 = this.m_parent.GetGlobalID() % modulo;
                }

                this.m_value68 += 1;

                if (this.m_value68 % modulo != 0)
                {
                    return;
                }

                this.m_value68 = 0;
            }

            int angle = this.GetActivationAngle();

            if (angle == -1)
            {
                return;
            }

            bool allActivated = true;

            for (int i = 0; i < this.m_characters.Size(); i++)
            {
                if (this.m_activated[i])
                {
                    continue;
                }

                if (this.m_characters[i].IsFullyFrozen())
                {
                    allActivated = false;
                }
                else
                {
                    this.ActivateCharacter(this.m_characters[i], angle);
                    this.m_activated[i] = true;
                }
            }

            this.m_allActivated = allActivated;
        }

        // Angle of the closest attacker, -1 if the guardians keep waiting.
        private int GetActivationAngle()
        {
            LogicLevel level = this.m_parent.GetLevel();
            LogicGuardianData guardian = this.GetGuardian(level.GetLayoutIndex(), false);

            if (this.m_allActivated || this.m_characters.Size() == 0 || guardian == null)
            {
                return -1;
            }

            if (!this.m_parent.IsAlive())
            {
                return 0;
            }

            int x = this.m_parent.GetMidX();
            int y = this.m_parent.GetMidY();
            int radius = guardian.GetActivationRadius(level.GetGuardianManager().GetUpgradeLevel(guardian));
            int minDistance = radius * radius;

            LogicArrayList<LogicCharacter> characters = level.GetBattleGrid().GetCharactersInRadius(x, y, radius, 0);
            LogicCharacter closestCharacter = null;
            bool canTargetInvisibleEnemies = false;

            for (int i = 0; i < this.m_characters.Size(); i++)
            {
                canTargetInvisibleEnemies |= this.m_characters[i].GetSpecialAbilityComponent()?.CanTargetInvisibleEnemies() == true;
            }

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = characters[i];
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();
                LogicCombatComponent combatComponent = character.GetCombatComponent();

                if (hitpointComponent == null || !hitpointComponent.IsEnemy(this.m_parent) || !character.IsAlive() || character.HasMovementOverrideAbility() ||
                    character.IsInvisible() && !canTargetInvisibleEnemies ||
                    combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetDefenceUnitProductionBuilding() != null) ||
                    !(character.IsFlying() ? this.m_airTargets : this.m_groundTargets) && !character.GetCharacterData().GetTargetableByGroundAndAir())
                {
                    continue;
                }

                int distance = character.GetPosition().GetDistanceSquaredTo(x, y);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestCharacter = character;
                }
            }

            return closestCharacter != null ? LogicMath.GetAngle(closestCharacter.GetX() - x, closestCharacter.GetY() - y) : -1;
        }

        private void ActivateCharacter(LogicCharacter character, int angle)
        {
            if (character.GetMovementComponent() != null)
            {
                return;
            }

            LogicLevel level = this.m_parent.GetLevel();
            LogicCharacterData data = character.GetCharacterData();
            LogicGuardianData guardian = this.GetGuardian(level.GetLayoutIndex(), false);
            LogicCombatComponent combatComponent = character.GetCombatComponent();
            LogicMovementComponent movementComponent = new LogicMovementComponent(character, data.GetSpeed(), character.IsFlying(), data.IsUnderground(),
                                                                                  data.GetAvoidNoiseInAttackPositionSelection());

            movementComponent.SetBaseBuilding(this.m_parent);
            character.AddComponent(movementComponent);
            combatComponent.SetUntargettable(0);
            combatComponent.SetSearchRadius(data.GetMaxSearchRadiusForDefender() / 512);

            if (guardian.GetName() == "Builder")
            {
                combatComponent.SetDefenceUnitProductionBuilding(this.m_parent);
            }

            movementComponent.EnableJump(3600000);

            int upgLevel = level.GetGuardianManager().GetUpgradeLevel(guardian);
            int leapDistance = guardian.GetLeapDistance(upgLevel);

            LogicVector2 leap = new LogicVector2(LogicMath.Cos(angle) * leapDistance / 1024, LogicMath.Sin(angle) * leapDistance / 1024);

            movementComponent.GetMovementSystem().Leap(leap, guardian.GetLeapTimeMS(upgLevel));
            leap.Destruct();
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                jsonObject.Put("m_currentGuardians_" + i, this.m_parent.GetLevel().IsLayoutLocked(i) || this.m_guardians[i] == null
                    ? new LogicJSONNull() : new LogicJSONNumber(this.m_guardians[i].GetGlobalID()));
            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                jsonObject.Put("m_currentGuardiansDraft_" + i, this.m_parent.GetLevel().IsLayoutLocked(i) || this.m_draftGuardians[i] == null
                    ? new LogicJSONNull() : new LogicJSONNumber(this.m_draftGuardians[i].GetGlobalID()));
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            var guardian = this.m_guardians[layoutId];
            jsonObject.Put("m_currentGuardians_0", guardian == null ? new LogicJSONNull() : new LogicJSONNumber(guardian.GetGlobalID()));
        }
    }
}
