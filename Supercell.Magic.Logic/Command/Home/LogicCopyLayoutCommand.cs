using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicCopyLayoutCommand : LogicCommand
	{
		private int i_outputLayoutId;
		private int i_inputLayoutId;

		public LogicCopyLayoutCommand()
		{
			i_inputLayoutId = -1;
			i_outputLayoutId = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_outputLayoutId = stream.ReadVInt();
			i_inputLayoutId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_outputLayoutId);
			encoder.WriteVInt(i_inputLayoutId);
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
			if (i_inputLayoutId < 0 || i_inputLayoutId >= LogicLevel.LAYOUT_COUNT)
			{
				return -3;
			}

			if (i_outputLayoutId < 0 || i_outputLayoutId >= LogicLevel.LAYOUT_COUNT)
			{
				return -4;
			}

			switch (i_inputLayoutId)
			{
				case 6:
					return -5;
				case 7:
					return -7;
				case 12:
					return -27;
			}

			switch (i_outputLayoutId)
			{
				case 6:
					return -6;
				case 7:
					return -8;
				case 12:
					return -28;
			}

			int villageType = level.GetVillageType();
			int townHallLevel = level.GetTownHallLevel(villageType);

			if (townHallLevel < level.GetRequiredTownHallLevelForLayout(i_inputLayoutId, -1) ||
				townHallLevel < level.GetRequiredTownHallLevelForLayout(i_outputLayoutId, -1))
			{
				return -1;
			}

			if (level.IsLayoutLocked(i_inputLayoutId))
			{
				return -9;
			}

			if (level.IsLayoutLocked(i_outputLayoutId))
			{
				return -10;
			}

			LogicArrayList<LogicComponent> layoutComponents = level.GetComponentManager().GetComponents(LogicComponentType.LAYOUT);

			if (i_outputLayoutId == level.GetActiveLayout(villageType))
			{
				LogicMoveMultipleBuildingsCommand moveCommand = new LogicMoveMultipleBuildingsCommand();

				for (int i = 0; i < layoutComponents.Size(); i++)
				{
					LogicGameObject gameObject = layoutComponents[i].GetParent();
					LogicVector2 position = gameObject.GetPositionLayout(i_inputLayoutId, false);

					moveCommand.AddNewMove(gameObject.GetGlobalID(), position.m_x, position.m_y, gameObject.GetStageLayout(i_inputLayoutId, false));
				}

				int result = moveCommand.Execute(level);
				moveCommand.Destruct();

				if (result != 0)
				{
					return -2;
				}
			}
			else if ((villageType == 1 || level.GetValue1296() != null) && i_outputLayoutId == level.GetDefensiveLayout() &&
					 !LogicGamePlayUtil.IsValidLayout(level, villageType, i_inputLayoutId, true))
			{
				level.SetDefensiveLayout(level.GetActiveLayout(villageType));
			}

			for (int i = 0; i < layoutComponents.Size(); i++)
			{
				LogicGameObject gameObject = layoutComponents[i].GetParent();
				LogicVector2 layoutPosition = gameObject.GetPositionLayout(i_inputLayoutId, false);
				LogicVector2 editModePosition = gameObject.GetPositionLayout(i_inputLayoutId, true);

				gameObject.SetPositionLayoutXY(layoutPosition.m_x, layoutPosition.m_y, gameObject.GetStageLayout(i_inputLayoutId, false), i_outputLayoutId, false);
				gameObject.SetPositionLayoutXY(editModePosition.m_x, editModePosition.m_y, gameObject.GetStageLayout(i_inputLayoutId, true), i_outputLayoutId, true);

				switch (gameObject.GetGameObjectType())
				{
					case LogicGameObjectType.BUILDING:
						CopyBuildingModes((LogicBuilding)gameObject);
						break;
					case LogicGameObjectType.TRAP:
						CopyTrapDirection((LogicTrap)gameObject);
						CopyTrapAirMode((LogicTrap)gameObject);
						break;
					case LogicGameObjectType.HERO_FLAG:
						LogicHeroFlag heroFlag = (LogicHeroFlag)gameObject;
						heroFlag.SetDefendingHero(heroFlag.GetDefendingHero(i_inputLayoutId, false), i_outputLayoutId, false);
						break;
				}
			}

			level.SetLayoutState(i_outputLayoutId, villageType, level.GetLayoutState(i_inputLayoutId, villageType));
			level.SetLayoutCooldown(i_outputLayoutId, i_inputLayoutId);

			return 0;
		}

		/// <summary>A copy leaves the draft of the seasonal defense, of the aim angle and of the gates as it is.</summary>
		private void CopyBuildingModes(LogicBuilding building)
		{
			LogicCombatComponent combatComponent = building.GetCombatComponent(false);

			if (combatComponent != null && combatComponent.HasAltAttackMode())
			{
				if (combatComponent.UseAltAttackMode(i_inputLayoutId, false) != combatComponent.UseAltAttackMode(i_outputLayoutId, false))
				{
					combatComponent.ToggleAttackMode(i_outputLayoutId, false);
				}

				if (combatComponent.UseAltAttackMode(i_inputLayoutId, true) != combatComponent.UseAltAttackMode(i_outputLayoutId, true))
				{
					combatComponent.ToggleAttackMode(i_outputLayoutId, true);
				}
			}

			if (building.GetWeaponMode(i_inputLayoutId, false) != 0)
			{
				building.SetWeaponModeWithID(building.GetWeaponMode(i_inputLayoutId, false), i_outputLayoutId, false);
			}

			if (building.GetWeaponMode(i_inputLayoutId, true) != 0)
			{
				building.SetWeaponModeWithID(building.GetWeaponMode(i_inputLayoutId, true), i_outputLayoutId, true);
			}

			LogicSeasonalDefenseComponent seasonalDefenseComponent = building.GetSeasonalDefenseComponent();

			if (seasonalDefenseComponent != null)
			{
				seasonalDefenseComponent.SetArchetype(seasonalDefenseComponent.GetCurrentArchetype(i_inputLayoutId, false), i_outputLayoutId, false);
			}

			if (combatComponent != null && combatComponent.GetAttackerItemData().GetTargetingConeAngle() != 0)
			{
				int aimAngle = combatComponent.GetAimAngle(i_inputLayoutId, false);
				int outputAimAngle = combatComponent.GetAimAngle(i_outputLayoutId, false);

				if (aimAngle != outputAimAngle)
				{
					combatComponent.ToggleAimAngle(aimAngle - outputAimAngle, i_outputLayoutId, false);
				}
			}

			if (building.IsWall() && building.GetLevel().GetValue1296() != null && building.IsGate(i_inputLayoutId, false) != building.IsGate(i_outputLayoutId, false))
			{
				building.SetGate(i_outputLayoutId, false, building.IsGate(i_inputLayoutId, false));
			}
		}

		private void CopyTrapAirMode(LogicTrap trap)
		{
			if (trap.HasAirMode())
			{
				if (trap.IsAirMode(i_inputLayoutId, false) != trap.IsAirMode(i_outputLayoutId, false))
				{
					trap.ToggleAirMode(i_outputLayoutId, false);
				}

				if (trap.IsAirMode(i_inputLayoutId, true) != trap.IsAirMode(i_outputLayoutId, true))
				{
					trap.ToggleAirMode(i_outputLayoutId, true);
				}
			}
		}

		/// <summary>The client also writes a changed draft direction to the saved one, not to the draft.</summary>
		private void CopyTrapDirection(LogicTrap trap)
		{
			if (trap.GetTrapData().GetDirectionCount() > 0)
			{
				trap.SetDirection(i_outputLayoutId, false, trap.GetDirection(i_inputLayoutId, false));

				int draftDirection = trap.GetDirection(i_inputLayoutId, true);

				if (draftDirection != trap.GetDirection(i_outputLayoutId, true))
				{
					trap.SetDirection(i_outputLayoutId, false, draftDirection);
				}
			}
		}
	}
}