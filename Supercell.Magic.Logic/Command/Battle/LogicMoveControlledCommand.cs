using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Command.Battle
{
	/// <summary>The player sends the controlled hero to a place or to a target.</summary>
	public sealed class LogicMoveControlledCommand : LogicCommand
	{
		private int i_x;
		private int i_y;
		private int i_globalID;

		public LogicMoveControlledCommand()
		{
		}

		public LogicMoveControlledCommand(int x, int y)
		{
			i_x = x;
			i_y = y;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_x = stream.ReadVInt();
			i_y = stream.ReadVInt();
			i_globalID = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_x);
			encoder.WriteVInt(i_y);
			encoder.WriteVInt(i_globalID);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.MOVE_CONTROLLED;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicMoveControlledCommand::execute (0x10088ED08)
			if (!level.IsReadyForAttack())
			{
				return -1;
			}

			if (!level.GetAllowDirectHeroControls())
			{
				return -2;
			}

			LogicCharacter hero = level.GetGameObjectManager().GetValue848();

			if (hero == null)
			{
				return -3;
			}

			if (!hero.IsAlive())
			{
				return -4;
			}

			LogicTileMap tileMap = level.GetTileMap(level.GetCurrentStage());

			if (!hero.IsFlying() && !tileMap.IsPassablePathFinder(hero.GetMidX() >> 8, hero.GetMidY() >> 8))
			{
				return -5;
			}

			if (i_globalID == 0)
			{
				if (!hero.IsFlying())
				{
					if (tileMap.GetTile(i_x >> 9, i_y >> 9) == null)
					{
						return -6;
					}

					if (!tileMap.IsPassablePathFinder(i_x >> 8, i_y >> 8))
					{
						return -7;
					}
				}

				bool moved = hero.GetCombatComponent().SetMovementOverride(i_x, i_y);
				level.GetGameListener().ControlledUnitMoved(hero.GetCharacterData(), i_x, i_y, hero.GetStage(), !moved);
				return 0;
			}

			LogicGameObject target = level.GetGameObjectManager().GetGameObjectByID(i_globalID);

			if (target == null)
			{
				return -8;
			}

			if (target.GetHitpointComponent() == null)
			{
				return -9;
			}

			if (!target.IsAlive())
			{
				return -10;
			}

			if (target.GetHitpointComponent().GetTeam() != 1)
			{
				return -11;
			}

			if (!hero.GetCombatComponent().GetAttackerItemData().GetTrackAirTargets(false) && target.IsFlying())
			{
				return -13;
			}

			if (!hero.GetCombatComponent().GetAttackerItemData().GetTrackGroundTargets(false) && !target.IsFlying())
			{
				return -14;
			}

			if (!hero.GetCombatComponent().IsReachable(target))
			{
				return -12;
			}

			hero.GetCombatComponent().SetTargetOverride(target, 1);
			level.GetGameListener().ControlledUnitTargetedObject(hero.GetCharacterData(), target);
			return 0;
		}

		public override LogicJSONObject GetJSONForReplay()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("m_globalID", new LogicJSONNumber(i_globalID));
			jsonObject.Put("m_x", new LogicJSONNumber(i_x));
			jsonObject.Put("m_y", new LogicJSONNumber(i_y));
			jsonObject.Put("base", base.GetJSONForReplay());

			return jsonObject;
		}

		public override void LoadFromJSON(LogicJSONObject jsonRoot)
		{
			LogicJSONObject baseObject = jsonRoot.GetJSONObject("base");

			if (baseObject == null)
			{
				Debugger.Error("Replay LogicMoveControlledCommand load failed! Base missing!");
			}

			base.LoadFromJSON(baseObject);
			i_globalID = LogicJSONHelper.GetInt(jsonRoot, "m_globalID", 0);
			i_x = LogicJSONHelper.GetInt(jsonRoot, "m_x", 0);
			i_y = LogicJSONHelper.GetInt(jsonRoot, "m_y", 0);
		}
	}
}