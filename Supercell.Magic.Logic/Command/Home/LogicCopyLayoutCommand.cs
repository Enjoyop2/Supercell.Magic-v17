namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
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
            // v17.360.13 LogicCopyLayoutCommand::execute
            if (this.m_inputLayoutId < 0 || this.m_inputLayoutId >= LogicLevel.LAYOUT_COUNT)
            {
                return -3;
            }

            if (this.m_outputLayoutId < 0 || this.m_outputLayoutId >= LogicLevel.LAYOUT_COUNT)
            {
                return -4;
            }

            switch (this.m_inputLayoutId)
            {
                case 6: return -5;
                case 7: return -7;
                case 12: return -27;
            }

            switch (this.m_outputLayoutId)
            {
                case 6: return -6;
                case 7: return -8;
                case 12: return -28;
            }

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
            else if ((villageType == 1 || level.GetValue1296() != null) && this.m_outputLayoutId == level.GetDefensiveLayout() &&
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

            return 0;
        }

        /// <summary>A copy leaves the draft of the seasonal defense, of the aim angle and of the gates as it is.</summary>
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

            LogicSeasonalDefenseComponent seasonalDefenseComponent = building.GetSeasonalDefenseComponent();

            if (seasonalDefenseComponent != null)
            {
                seasonalDefenseComponent.SetArchetype(seasonalDefenseComponent.GetCurrentArchetype(this.m_inputLayoutId, false), this.m_outputLayoutId, false);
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

            if (building.IsWall() && building.GetLevel().GetValue1296() != null && building.IsGate(this.m_inputLayoutId, false) != building.IsGate(this.m_outputLayoutId, false))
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

        /// <summary>The client also writes a changed draft direction to the saved one, not to the draft.</summary>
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