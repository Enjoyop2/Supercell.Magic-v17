namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicRespondToBattleActionCommand : LogicCommand
    {
        private int m_source;
        private int m_data;

        public LogicRespondToBattleActionCommand()
        {
        }

        public LogicRespondToBattleActionCommand(int data, int source)
        {
            this.m_data = data;
            this.m_source = source;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_source = stream.ReadVInt();
            this.m_data = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_source);
            encoder.WriteVInt(this.m_data);
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null || (level.GetState() != 2 && level.GetState() != 5))
                return -1;

            var actions = level.GetGameMode()?.GetBattleActionManager();
            if (actions == null)
                return -1;
            actions.Respond(this.m_data, this.m_source);
            return 0;
        }

        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject json = base.GetJSONForReplay();
            json.Put("data", new LogicJSONNumber(this.m_data));
            json.Put("source", new LogicJSONNumber(this.m_source));
            return json;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            base.LoadFromJSON(jsonRoot);
            this.m_data = jsonRoot.GetJSONNumber("data")?.GetIntValue() ?? 0;
            this.m_source = jsonRoot.GetJSONNumber("source")?.GetIntValue() ?? 0;
        }

        public override bool IsPauseResolveCommand()
        {
            return true;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.RESPOND_TO_BATTLE_ACTION;
        }
    }
}
