namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;

    /// <summary>The player sends the controlled hero to a place or to a target.</summary>
    public sealed class LogicMoveControlledCommand : LogicCommand
    {
        private int m_x;
        private int m_y;
        private int m_globalID;

        public LogicMoveControlledCommand()
        {
        }

        public LogicMoveControlledCommand(int x, int y)
        {
            this.m_x = x;
            this.m_y = y;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_x = stream.ReadVInt();
            this.m_y = stream.ReadVInt();
            this.m_globalID = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_x);
            encoder.WriteVInt(this.m_y);
            encoder.WriteVInt(this.m_globalID);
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

            if (this.m_globalID == 0)
            {
                if (!hero.IsFlying())
                {
                    if (tileMap.GetTile(this.m_x >> 9, this.m_y >> 9) == null)
                    {
                        return -6;
                    }

                    if (!tileMap.IsPassablePathFinder(this.m_x >> 8, this.m_y >> 8))
                    {
                        return -7;
                    }
                }

                bool moved = hero.GetCombatComponent().SetMovementOverride(this.m_x, this.m_y);
                level.GetGameListener().ControlledUnitMoved(hero.GetCharacterData(), this.m_x, this.m_y, hero.GetStage(), !moved);
                return 0;
            }

            LogicGameObject target = level.GetGameObjectManager().GetGameObjectByID(this.m_globalID);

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

            jsonObject.Put("m_globalID", new LogicJSONNumber(this.m_globalID));
            jsonObject.Put("m_x", new LogicJSONNumber(this.m_x));
            jsonObject.Put("m_y", new LogicJSONNumber(this.m_y));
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
            this.m_globalID = LogicJSONHelper.GetInt(jsonRoot, "m_globalID", 0);
            this.m_x = LogicJSONHelper.GetInt(jsonRoot, "m_x", 0);
            this.m_y = LogicJSONHelper.GetInt(jsonRoot, "m_y", 0);
        }
    }
}
