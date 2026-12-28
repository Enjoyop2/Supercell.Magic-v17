namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicPlaceHeroCommand : LogicCommand
    {
        private int m_x;
        private int m_y;

        private LogicHeroData m_data;

        public LogicPlaceHeroCommand()
        {
        }

        public LogicPlaceHeroCommand(LogicHeroData data, int x, int y)
        {
            this.m_data = data;
            this.m_x = x;
            this.m_y = y;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_y = stream.ReadVInt();
            this.m_data = (LogicHeroData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
            this.m_x = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_y);
            ByteStreamHelper.WriteDataReference(encoder, this.m_data);
            encoder.WriteVInt(this.m_x);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.PLACE_HERO;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_data = null;
        }

        public override int Execute(LogicLevel level)
        {
            if (!level.IsReadyForAttack())
            {
                return -1;
            }

            if (level.GetValue1296() != null)
            {
                return -11;
            }

            // Not in Game.i64: beside a small village it reads past the end of the temperature map.
            if (this.m_x < 0 || this.m_x >= level.GetWidth() || this.m_y < 0 || this.m_y >= level.GetHeight())
            {
                return -3;
            }

            LogicTileMap tileMap = level.GetTileMap(level.GetStage());

            if (tileMap.GetTile(this.m_x >> 9, this.m_y >> 9) == null)
            {
                return -3;
            }

            if (!tileMap.IsPassablePathFinder(this.m_x >> 8, this.m_y >> 8))
            {
                return -2;
            }

            if (!tileMap.IsValidAttackPos(this.m_x >> 9, this.m_y >> 9))
            {
                return -4;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (this.m_data == null || playerAvatar == null)
            {
                return -5;
            }

            if (level.GetVillageType() != this.m_data.GetVillageType())
            {
                return -23;
            }

            if (level.IsAttackerHeroPlaced(this.m_data))
            {
                return -6;
            }

            LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar());
            int upgLevel;
            int secondsToHeal;

            if (trainerAvatar != null)
            {
                LogicUnitSlot fixedArmySlot = trainerAvatar.GetFixedArmyUnitSlot(this.m_data);

                // The client crashes here with a hero that the trainer does not give.
                if (fixedArmySlot == null)
                {
                    return -7;
                }

                upgLevel = fixedArmySlot.GetLevel();
                secondsToHeal = 0;
                fixedArmySlot.SetCount(fixedArmySlot.GetCount() - 1);
            }
            else
            {
                upgLevel = playerAvatar.GetUnitUpgradeLevelWithBooster(this.m_data);
                secondsToHeal = playerAvatar.GetHeroRegenerationSecondsLeft(this.m_data, true);
            }

            LogicAvatar armyAvatar = trainerAvatar ?? (LogicAvatar) playerAvatar;
            int hitpoints = this.m_data.GetHeroHitpoints(secondsToHeal, upgLevel);

            for (int i = 0; i < this.m_data.GetItemSlotCount(); i++)
            {
                LogicCharacterItemData itemData = armyAvatar.GetEquippedCharacterItemInSlot(this.m_data, i);

                if (itemData != null)
                {
                    hitpoints += itemData.GetHitPoints(armyAvatar.GetBoostedCharacterItemUpgradeLevel(itemData));
                }
            }

            if (trainerAvatar == null && !playerAvatar.IsHeroAvailableForAttack(this.m_data))
            {
                return -7;
            }

            if (level.GetGameMode().IsInAttackPreparationMode())
            {
                level.GetGameMode().EndAttackPreparation();
            }

            LogicCharacter character = LogicPlaceHeroCommand.PlaceHero(playerAvatar, this.m_data, level, this.m_x, this.m_y, hitpoints, upgLevel, trainerAvatar, null,
                                                                       level.GetAllowDirectHeroControls() ? 1000000 : 0);
            level.SetAttackerHeroPlaced(this.m_data, character);

            if (level.GetAllowDirectHeroControls())
            {
                level.GetGameObjectManagerAt(character.GetVillageType()).SetValue848(character);
            }

            return 0;
        }

        /// <param name="slot">the slot of a Builder Base hero</param>
        /// <param name="movementOverrideTime">how long the player keeps control of the hero</param>
        public static LogicCharacter PlaceHero(LogicAvatar avatar, LogicHeroData data, LogicLevel level, int x, int y, int hitpoints, int upgLevel, LogicNpcAvatar trainerAvatar,
                                               LogicBuilderBaseUnitSlot slot, int movementOverrideTime)
        {
            LogicCharacter character = (LogicCharacter) LogicGameObjectFactory.CreateGameObject(data, level, level.GetVillageType(), level.GetStage());

            character.SetUpgradeLevel(upgLevel);
            character.GetHitpointComponent().SetHitpoints(hitpoints);
            character.SetInitialPosition(x, y);

            if (movementOverrideTime >= 1)
            {
                character.GetCombatComponent().SetValue1316(movementOverrideTime);
            }

            if (character.GetCharacterData().IsJumper())
            {
                character.GetMovementComponent().EnableJump(3600000);
                character.GetCombatComponent().RefreshTarget(true);
            }

            level.GetGameObjectManager().AddGameObject(character, -1);

            if (slot != null)
            {
                slot.AddUnit(character);
                slot.UnitCount -= 1;
                level.GetGameListener().AttackerPlaced(slot);
            }
            else
            {
                level.GetGameListener().AttackerPlaced(data);
            }

            LogicAvatar armyAvatar = trainerAvatar ?? avatar;
            LogicPetData petData = armyAvatar.GetPet(data, true);
            int petLevel = 0;

            if (petData != null)
            {
                LogicCharacterData secondaryTroop = petData.GetSecondaryTroop();
                bool phoenix = secondaryTroop != null && secondaryTroop.GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_PHOENIX_EGG;

                petLevel = armyAvatar.GetUnitUpgradeLevelWithBooster(petData);

                LogicCharacter pet = (LogicCharacter) LogicGameObjectFactory.CreateGameObject(petData, level, level.GetVillageType(), level.GetStage());

                pet.SetUpgradeLevel(petLevel);
                pet.SetInitialPosition(x, y);

                if (petData.GetCarriesMaster())
                {
                    character.SetSpawnDelay(3600000);
                }
                else
                {
                    pet.SetSpawnDelay(phoenix ? 3600000 : LogicDataTables.GetGlobals().GetPetSpawnDelay());
                }

                pet.GetCombatComponent().SetMaster(character, petData.GetLeashLength(), false);

                if (petData.IsJumper())
                {
                    pet.GetMovementComponent().EnableJump(3600000);
                    pet.GetCombatComponent().RefreshTarget(true);
                }

                level.GetGameObjectManager().AddGameObject(pet, -1);
                pet.ActivateSpecialAbility(false, true);

                if (phoenix)
                {
                    SpawnEventParams spawnEventParams = new SpawnEventParams(null, 1, 0);
                    spawnEventParams.SetPosition(x, y);
                    pet.SpawnEvent(spawnEventParams);
                }
            }

            LogicBattleLog battleLog = level.GetBattleLog();

            if (battleLog != null)
            {
                battleLog.IncrementDeployedAttackerUnits(data, 1);
                battleLog.SetCombatItemLevel(data, upgLevel);

                LogicSkinData skinData = avatar.GetSkin(data);

                if (skinData != null)
                {
                    battleLog.AddSkin(data, skinData);
                }

                if (petData != null)
                {
                    battleLog.IncrementDeployedAttackerUnits(petData, 1);
                    battleLog.SetCombatItemLevel(petData, petLevel);

                    LogicSkinData petSkinData = avatar.GetSkin(petData);

                    if (petSkinData != null)
                    {
                        battleLog.AddSkin(petData, petSkinData);
                    }
                }

                if (avatar.GetBlacksmithLevel() >= 0)
                {
                    for (int i = 0; i < data.GetItemSlotCount(); i++)
                    {
                        LogicCharacterItemData itemData = avatar.GetEquippedCharacterItemInSlot(data, i);

                        if (itemData != null)
                        {
                            battleLog.AddCharacterItem(data, itemData, avatar.GetBoostedCharacterItemUpgradeLevel(itemData));
                        }
                    }
                }

                if (trainerAvatar == null && avatar.GetBoosterHp())
                {
                    battleLog.SetHeroPotionUsed(true);
                }
            }

            LogicPlaceHeroCommand.OnHeroDeploy(character, level);
            return character;
        }

        /// <summary>A pet whose hero has died goes with the new one, and defenders that prefer heroes look again.</summary>
        public static void OnHeroDeploy(LogicCharacter hero, LogicLevel level)
        {
            hero.GetListener().OnDeploy();

            LogicArrayList<LogicGameObject> characters = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = (LogicCharacter) characters[i];
                LogicCombatComponent combatComponent = character.GetCombatComponent();
                int team = character.GetHitpointComponent().GetTeam();

                if (character.IsPet() && team == 0)
                {
                    if (combatComponent.GetMaster() == null)
                    {
                        LogicPetData petData = (LogicPetData) character.GetCharacterData();

                        if (petData.GetHeroDeathAbilityType() == LogicPetData.HERO_DEATH_ABILITY_TYPE_SWITCH_HERO)
                        {
                            combatComponent.SetMaster(hero, petData.GetLeashLength(), false);
                            break;
                        }
                    }
                }
                else if (team == 1)
                {
                    LogicAttackerItemData attackerItemData = character.GetCombatComponentData();

                    if (attackerItemData != null && attackerItemData.GetPreferHeroes())
                    {
                        LogicGameObject target = combatComponent.GetTarget(0);

                        if (target != null && !target.IsHero())
                        {
                            combatComponent.ForceNewTarget(-1, false);
                        }
                    }
                }
            }

            LogicTriggerComponent.CheckTriggers(hero);
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            LogicJSONObject baseObject = jsonRoot.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("Replay LogicPlaceAttackerCommand load failed! Base missing!");
            }

            base.LoadFromJSON(baseObject);

            LogicJSONNumber dataNumber = jsonRoot.GetJSONNumber("d");

            if (dataNumber != null)
            {
                this.m_data = (LogicHeroData) LogicDataTables.GetDataById(dataNumber.GetIntValue(), LogicDataType.HERO);
            }

            if (this.m_data == null)
            {
                Debugger.Error("Replay LogicPlaceHeroCommand load failed! Hero is NULL!");
            }

            this.m_x = jsonRoot.GetJSONNumber("x").GetIntValue();
            this.m_y = jsonRoot.GetJSONNumber("y").GetIntValue();
        }

        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("base", base.GetJSONForReplay());

            if (this.m_data != null)
            {
                jsonObject.Put("d", new LogicJSONNumber(this.m_data.GetGlobalID()));
            }

            jsonObject.Put("x", new LogicJSONNumber(this.m_x));
            jsonObject.Put("y", new LogicJSONNumber(this.m_y));

            return jsonObject;
        }
    }
}