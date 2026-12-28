namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicTrap : LogicGameObject
    {
        private LogicTimer m_constructionTimer;

        private bool m_upgrading;
        private bool m_disarmed;

        private int m_upgLevel;
        private int m_numSpawns;
        private int m_fadeTime;
        private int m_spawnInitDelay;
        private int m_hitTime; // 132
        private int m_hitCount; // 136
        private int m_actionTime; // 128
        private int m_value452; // what the clan has paid for the next level of a Clan Capital trap
        private int m_value456; // the number of attacks on the district in which the trap went off

        private readonly bool[] m_useAirMode;
        private readonly bool[] m_draftUseAirMode;

        private readonly int[] m_direction;
        private readonly int[] m_draftDirection;

        public LogicTrap(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
        {
            this.m_fadeTime = -1;
            this.m_hitTime = -1;

            this.m_useAirMode = new bool[LogicLevel.LAYOUT_COUNT];
            this.m_draftUseAirMode = new bool[LogicLevel.LAYOUT_COUNT];
            this.m_direction = new int[LogicLevel.LAYOUT_COUNT];
            this.m_draftDirection = new int[LogicLevel.LAYOUT_COUNT];

            LogicTrapData trapData = (LogicTrapData) data;

            bool triggeredByInvisible = trapData.GetDamageRadius(0) > 0 || trapData.GetProjectile(0) != null || trapData.GetSpell() != null || trapData.GetEjectVictims();

            this.AddComponent(new LogicTriggerComponent(this, trapData.GetTriggerRadius(), trapData.GetAirTrigger(), trapData.GetGroundTrigger(), triggeredByInvisible,
                                                        trapData.GetMinTriggerHousingLimit()));
            this.AddComponent(new LogicLayoutComponent(this));

            this.m_numSpawns = trapData.GetNumSpawns(0);
            this.m_spawnInitDelay = trapData.GetSpawnInitialDelayMS() / 64;
        }

        public LogicTrapData GetTrapData()
        {
            return (LogicTrapData) this.m_data;
        }

        public override void Destruct()
        {
            base.Destruct();

            if (this.m_constructionTimer != null)
            {
                this.m_constructionTimer.Destruct();
                this.m_constructionTimer = null;
            }
        }

        public override void GetChecksum(ChecksumHelper checksum, bool includeGameObjects)
        {
            checksum.StartObject("LogicTrap");

            base.GetChecksum(checksum, includeGameObjects);

            if (this.m_constructionTimer != null)
            {
                checksum.WriteValue("remainingMS", this.m_constructionTimer.GetRemainingMS(this.m_level.GetLogicTime()));
            }

            checksum.EndObject();
        }

        public override bool ShouldDestruct()
        {
            if (this.GetTrapData().GetCapitalTriggerCount() <= 0 && this.m_fadeTime >= this.GetTrapData().GetFadeTimeMS())
            {
                LogicTownhallLevelData townhallLevelData = LogicDataTables.GetTownHallLevel(this.m_level.GetTownHallLevel(this.m_villageType));

                return this.GetGameObjectManager().GetGameObjectCountByData(this.m_data) > townhallLevelData.GetUnlockedTrapCount(this.GetTrapData());
            }

            return false;
        }

        public void FinishConstruction(bool ignoreState)
        {
            bool inHomeState = this.m_level.IsInHomeState();

            if (inHomeState || !LogicDataTables.GetGlobals().CompleteConstructionOnlyHome() && ignoreState)
            {
                LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();

                if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar())
                {
                    LogicTrapData data = this.GetTrapData();

                    if (this.m_constructionTimer != null)
                    {
                        this.m_constructionTimer.Destruct();
                        this.m_constructionTimer = null;
                    }

                    this.m_value452 = 0;

                    if (!this.IsCapitalObject())
                    {
                        this.m_level.GetWorkerManagerById(this.m_data.GetVillageType()).DeallocateWorker(this);
                    }

                    if (this.m_upgLevel != 0 || this.m_upgrading)
                    {
                        if (this.m_upgLevel >= data.GetUpgradeLevelCount() - 1)
                        {
                            Debugger.Warning("LogicTrap - Trying to upgrade to level that doesn't exist! - " + data.GetName());
                            this.m_upgLevel = data.GetUpgradeLevelCount() - 1;
                        }
                        else
                        {
                            this.m_upgLevel += 1;
                        }

                        this.m_numSpawns = data.GetNumSpawns(this.m_upgLevel);
                        this.m_level.UpgradeCompleted(data, this.m_upgLevel, false);
                    }

                    if (!this.IsCapitalObject())
                    {
                        this.XpGainHelper(LogicGamePlayUtil.TimeToExp(data.GetConstructionTime(this.m_upgLevel, this.m_level)), homeOwnerAvatar, ignoreState);
                    }

                    this.Repair();
                    this.m_upgrading = false;

                    if (this.m_listener != null)
                    {
                        this.m_listener.RefreshState();
                    }

                    if (inHomeState)
                    {
                        this.m_level.GetActionsTracker().RefreshStatus();
                        this.m_level.GetOfferManager().RefreshStatus();
                    }
                }
                else
                {
                    Debugger.Warning("LogicTrap::finishCostruction failed - Avatar is null or not client avatar");
                }
            }
        }

        public bool IsFadingOut()
        {
            return this.m_fadeTime > 0;
        }

        public bool IsDisarmed()
        {
            return this.m_disarmed;
        }

        public void Repair()
        {
            this.m_disarmed = false;
            this.m_fadeTime = 0;
            this.m_actionTime = 0;
            this.m_hitTime = -1;
            this.m_hitCount = 0;
        }

        public void Disarm()
        {
            this.m_disarmed = true;
            this.m_fadeTime = -1;
            this.m_actionTime = 0;
            this.m_hitTime = -1;
            this.m_hitCount = 0;
        }

        public void RepairTrap()
        {
            this.Repair();
        }

        public void DisarmTrap()
        {
            this.Disarm();
        }

        public void SetUpgradeLevel(int upgLevel)
        {
            LogicTrapData data = this.GetTrapData();

            this.m_upgLevel = LogicMath.Clamp(upgLevel, 0, data.GetUpgradeLevelCount() - 1);
            this.m_numSpawns = data.GetNumSpawns(this.m_upgLevel);
        }

        public void SpawnCreatures(int count)
        {
            LogicTrapData data = this.GetTrapData();
            LogicCharacterData spawnData = this.m_useAirMode[this.m_level.GetActiveLayout(this.m_villageType)] ? data.GetSpawnedCharAir() : data.GetSpawnedCharGround();

            if (spawnData == null)
            {
                return;
            }

            LogicVector2 position = new LogicVector2();

            for (int i = 0; i < count; i++)
            {
                int angle = 59 * (i + 1) * this.m_numSpawns % 360 + 360 * i / data.GetNumSpawns(this.m_upgLevel);
                int distance = (i & 1) != 0 ? 256 : 384;
                int posX = this.GetMidX() + LogicMath.GetRotatedX(distance, 0, angle);
                int posY = this.GetMidY() + LogicMath.GetRotatedY(distance, 0, angle);

                if (spawnData.IsFlying())
                {
                    position.m_x = posX;
                    position.m_y = posY;
                }
                else if (!this.GetTileMap().GetNearestPassablePosition(posX, posY, position, 1536))
                {
                    continue;
                }

                LogicCharacter character = (LogicCharacter) LogicGameObjectFactory.CreateGameObject(spawnData, this.m_level, this.m_villageType, this.m_stage);

                character.GetHitpointComponent().SetTeam(1);
                character.GetMovementComponent().EnableJump(3600000);
                character.SetUpgradeLevel(data.GetSpawnLvl(this.m_upgLevel));
                character.SetInitialPosition(position.m_x, position.m_y);
                character.SetSpawnDelay(200);

                this.GetGameObjectManager().AddGameObject(character, -1);

                character.ActivateSpecialAbility(false, false);
            }

            position.Destruct();
        }

        public void CreateProjectile(LogicProjectileData data)
        {
            LogicTrapData trapData = this.GetTrapData();
            LogicArrayList<LogicCharacter> targets = new LogicArrayList<LogicCharacter>();
            LogicVector2 position = new LogicVector2();

            int count = 1;

            if (trapData.GetPenetratingProjectile() && trapData.GetDirectionCount() >= 1)
            {
                int direction = this.GetTrapDirection(this.m_level.GetLayoutIndex(), false);

                position.m_x = this.GetThrowDirX(direction);
                position.m_y = this.GetThrowDirY(direction);
            }
            else
            {
                bool airAndGround = trapData.GetAirTrigger() && trapData.GetGroundTrigger();
                int maxDistanceSquared = trapData.GetMaxTargetRange() * trapData.GetMaxTargetRange();

                LogicArrayList<LogicGameObject> characters = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
                LogicArrayList<int> distances = new LogicArrayList<int>();

                for (int i = 0; i < characters.Size(); i++)
                {
                    LogicCharacter character = (LogicCharacter) characters[i];
                    LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();
                    LogicCombatComponent combatComponent = character.GetCombatComponent();

                    if (hitpointComponent == null || hitpointComponent.GetTeam() != 0 || !airAndGround && character.IsFlying() != trapData.GetAirTrigger() ||
                        !character.IsAlive() || character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0 ||
                        combatComponent == null || combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null)
                    {
                        continue;
                    }

                    if (trapData.IsSingleTarget() && character.GetCharacterData().GetHousingSpace() < trapData.GetMinTriggerHousingLimit() && !character.IsSiegeMachine())
                    {
                        continue;
                    }

                    position.m_x = character.GetX() - this.GetMidX();
                    position.m_y = character.GetY() - this.GetMidY();

                    int distanceSquared = position.GetLengthSquared();

                    if (distanceSquared <= maxDistanceSquared)
                    {
                        int idx = targets.Size();

                        while (idx > 0 && distances[idx - 1] > distanceSquared)
                        {
                            idx -= 1;
                        }

                        targets.Add(idx, character);
                        distances.Add(idx, distanceSquared);
                    }
                }

                count = LogicMath.Min(LogicMath.Max(trapData.GetMaxProjectileCount(this.m_upgLevel), 1), targets.Size());
            }

            for (int i = 0; i < count; i++)
            {
                LogicProjectile projectile = (LogicProjectile) LogicGameObjectFactory.CreateGameObject(data, this.m_level, this.m_villageType, this.m_stage);

                projectile.SetInitialPosition(this, this.GetMidX(), this.GetMidY());

                if (trapData.GetPenetratingProjectile())
                {
                    if (i < targets.Size())
                    {
                        position.m_x = targets[i].GetMidX() - this.GetMidX();
                        position.m_y = targets[i].GetMidY() - this.GetMidY();
                    }

                    position.Normalize(trapData.GetPenetratingExtraRange());

                    projectile.SetTargetPos(position.m_x + this.GetMidX(), position.m_y + this.GetMidY(), 0, 1, false);
                    projectile.SetPenetratingInfo(trapData.GetPenetratingRadius(), trapData.GetPenetratingExtraRange());
                    projectile.SetInitialPosition(this, this.GetMidX(), this.GetMidY());
                }
                else
                {
                    projectile.SetTarget(this.GetMidX(), this.GetMidY(), 0, targets[i], data.GetRandomHitPositionOnCharacters());
                    projectile.SetHitEffect(trapData.GetDamageEffect(), null);
                    projectile.SetDamageRadius(trapData.GetDamageRadius(this.m_upgLevel));
                    projectile.SetMyTeam(1);
                }

                projectile.SetPushback(trapData.GetPushback(), trapData.GetPushbackTime(), trapData.GetPushbackHousingLimit());
                projectile.SetDamage(trapData.GetDamage(this.m_upgLevel));

                this.GetGameObjectManager().AddGameObject(projectile, -1);
            }

            position.Destruct();
        }

        /// <summary>One small enough troop on the trap is enough to push everything around it.</summary>
        public void PushCharacters()
        {
            LogicTrapData data = this.GetTrapData();
            LogicArrayList<LogicComponent> components = this.GetComponentManager().GetComponents(LogicComponentType.MOVEMENT);

            int ejectHousingSpace = data.GetEjectHousingLimit(this.m_upgLevel);
            int radius = data.GetTriggerRadius();

            for (int i = 0; i < components.Size(); i++)
            {
                LogicGameObject parent = components[i].GetParent();

                if (parent.GetGameObjectType() != LogicGameObjectType.CHARACTER)
                {
                    continue;
                }

                LogicCharacter character = (LogicCharacter) parent;
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

                if (hitpointComponent == null || hitpointComponent.GetTeam() != 0 || character.GetCharacterData().GetHousingSpace() > ejectHousingSpace)
                {
                    continue;
                }

                int distanceX = character.GetX() - this.GetMidX();
                int distanceY = character.GetY() - this.GetMidY();

                if (LogicMath.Abs(distanceX) > radius || LogicMath.Abs(distanceY) > radius)
                {
                    continue;
                }

                LogicCombatComponent combatComponent = character.GetCombatComponent();

                if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null))
                {
                    continue;
                }

                if (distanceX * distanceX + distanceY * distanceY < (uint) (radius * radius))
                {
                    int direction = this.GetTrapDirection(this.m_level.GetLayoutIndex(), false);

                    this.m_level.AreaPushThroughAir(0, this.GetMidX(), this.GetMidY(), 600, data.GetPushbackTime(), data.GetPushbackHousingLimit(), 1, 1,
                                                    this.GetThrowDirX(direction), this.GetThrowDirY(direction), data.GetThrowDistance(), ejectHousingSpace);
                    return;
                }
            }
        }

        public void EjectCharacters()
        {
            LogicArrayList<LogicComponent> components = this.GetComponentManager().GetComponents(LogicComponentType.MOVEMENT);

            int ejectHousingSpace = this.GetTrapData().GetEjectHousingLimit(this.m_upgLevel);
            int radius = this.GetTrapData().GetTriggerRadius();

            for (int i = 0; i < components.Size(); i++)
            {
                LogicGameObject parent = components[i].GetParent();

                if (parent.GetGameObjectType() != LogicGameObjectType.CHARACTER)
                {
                    continue;
                }

                LogicCharacter character = (LogicCharacter) parent;
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

                if (hitpointComponent == null || hitpointComponent.GetTeam() != 0 || character.GetCharacterData().GetHousingSpace() > ejectHousingSpace || !character.IsAlive())
                {
                    continue;
                }

                int distanceX = character.GetX() - this.GetMidX();
                int distanceY = character.GetY() - this.GetMidY();

                if (LogicMath.Abs(distanceX) > radius || LogicMath.Abs(distanceY) > radius)
                {
                    continue;
                }

                LogicCombatComponent combatComponent = character.GetCombatComponent();

                if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null))
                {
                    continue;
                }

                if (distanceX * distanceX + distanceY * distanceY < (uint) (radius * radius))
                {
                    character.Eject(null);
                    ejectHousingSpace -= character.GetCharacterData().GetHousingSpace();
                }
            }
        }

        public LogicGameObject FindClosestTarget()
        {
            LogicTrapData data = this.GetTrapData();
            LogicArrayList<LogicGameObject> characters = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
            LogicVector2 position = new LogicVector2();
            LogicGameObject closestGameObject = null;

            int maxDistanceSquared = data.GetMaxTargetRange() * data.GetMaxTargetRange();
            int minDistanceSquared = 0;

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = (LogicCharacter) characters[i];
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

                if (hitpointComponent == null || hitpointComponent.GetTeam() != 0 || !character.IsAlive() || !(character.IsFlying() ? data.GetAirTrigger() : data.GetGroundTrigger()))
                {
                    continue;
                }

                if (character.GetCharacterData().GetHousingSpace() < data.GetMinTriggerHousingLimit() && !character.IsSiegeMachine() ||
                    character.IsInvisible() || character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0)
                {
                    continue;
                }

                LogicCombatComponent combatComponent = character.GetCombatComponent();

                if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null))
                {
                    continue;
                }

                position.m_x = character.GetX() - this.GetMidX();
                position.m_y = character.GetY() - this.GetMidY();

                int distanceSquared = position.GetLengthSquared();

                if (distanceSquared <= maxDistanceSquared && (minDistanceSquared == 0 || distanceSquared < minDistanceSquared))
                {
                    minDistanceSquared = distanceSquared;
                    closestGameObject = character;
                }
            }

            position.Destruct();

            return closestGameObject;
        }

        /// <summary>The explosion throws the troops away from its center: ground troops the further, the further away they already are.</summary>
        public void RadialThrow()
        {
            LogicTrapData data = this.GetTrapData();
            LogicArrayList<LogicComponent> components = this.GetComponentManager().GetComponents(LogicComponentType.MOVEMENT);
            LogicVector2 direction = new LogicVector2();

            int radius = data.GetDamageRadius(this.m_upgLevel);
            int throwDistance = (data.GetThrowDistance() << 9) / 100;

            for (int i = 0; i < components.Size(); i++)
            {
                LogicGameObject parent = components[i].GetParent();

                if (parent.GetGameObjectType() != LogicGameObjectType.CHARACTER)
                {
                    continue;
                }

                LogicCharacter character = (LogicCharacter) parent;
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();
                LogicCombatComponent combatComponent = character.GetCombatComponent();

                if (hitpointComponent == null || hitpointComponent.GetTeam() != 0 ||
                    combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null) ||
                    character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0 || !character.IsAlive() || character.IsSiegeMachine())
                {
                    continue;
                }

                int distanceX = character.GetX() - this.GetMidX();
                int distanceY = character.GetY() - this.GetMidY();
                int distanceSquared = distanceX * distanceX + distanceY * distanceY;

                if (LogicMath.Abs(distanceX) > radius || LogicMath.Abs(distanceY) > radius || distanceSquared >= (uint) (radius * radius))
                {
                    continue;
                }

                bool flying = character.IsFlying();
                int distancePercent = 100 * LogicMath.Sqrt(distanceSquared) / radius;
                int distance = flying ? throwDistance : distancePercent * throwDistance / 100;

                direction.m_x = distanceX;
                direction.m_y = distanceY;
                direction.Normalize(distance);

                LogicMovementSystem movementSystem = character.GetMovementComponent().GetMovementSystem();

                movementSystem.ManualPushBack(direction, flying ? distance : 5 * (100 - distancePercent) + 500, this.m_globalId, true, !flying);
                movementSystem.SetValue77(!flying);
            }

            direction.Destruct();
        }

        public override void FastForwardTime(int secs)
        {
            if (this.m_constructionTimer != null)
            {
                if (this.m_constructionTimer.GetEndTimestamp() == -1)
                {
                    int remainingTime = this.m_constructionTimer.GetRemainingSeconds(this.m_level.GetLogicTime());

                    if (remainingTime > secs)
                    {
                        base.FastForwardTime(secs);
                        this.m_constructionTimer.StartTimer(remainingTime - secs, this.m_level.GetLogicTime(), false, -1);
                    }
                    else
                    {
                        if (LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
                        {
                            base.FastForwardTime(secs);
                            this.m_constructionTimer.StartTimer(0, this.m_level.GetLogicTime(), false, -1);
                        }
                        else
                        {
                            base.FastForwardTime(remainingTime);
                            this.FinishConstruction(true);
                            base.FastForwardTime(secs - remainingTime);
                        }

                        return;
                    }
                }
                else
                {
                    this.m_constructionTimer.AdjustEndSubtick(this.m_level);

                    if (this.m_constructionTimer.GetRemainingSeconds(this.m_level.GetLogicTime()) == 0)
                    {
                        if (LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
                        {
                            base.FastForwardTime(secs);
                            this.m_constructionTimer.StartTimer(0, this.m_level.GetLogicTime(), false, -1);
                        }
                        else
                        {
                            base.FastForwardTime(0);
                            this.FinishConstruction(true);
                            base.FastForwardTime(secs);
                        }

                        return;
                    }

                    base.FastForwardTime(secs);
                }

                LogicGamePlayUtil.ApplyClockTowerBoostToTimerFastForward(this.m_constructionTimer, secs, this.m_level, this.m_data.GetVillageType());
                LogicGamePlayUtil.ApplyBuilderBoostToTimerFastForward(this.m_constructionTimer, secs, this.m_level, this.m_data.GetVillageType());
                LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimerFastForward(this.m_constructionTimer, secs, this.m_level, this.m_globalId, this.m_data.GetVillageType(), -1);
            }
            else
            {
                base.FastForwardTime(secs);
            }
        }

        public override bool IsPassable()
        {
            return true;
        }

        public override void Tick()
        {
            base.Tick();

            if (this.m_constructionTimer != null)
            {
                LogicGamePlayUtil.ApplyClockTowerBoostToTimer(this.m_constructionTimer, this.m_level, this.m_villageType);
                LogicGamePlayUtil.ApplyBuilderBoostToTimer(this.m_constructionTimer, this.m_level, this.m_villageType);
                LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimer(this.m_constructionTimer, this.m_level, this.m_globalId, this.m_villageType, -1);

                if (this.m_constructionTimer.GetRemainingSeconds(this.m_level.GetLogicTime()) <= 0)
                {
                    this.FinishConstruction(false);
                }
            }

            if (this.m_disarmed)
            {
                if (this.m_fadeTime >= 0)
                {
                    this.m_fadeTime = LogicMath.Min(this.m_fadeTime + 64, this.GetTrapData().GetFadeTimeMS());
                }
            }

            LogicTriggerComponent triggerComponent = this.GetTriggerComponent();

            if (triggerComponent.IsTriggered() && !this.m_disarmed && !this.m_upgrading)
            {
                LogicTrapData data = this.GetTrapData();

                if (this.m_numSpawns > 0)
                {
                    if (this.m_spawnInitDelay != 0)
                    {
                        this.m_spawnInitDelay -= 1;
                    }
                    else
                    {
                        this.SpawnCreatures(1);
                        this.m_numSpawns -= 1;
                        this.m_spawnInitDelay = this.GetTrapData().GetTimeBetweenSpawnsMS() / 64;
                    }
                }

                if (this.m_actionTime >= 0)
                {
                    this.m_actionTime += 64;
                }

                if (this.m_hitTime >= 0)
                {
                    this.m_hitTime += 64;
                }

                if (this.m_actionTime > data.GetActionFrame())
                {
                    this.m_hitTime = data.GetHitDelayMS();
                    this.m_actionTime = -1;
                }
                else if (this.m_hitTime > data.GetHitDelayMS())
                {
                    if (data.GetSpell() != null)
                    {
                        LogicSpell spell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(data.GetSpell(), this.m_level, this.m_villageType, this.m_stage);

                        spell.SetUpgradeLevel(this.m_upgLevel);
                        spell.SetInitialPosition(this.GetMidX(), this.GetMidY());
                        spell.SetTeam(1);

                        this.GetGameObjectManager().AddGameObject(spell, -1);
                    }
                    else if (data.GetProjectile(this.m_upgLevel) != null)
                    {
                        this.CreateProjectile(data.GetProjectile(this.m_upgLevel));
                    }
                    else if (data.GetDamageMod() != 0)
                    {
                        this.m_level.AreaBoost(this.GetMidX(), this.GetMidY(), data.GetDamageRadius(this.m_upgLevel), -data.GetSpeedMod(), -data.GetSpeedMod(),
                                               data.GetDamageMod(), 0, data.GetDurationMS(this.m_upgLevel) / 16, 0, false, false, 4, -1, null);
                    }
                    else if (data.GetEjectVictims())
                    {
                        if (data.GetThrowDistance() <= 0)
                        {
                            this.EjectCharacters();
                        }
                        else
                        {
                            this.PushCharacters();
                        }
                    }
                    else if (data.GetDamageRadius(this.m_upgLevel) != 0)
                    {
                        int targetType = 1;

                        if (data.GetAirTrigger() && data.GetGroundTrigger())
                        {
                            targetType = 2;
                        }
                        else if (this.HasAirMode() && this.IsAirMode(this.m_level.GetLayoutIndex(), false))
                        {
                            targetType = 0;
                        }

                        this.m_level.AreaDamage(0, this.GetMidX(), this.GetMidY(), data.GetDamageRadius(this.m_upgLevel), data.GetDamage(this.m_upgLevel),
                                                data.GetPreferredTarget(), data.GetPreferredTargetDamageMod(), data.GetDamageEffect(), 1, null, targetType, 0,
                                                data.GetPushback(), data.GetPushbackTime(), data.GetPushbackHousingLimit(), false, 100, 0, this, 100, 0, 0, 0, false);
                        this.m_listener.PlayEffect(data.GetDamageEffect());

                        if (data.GetThrowDistance() >= 1)
                        {
                            this.RadialThrow();
                        }
                    }
                    else
                    {
                        LogicGameObject target = this.FindClosestTarget();

                        if (target != null)
                        {
                            target.GetHitpointComponent().CauseDamage(data.GetDamage(this.m_upgLevel), this.m_globalId, this);

                            if (target.GetListener() != null)
                            {
                                target.GetListener().PlayEffect(data.GetDamageEffect());
                            }
                        }
                    }

                    this.m_hitTime = 0;
                    this.m_hitCount += 1;

                    if (this.m_hitCount >= data.GetHitCount() && this.m_numSpawns == 0)
                    {
                        this.m_fadeTime = 1;
                        this.m_hitTime = -1;
                        this.m_disarmed = true;
                        this.m_numSpawns = data.GetNumSpawns(this.m_upgLevel);
                        this.m_spawnInitDelay = data.GetSpawnInitialDelayMS() / 64;
                    }
                }
            }
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            if (this.m_upgLevel != 0 || this.m_constructionTimer == null || this.m_upgrading)
            {
                jsonObject.Put("lvl", new LogicJSONNumber(this.m_upgLevel));
            }
            else
            {
                jsonObject.Put("lvl", new LogicJSONNumber(-1));
            }

            if (this.m_constructionTimer != null)
            {
                jsonObject.Put("const_t", new LogicJSONNumber(this.m_constructionTimer.GetRemainingSeconds(this.m_level.GetLogicTime())));

                if (this.m_constructionTimer.GetEndTimestamp() != -1)
                {
                    jsonObject.Put("const_t_end", new LogicJSONNumber(this.m_constructionTimer.GetEndTimestamp()));
                }

                if (this.m_constructionTimer.GetFastForward() >= 1)
                {
                    jsonObject.Put("con_ff", new LogicJSONNumber(this.m_constructionTimer.GetFastForward()));
                }
            }

            if (this.m_value452 >= 1)
            {
                jsonObject.Put("ccc", new LogicJSONNumber(this.m_value452));
            }

            if (this.m_disarmed && this.m_data.GetVillageType() != -1 && this.m_data.GetVillageType() != 1)
            {
                jsonObject.Put("needs_repair", new LogicJSONBoolean(true));
            }

            LogicTrapData data = this.GetTrapData();

            if (data.HasAlternativeMode() || data.GetSpawnedCharAir() != null && data.GetSpawnedCharGround() != null)
            {
                LogicLayoutComponent layoutComponent = (LogicLayoutComponent) this.GetComponent(LogicComponentType.LAYOUT);

                if (layoutComponent != null)
                {
                    for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                    {
                        if (this.m_level.IsLayoutLocked(i))
                        {
                            continue;
                        }

                        jsonObject.Put(layoutComponent.GetLayoutVariableNameAirMode(i, false), new LogicJSONBoolean(this.m_useAirMode[i]));
                        jsonObject.Put(layoutComponent.GetLayoutVariableNameAirMode(i, true), new LogicJSONBoolean(this.m_draftUseAirMode[i]));
                    }
                }
            }

            if (data.GetDirectionCount() > 0)
            {
                LogicLayoutComponent layoutComponent = (LogicLayoutComponent) this.GetComponent(LogicComponentType.LAYOUT);

                if (layoutComponent != null)
                {
                    for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                    {
                        if (this.m_level.IsLayoutLocked(i))
                        {
                            continue;
                        }

                        jsonObject.Put(layoutComponent.GetLayoutVariableNameTrapDirection(i, false), new LogicJSONNumber(this.m_direction[i]));
                        jsonObject.Put(layoutComponent.GetLayoutVariableNameTrapDirection(i, true), new LogicJSONNumber(this.m_draftDirection[i]));
                    }
                }
            }

            base.Save(jsonObject, villageType);
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            if (this.m_upgLevel != 0 || this.m_constructionTimer == null || this.m_upgrading)
            {
                jsonObject.Put("lvl", new LogicJSONNumber(this.m_upgLevel));
            }
            else
            {
                jsonObject.Put("lvl", new LogicJSONNumber(-1));
            }

            if (this.m_villageType == 1 && this.m_constructionTimer != null)
            {
                jsonObject.Put("const_t", new LogicJSONNumber(this.m_constructionTimer.GetRemainingSeconds(this.m_level.GetLogicTime())));
            }

            LogicTrapData data = this.GetTrapData();

            if (data.HasAlternativeMode() || data.GetSpawnedCharAir() != null && data.GetSpawnedCharGround() != null)
            {
                LogicLayoutComponent layoutComponent = (LogicLayoutComponent) this.GetComponent(LogicComponentType.LAYOUT);

                if (layoutComponent != null)
                {
                    jsonObject.Put(layoutComponent.GetLayoutVariableNameAirMode(0, false), new LogicJSONBoolean(this.IsAirMode(layoutId, false)));
                }
            }

            if (data.GetDirectionCount() > 0)
            {
                LogicLayoutComponent layoutComponent = (LogicLayoutComponent) this.GetComponent(LogicComponentType.LAYOUT);

                if (layoutComponent != null)
                {
                    jsonObject.Put(layoutComponent.GetLayoutVariableNameTrapDirection(0, false), new LogicJSONNumber(this.GetTrapDirection(layoutId, false)));
                }
            }

            if (saveState)
            {
                // v17.360.13 LogicTrap::saveSnapShot (0x100B324B8)
                bool triggered = this.GetTriggerComponent().IsTriggered();
                int triggerCount = triggered ? this.m_value456 + 1 : this.m_value456;

                if (triggered && triggerCount >= data.GetCapitalTriggerCount())
                {
                    jsonObject.Put("triggered", new LogicJSONBoolean(true));
                }
                else if (triggerCount >= 1)
                {
                    jsonObject.Put("triggerc", new LogicJSONNumber(triggerCount));
                }
            }

            base.SaveToSnapshot(jsonObject, layoutId, saveState);
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            this.LoadUpgradeLevel(jsonObject);

            LogicTrapData data = this.GetTrapData();

            if (data.HasAlternativeMode() || data.GetSpawnedCharAir() != null && data.GetSpawnedCharGround() != null)
            {
                LogicLayoutComponent layoutComponent = (LogicLayoutComponent) this.GetComponent(LogicComponentType.LAYOUT);

                if (layoutComponent != null)
                {
                    for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                    {
                        LogicJSONBoolean airModeObject = jsonObject.GetJSONBoolean(layoutComponent.GetLayoutVariableNameAirMode(i, false));
                        this.m_useAirMode[i] = airModeObject != null && airModeObject.IsTrue();

                        LogicJSONBoolean draftAirModeObject = jsonObject.GetJSONBoolean(layoutComponent.GetLayoutVariableNameAirMode(i, true));
                        this.m_draftUseAirMode[i] = draftAirModeObject != null && draftAirModeObject.IsTrue();
                    }

                    LogicTriggerComponent triggerComponent = this.GetTriggerComponent();
                    bool airMode = this.m_useAirMode[this.m_level.GetLayoutIndex()];

                    triggerComponent.SetAirTrigger(airMode);
                    triggerComponent.SetGroundTrigger(!airMode);
                }
            }

            if (data.GetDirectionCount() > 0)
            {
                LogicLayoutComponent layoutComponent = (LogicLayoutComponent) this.GetComponent(LogicComponentType.LAYOUT);

                if (layoutComponent != null)
                {
                    for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                    {
                        LogicJSONNumber trapDistanceObject = jsonObject.GetJSONNumber(layoutComponent.GetLayoutVariableNameTrapDirection(i, false));

                        if (trapDistanceObject != null)
                        {
                            this.m_direction[i] = trapDistanceObject.GetIntValue();
                        }

                        LogicJSONNumber draftTrapDistanceObject = jsonObject.GetJSONNumber(layoutComponent.GetLayoutVariableNameTrapDirection(i, true));

                        if (draftTrapDistanceObject != null)
                        {
                            this.m_draftDirection[i] = draftTrapDistanceObject.GetIntValue();
                        }
                    }
                }
            }

            if (LogicDataTables.GetGlobals().UseSmartSpringTraps() && data.GetEjectHousingLimit(0) >= 1)
            {
                this.GetTriggerComponent().SetValue28(data.GetEjectHousingLimit(this.m_upgLevel));
            }

            this.m_level.GetWorkerManagerById(this.m_data.GetVillageType()).DeallocateWorker(this);

            if (this.m_constructionTimer != null)
            {
                this.m_constructionTimer.Destruct();
                this.m_constructionTimer = null;
            }

            this.m_upgrading = false;
            this.m_value452 = 0;

            LogicJSONNumber constTimeObject = jsonObject.GetJSONNumber("const_t");

            if (this.IsCapitalObject())
            {
                this.m_value452 = LogicJSONHelper.GetInt(jsonObject, "ccc", 0);
                this.m_upgrading = this.m_upgLevel >= 0 && this.m_value452 > 0;
            }
            else if (constTimeObject != null)
            {
                int constTime = constTimeObject.GetIntValue();

                if (!LogicDataTables.GetGlobals().ClampBuildingTimes())
                {
                    if (this.m_upgLevel < data.GetUpgradeLevelCount() - 1)
                    {
                        constTime = LogicMath.Min(constTime, data.GetConstructionTime(this.m_upgLevel + 1, this.m_level));
                    }
                }

                this.m_constructionTimer = new LogicTimer();
                this.m_constructionTimer.StartTimer(constTime, this.m_level.GetLogicTime(), false, -1);

                LogicJSONNumber constTimeEndObject = jsonObject.GetJSONNumber("const_t_end");

                if (constTimeEndObject != null)
                {
                    this.m_constructionTimer.SetEndTimestamp(constTimeEndObject.GetIntValue());
                }

                LogicJSONNumber conffObject = jsonObject.GetJSONNumber("con_ff");

                if (conffObject != null)
                {
                    this.m_constructionTimer.SetFastForward(conffObject.GetIntValue());
                }

                this.m_workerId = LogicJSONHelper.GetInt(jsonObject, "worker_id", 0);
                this.m_tempWorker = LogicJSONHelper.GetBool(jsonObject, "temp_worker");
                this.m_level.GetWorkerManagerById(this.m_data.GetVillageType()).AllocateWorker(this);
                this.m_upgrading = this.m_upgLevel != -1;
            }

            LogicJSONBoolean disarmed = jsonObject.GetJSONBoolean("needs_repair");
            this.m_disarmed = disarmed != null && disarmed.IsTrue();

            this.SetUpgradeLevel(this.m_upgLevel);
            base.Load(jsonObject);
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            if (this.m_data.GetVillageType() == 1)
            {
                this.Load(jsonObject);
                return;
            }

            LogicTrapData data = this.GetTrapData();

            this.LoadUpgradeLevel(jsonObject);

            if (data.HasAlternativeMode() || data.GetSpawnedCharAir() != null && data.GetSpawnedCharGround() != null)
            {
                LogicLayoutComponent layoutComponent = (LogicLayoutComponent) this.GetComponent(LogicComponentType.LAYOUT);

                if (layoutComponent != null)
                {
                    for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                    {
                        LogicJSONBoolean airModeObject = jsonObject.GetJSONBoolean(layoutComponent.GetLayoutVariableNameAirMode(i, false));
                        this.m_useAirMode[i] = airModeObject != null ? airModeObject.IsTrue() : i > 0 && this.m_useAirMode[0];
                    }
                }

                LogicTriggerComponent triggerComponent = this.GetTriggerComponent();

                bool airMode = this.m_useAirMode[this.m_level.GetWarLayout()];

                triggerComponent.SetAirTrigger(airMode);
                triggerComponent.SetGroundTrigger(!airMode);
            }

            if (data.GetDirectionCount() > 0)
            {
                LogicLayoutComponent layoutComponent = (LogicLayoutComponent) this.GetComponent(LogicComponentType.LAYOUT);

                if (layoutComponent != null)
                {
                    for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                    {
                        LogicJSONNumber trapDistanceObject = jsonObject.GetJSONNumber(layoutComponent.GetLayoutVariableNameTrapDirection(i, false));
                        this.m_direction[i] = trapDistanceObject != null ? trapDistanceObject.GetIntValue() : i > 0 ? this.m_direction[0] : 0;
                    }
                }
            }

            if (LogicDataTables.GetGlobals().UseSmartSpringTraps() && data.GetEjectHousingLimit(0) >= 1)
            {
                this.GetTriggerComponent().SetValue28(data.GetEjectHousingLimit(this.m_upgLevel));
            }

            this.m_level.GetWorkerManagerById(this.m_data.GetVillageType()).DeallocateWorker(this);

            if (this.m_constructionTimer != null)
            {
                this.m_constructionTimer.Destruct();
                this.m_constructionTimer = null;
            }

            this.m_upgrading = false;
            this.m_disarmed = false;
            this.m_value456 = 0;

            if (loadState)
            {
                // v17.360.13 LogicTrap::loadSnapShot (0x100B32C14)
                if (LogicJSONHelper.GetBool(jsonObject, "triggered"))
                {
                    this.m_disarmed = true;
                    this.GetTriggerComponent().SetTriggerToTrue();
                    this.m_value456 = data.GetCapitalTriggerCount();
                }
                else
                {
                    this.m_value456 = LogicJSONHelper.GetInt(jsonObject, "triggerc", 0);
                }
            }

            this.SetUpgradeLevel(this.m_upgLevel);
            base.LoadFromSnapshot(jsonObject, loadState);
        }

        public void LoadUpgradeLevel(LogicJSONObject jsonObject)
        {
            LogicJSONNumber lvlObject = jsonObject.GetJSONNumber("lvl");
            LogicTrapData data = this.GetTrapData();

            this.m_upgLevel = 0;

            if (lvlObject != null)
            {
                this.m_upgLevel = lvlObject.GetIntValue();
                int maxLvl = data.GetUpgradeLevelCount();

                if (this.m_upgLevel >= maxLvl)
                {
                    Debugger.Warning(string.Format("LogicTrap::load() - Loaded upgrade level {0} is over max! (max = {1}) id {2} data id {3}",
                                                   lvlObject.GetIntValue(),
                                                   maxLvl,
                                                   this.m_globalId,
                                                   data.GetGlobalID()));
                    this.m_upgLevel = maxLvl - 1;
                }
                else
                {
                    if (this.m_upgLevel < -1)
                    {
                        Debugger.Error("LogicTrap::load() - Loaded an illegal upgrade level!");
                    }
                }
            }
        }

        public override void LoadingFinished()
        {
            base.LoadingFinished();

            if (LogicDataTables.GetGlobals().ClampBuildingTimes())
            {
                if (this.IsCapitalObject())
                {
                    if (this.m_value452 >= 1 && this.m_value452 >= this.GetTotalCapitalConstructionCost())
                    {
                        this.FinishConstruction(false);
                    }
                }
                else if (this.m_constructionTimer != null)
                {
                    int remainingSecs = this.m_constructionTimer.GetRemainingSeconds(this.m_level.GetLogicTime());
                    int totalSecs = this.IsMaxUpgradeLevel() ? 0 : this.GetTrapData().GetConstructionTime(this.m_upgLevel + 1, this.m_level);

                    if (remainingSecs > totalSecs)
                    {
                        this.m_constructionTimer.StartTimer(totalSecs, this.m_level.GetLogicTime(), true,
                                                            this.m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
                    }
                }
            }

            if (this.m_listener != null)
            {
                this.m_listener.LoadedFromJSON();
            }
        }

        public override LogicGameObjectType GetGameObjectType()
        {
            return LogicGameObjectType.TRAP;
        }

        public override int GetWidthInTiles()
        {
            return this.GetTrapData().GetWidth();
        }

        public override int GetHeightInTiles()
        {
            return this.GetTrapData().GetHeight();
        }

        public int GetUpgradeLevel()
        {
            return this.m_upgLevel;
        }

        public bool IsConstructing()
        {
            return this.m_constructionTimer != null || this.m_value452 > 0;
        }

        public bool IsUpgrading()
        {
            return this.IsConstructing() && this.m_upgrading;
        }

        public LogicTimer GetConstructionTimer()
        {
            return this.m_constructionTimer;
        }

        public int GetRemainingConstructionTime()
        {
            if (this.m_constructionTimer != null)
            {
                return this.m_constructionTimer.GetRemainingSeconds(this.m_level.GetLogicTime());
            }

            return 0;
        }

        public int GetRemainingConstructionTimeMS()
        {
            if (this.m_constructionTimer != null)
            {
                return this.m_constructionTimer.GetRemainingMS(this.m_level.GetLogicTime());
            }

            return 0;
        }

        public void StartUpgrading()
        {
            if (this.m_constructionTimer != null)
            {
                this.m_constructionTimer.Destruct();
                this.m_constructionTimer = null;
            }

            LogicTrapData data = this.GetTrapData();

            this.m_upgrading = true;

            if (this.IsCapitalObject())
            {
                this.m_value452 = 0;
                return;
            }

            int buildTime = data.GetConstructionTime(this.m_upgLevel + 1, this.m_level);

            if (buildTime <= 0)
            {
                this.FinishConstruction(false);
            }
            else
            {
                this.m_level.GetWorkerManagerById(data.GetVillageType()).AllocateWorker(this);

                this.m_constructionTimer = new LogicTimer();
                this.m_constructionTimer.StartTimer(buildTime, this.m_level.GetLogicTime(), true, this.m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
            }

            this.m_level.GetActionsTracker().StartedUpgrade(this.m_data);
        }

        public void CancelConstruction()
        {
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();

            if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar())
            {
                if (this.IsConstructing())
                {
                    this.m_constructionTimer?.Destruct();
                    this.m_constructionTimer = null;
                    this.m_value452 = 0;

                    int upgLevel = this.m_upgLevel;

                    if (this.m_upgrading)
                    {
                        this.SetUpgradeLevel(this.m_upgLevel);
                        upgLevel += 1;
                    }

                    if (!this.IsCapitalObject())
                    {
                        LogicTrapData data = this.GetTrapData();
                        LogicResourceData buildResourceData = data.GetBuildResource();
                        int buildCost = data.GetBuildCost(upgLevel, this.m_level);
                        int refundedCount = LogicMath.Max(LogicDataTables.GetGlobals().GetBuildCancelMultiplier() * buildCost / 100, 0);

                        homeOwnerAvatar.CommodityCountChangeHelper(0, buildResourceData, refundedCount);

                        this.m_level.GetWorkerManagerById(this.m_data.GetVillageType()).DeallocateWorker(this);
                    }

                    if (upgLevel != 0)
                    {
                        if (this.m_listener != null)
                        {
                            this.m_listener.RefreshState();
                        }
                    }
                    else
                    {
                        this.GetGameObjectManager().RemoveGameObject(this);
                    }
                }
            }
        }

        public int GetRequiredTownHallLevelForUpgrade()
        {
            // v17.360.13 LogicTrap::getRequiredTownHallLevelForUpgrade (0x100B33B74)
            int nextLevel = LogicMath.Min(this.m_upgLevel + 1, this.GetTrapData().GetUpgradeLevelCount() - 1);

            if (this.IsCapitalObject() && this.m_level.GetValue1296().GetInstanceID() == 0)
            {
                return ((LogicCapitalTrapData) this.m_data).GetRequiredCapitalHallLevel(nextLevel);
            }

            return this.GetTrapData().GetRequiredTownHallLevel(nextLevel);
        }

        public bool CanUpgrade(bool canCallListener)
        {
            if (!this.IsConstructing() && !this.IsMaxUpgradeLevel())
            {
                if (this.m_level.GetTownHallLevel(this.m_villageType) >= this.GetRequiredTownHallLevelForUpgrade())
                {
                    return true;
                }

                if (canCallListener)
                {
                    this.m_level.GetGameListener().TownHallLevelTooLow(this.GetRequiredTownHallLevelForUpgrade());
                }
            }

            return false;
        }

        public bool IsMaxUpgradeLevel()
        {
            return this.m_upgLevel >= this.GetTrapData().GetUpgradeLevelCount() - 1;
        }

        public bool SpeedUpConstruction(int costType)
        {
            // v17.360.13 LogicTrap::speedUpConstruction
            if (!this.IsConstructing())
            {
                return false;
            }

            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(this.GetRemainingConstructionTime(), 0, this.m_villageType);

            if (costType == 1)
            {
                int boosterCost = LogicMath.Max(speedUpCost / LogicDataTables.GetGlobals().GetBoosterDiamondDivider(), 1);
                LogicBoosterData boosterData = LogicGamePlayUtil.GetSpeedupBoosterIfHasEnough(this.m_data, playerAvatar, boosterCost);

                if (boosterData == null)
                {
                    return false;
                }

                playerAvatar.CommodityCountChangeHelper(0, boosterData, -boosterCost);
            }
            else
            {
                if (!playerAvatar.HasEnoughDiamonds(speedUpCost, true, this.m_level))
                {
                    return false;
                }

                playerAvatar.UseDiamonds(speedUpCost);
                playerAvatar.GetChangeListener().DiamondPurchaseMade(4, this.m_data.GetGlobalID(), this.m_upgLevel + (this.m_upgrading ? 2 : 1), speedUpCost, this.m_level.GetVillageType());
            }

            this.FinishConstruction(false);
            return true;
        }

        /// <summary>What the clan pays for the next level.</summary>
        public int GetTotalCapitalConstructionCost()
        {
            return this.GetTrapData().GetBuildCost(this.m_upgLevel + 1, this.m_level);
        }

        public override bool HasOngoingCapitalUpgrade()
        {
            return this.m_value452 > 0;
        }

        public override bool CanHaveCapitalUpgrade()
        {
            return this.IsCapitalObject() && this.CanUpgrade(false);
        }

        public override AllianceCapitalUpgradeEntry GetCapitalUpgradeEntry()
        {
            // v17.360.13 LogicTrap::getCapitalUpgradeEntry (0x100B3444C)
            return this.m_value452 > 0 || this.CanHaveCapitalUpgrade() ?
                new AllianceCapitalUpgradeEntry(this, false, this.m_upgLevel, this.m_value452, this.GetTotalCapitalConstructionCost()) : null;
        }

        public override LogicGameObject ApplyCapitalUpgradeEntry(AllianceCapitalUpgradeEntry entry)
        {
            // v17.360.13 LogicTrap::applyCapitalUpgradeEntry (0x100B34504)
            if (entry.GetValue36() != this.m_upgLevel)
            {
                Debugger.Print("Level mismatch in LogicTrap::applyCapitalUpgradeEntry");
                return this;
            }

            if (!this.IsUpgrading())
            {
                this.StartUpgrading();
            }

            int previousProgress = this.m_value452;

            this.m_value452 = LogicMath.Min(entry.GetValue40(), this.GetTotalCapitalConstructionCost());

            if (this.m_value452 >= this.GetTotalCapitalConstructionCost())
            {
                this.FinishConstruction(false);
            }
            else if (previousProgress <= 0)
            {
                this.m_listener?.RefreshState();
            }

            return this;
        }

        public bool IsAirMode(int layout, bool draft)
        {
            if (layout >= LogicLevel.LAYOUT_COUNT)
            {
                return false;
            }

            return draft ? this.m_draftUseAirMode[layout] : this.m_useAirMode[layout];
        }

        public void ToggleAirMode(int layout, bool draft)
        {
            bool[] array = this.m_useAirMode;

            if (draft)
            {
                array = this.m_draftUseAirMode;
            }

            array[layout] ^= true;

            if (this.m_listener != null)
            {
                this.m_listener.RefreshState();
            }
        }

        public void ToggleTrapDirection(int layout, bool draft)
        {
            int[] array = draft ? this.m_draftDirection : this.m_direction;
            int direction = array[layout] + 1;

            array[layout] = direction < this.GetTrapData().GetDirectionCount() ? direction : 0;

            this.m_listener.RefreshState();
        }

        public void SetTrapDirection(int layout, bool draft, int direction)
        {
            int[] array = draft ? this.m_draftDirection : this.m_direction;

            array[layout] = direction;

            this.m_listener.RefreshState();
        }

        public int GetTrapDirection(int layout, bool draft)
        {
            if (layout >= LogicLevel.LAYOUT_COUNT)
            {
                return 0;
            }

            return draft ? this.m_draftDirection[layout] : this.m_direction[layout];
        }

        public int GetThrowDirX(int direction)
        {
            return direction == 0 ? 256 : direction == 2 ? -256 : 0;
        }

        public int GetThrowDirY(int direction)
        {
            return direction == 1 ? 256 : direction == 3 ? -256 : 0;
        }

        public int GetAngle(int direction)
        {
            return direction >= 1 && direction <= 3 ? 90 * direction : 0;
        }

        public void ToggleDirection(int layout, bool draft)
        {
            this.ToggleTrapDirection(layout, draft);
        }

        public void SetDirection(int layout, bool draft, int direction)
        {
            this.SetTrapDirection(layout, draft, direction);
        }

        public int GetDirection(int layout, bool draft)
        {
            return this.GetTrapDirection(layout, draft);
        }

        public bool HasAirMode()
        {
            LogicTrapData data = (LogicTrapData) this.m_data;

            if (data.GetSpawnedCharAir() == null || data.GetSpawnedCharGround() == null)
            {
                return data.HasAlternativeMode();
            }

            return true;
        }
    }
}
