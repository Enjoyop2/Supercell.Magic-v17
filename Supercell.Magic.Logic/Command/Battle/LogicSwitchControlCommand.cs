namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;

    /// <summary>The player takes over a hero, or gives it back.</summary>
    public sealed class LogicSwitchControlCommand : LogicCommand
    {
        private int m_globalID;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_globalID = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_globalID);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SWITCH_CONTROL;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSwitchControlCommand::execute (0x10092FB40)
            if (!level.IsReadyForAttack())
            {
                return -1;
            }

            if (!level.GetAllowDirectHeroControls())
            {
                return -2;
            }

            LogicGameObjectManager gameObjectManager = level.GetGameObjectManager();

            if (this.m_globalID == 0)
            {
                LogicCharacter hero = gameObjectManager.GetValue848();

                if (hero == null)
                {
                    return -3;
                }

                hero.GetCombatComponent().SetTargetOverride(null, 1);
                gameObjectManager.SetValue848(null);
                return 0;
            }

            LogicGameObject gameObject = gameObjectManager.GetGameObjectByID(this.m_globalID);

            if (gameObject == null)
            {
                return -4;
            }

            if (!gameObject.IsHero())
            {
                return -5;
            }

            if (!gameObject.IsAlive())
            {
                return -6;
            }

            if (gameObject.GetHitpointComponent().GetTeam() != 0)
            {
                return -7;
            }

            gameObjectManager.SetValue848((LogicCharacter) gameObject);
            return 0;
        }

        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("m_globalID", new LogicJSONNumber(this.m_globalID));
            jsonObject.Put("base", base.GetJSONForReplay());

            return jsonObject;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            LogicJSONObject baseObject = jsonRoot.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("Replay LogicSwitchControlCommand load failed! Base missing!");
            }

            base.LoadFromJSON(baseObject);
            this.m_globalID = LogicJSONHelper.GetInt(jsonRoot, "m_globalID", 0);
        }
    }
}
