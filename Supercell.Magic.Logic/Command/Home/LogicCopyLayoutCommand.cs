namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicCopyLayoutCommand : LogicCommand
    {
        private int m_outputLayoutId;
        private int m_inputLayoutId;

        public LogicCopyLayoutCommand()
        {
            this.m_inputLayoutId = -1;
            this.m_outputLayoutId = -1;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_outputLayoutId = stream.ReadVInt();
            this.m_inputLayoutId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_outputLayoutId);
            encoder.WriteVInt(this.m_inputLayoutId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.COPY_LAYOUT;
        }

        public override bool IsCapitalDistrictEditModeCommand()
        {
            return true;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            if ((uint) this.m_inputLayoutId > 13)
            {
                return -3;
            }

            if ((uint) this.m_outputLayoutId > 13)
            {
                return -4;
            }

            if (this.m_inputLayoutId == 6)
                return -5;
            if (this.m_outputLayoutId == 6)
                return -6;
            if (this.m_inputLayoutId == 7)
                return -7;
            if (this.m_outputLayoutId == 7)
                return -8;
            if (this.m_inputLayoutId == 12)
                return -27;
            if (this.m_outputLayoutId == 12)
                return -28;
            if (this.m_inputLayoutId == 13)
                return -29;
            if (this.m_outputLayoutId == 13)
                return -30;

            int villageType = level.GetVillageType();
            int townHallLevel = level.GetTownHallLevel(villageType);

            if (townHallLevel < level.GetRequiredTownHallLevelForLayout(this.m_inputLayoutId, -1) ||
                townHallLevel < level.GetRequiredTownHallLevelForLayout(this.m_outputLayoutId, -1))
            {
                return -1;
            }

            if (level.IsLayoutLocked(this.m_inputLayoutId))
            {
                return -9;
            }

            if (level.IsLayoutLocked(this.m_outputLayoutId))
            {
                return -10;
            }

            LogicArrayList<LogicComponent> layoutComponents = level.GetComponentManager().GetComponents(LogicComponentType.LAYOUT);

            if (this.m_outputLayoutId == level.GetActiveLayout(villageType))
            {
                LogicMoveMultipleBuildingsCommand moveCommand = new LogicMoveMultipleBuildingsCommand();

                for (int i = 0; i < layoutComponents.Size(); i++)
                {
                    LogicGameObject gameObject = layoutComponents[i].GetParent();
                    LogicVector2 position = gameObject.GetPositionLayout(this.m_inputLayoutId, false);

                    moveCommand.AddNewMove(gameObject.GetGlobalID(), position.m_x, position.m_y, gameObject.GetStageLayout(this.m_inputLayoutId, false));
                }

                int result = moveCommand.Execute(level);
                moveCommand.Destruct();

                if (result != 0)
                {
                    return -2;
                }
            }
            else if ((villageType == 1 || level.GetCapitalDistrict() != null) && this.m_outputLayoutId == level.GetDefensiveLayout() &&
                     !LogicGamePlayUtil.IsValidLayout(level, villageType, this.m_inputLayoutId, true))
            {
                level.SetDefensiveLayout(level.GetActiveLayout(villageType));
            }

            for (int i = 0; i < layoutComponents.Size(); i++)
            {
                LogicGameObject gameObject = layoutComponents[i].GetParent();
                LogicVector2 layoutPosition = gameObject.GetPositionLayout(this.m_inputLayoutId, false);
                LogicVector2 editModePosition = gameObject.GetPositionLayout(this.m_inputLayoutId, true);

                gameObject.SetPositionLayoutXY(layoutPosition.m_x, layoutPosition.m_y, gameObject.GetStageLayout(this.m_inputLayoutId, false), this.m_outputLayoutId, false);
                gameObject.SetPositionLayoutXY(editModePosition.m_x, editModePosition.m_y, gameObject.GetStageLayout(this.m_inputLayoutId, true), this.m_outputLayoutId, true);

                switch (gameObject.GetGameObjectType())
                {
                    case LogicGameObjectType.BUILDING:
                        this.CopyBuildingModes((LogicBuilding) gameObject);
                        break;
                    case LogicGameObjectType.TRAP:
                        this.CopyTrapDirection((LogicTrap) gameObject);
                        this.CopyTrapAirMode((LogicTrap) gameObject);
                        break;
                    case LogicGameObjectType.HERO_FLAG:
                        LogicHeroFlag heroFlag = (LogicHeroFlag) gameObject;
                        heroFlag.SetDefendingHero(heroFlag.GetDefendingHero(this.m_inputLayoutId, false), this.m_outputLayoutId, false);
                        break;
                }
            }

            level.SetLayoutState(this.m_outputLayoutId, villageType, level.GetLayoutState(this.m_inputLayoutId, villageType));
            level.SetLayoutCooldown(this.m_outputLayoutId, this.m_inputLayoutId);
            level.CopyLayoutCooldown(this.m_outputLayoutId, this.m_inputLayoutId);

            return 0;
        }

        private void CopyBuildingModes(LogicBuilding building)
        {
            LogicCombatComponent combatComponent = building.GetCombatComponent(false);

            if (combatComponent != null && combatComponent.HasAltAttackMode())
            {
                if (combatComponent.UseAltAttackMode(this.m_inputLayoutId, false) != combatComponent.UseAltAttackMode(this.m_outputLayoutId, false))
                {
                    combatComponent.ToggleAttackMode(this.m_outputLayoutId, false);
                }

                if (combatComponent.UseAltAttackMode(this.m_inputLayoutId, true) != combatComponent.UseAltAttackMode(this.m_outputLayoutId, true))
                {
                    combatComponent.ToggleAttackMode(this.m_outputLayoutId, true);
                }
            }

            if (building.GetWeaponMode(this.m_inputLayoutId, false) != 0)
            {
                building.SetWeaponModeWithID(building.GetWeaponMode(this.m_inputLayoutId, false), this.m_outputLayoutId, false);
            }

            if (building.GetWeaponMode(this.m_inputLayoutId, true) != 0)
            {
                building.SetWeaponModeWithID(building.GetWeaponMode(this.m_inputLayoutId, true), this.m_outputLayoutId, true);
            }

            LogicBuildingVariantComponent variantComponent = building.GetBuildingVariantComponent();

            if (variantComponent != null)
            {
                int variant = variantComponent.GetVariant(this.m_inputLayoutId, false);

                if (variant != variantComponent.GetVariant(this.m_outputLayoutId, false))
                {
                    variantComponent.SetVariant(variant, this.m_outputLayoutId, false);
                    variantComponent.RefreshState(building.GetLevel().GetLayoutIndex(building.GetVillageType()), false);
                }
            }

            LogicSeasonalDefenseComponent seasonalDefenseComponent = building.GetSeasonalDefenseComponent();

            if (seasonalDefenseComponent != null)
            {
                seasonalDefenseComponent.SetArchetype(seasonalDefenseComponent.GetCurrentArchetype(this.m_inputLayoutId, false), this.m_outputLayoutId, false);
            }

            LogicGuardianComponent guardianComponent = building.GetLevel().GetGuardianComponent(building);

            if (guardianComponent != null)
            {
                guardianComponent.SetGuardian(guardianComponent.GetGuardian(this.m_inputLayoutId, false), this.m_outputLayoutId, false);
            }

            if (combatComponent != null && combatComponent.GetAttackerItemData().GetTargetingConeAngle() != 0)
            {
                int aimAngle = combatComponent.GetAimAngle(this.m_inputLayoutId, false);
                int outputAimAngle = combatComponent.GetAimAngle(this.m_outputLayoutId, false);

                if (aimAngle != outputAimAngle)
                {
                    combatComponent.ToggleAimAngle(aimAngle - outputAimAngle, this.m_outputLayoutId, false);
                }
            }

            if (building.IsWall() && building.GetLevel().GetCapitalDistrict() != null && building.IsGate(this.m_inputLayoutId, false) != building.IsGate(this.m_outputLayoutId, false))
            {
                building.SetGate(this.m_outputLayoutId, false, building.IsGate(this.m_inputLayoutId, false));
            }
        }

        private void CopyTrapAirMode(LogicTrap trap)
        {
            if (trap.HasAirMode())
            {
                if (trap.IsAirMode(this.m_inputLayoutId, false) != trap.IsAirMode(this.m_outputLayoutId, false))
                {
                    trap.ToggleAirMode(this.m_outputLayoutId, false);
                }

                if (trap.IsAirMode(this.m_inputLayoutId, true) != trap.IsAirMode(this.m_outputLayoutId, true))
                {
                    trap.ToggleAirMode(this.m_outputLayoutId, true);
                }
            }
        }

        // A draft direction change updates the saved direction.
        private void CopyTrapDirection(LogicTrap trap)
        {
            if (trap.GetTrapData().GetDirectionCount() > 0)
            {
                trap.SetDirection(this.m_outputLayoutId, false, trap.GetDirection(this.m_inputLayoutId, false));

                int draftDirection = trap.GetDirection(this.m_inputLayoutId, true);

                if (draftDirection != trap.GetDirection(this.m_outputLayoutId, true))
                {
                    trap.SetDirection(this.m_outputLayoutId, false, draftDirection);
                }
            }
        }
    }
}