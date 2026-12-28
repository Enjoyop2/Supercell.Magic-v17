namespace Supercell.Magic.Servers.Core.Network.Message.Session
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public class GameHomeState : GameState
    {
        private const byte PLAYER_SAVE_TIME = 2;
        public int LastPlayerSaveTime { get; set; } = -1;
        public int MaintenanceTime { get; set; }
        public int LayoutId { get; set; }
        public int MapId { get; set; }
        public LegendsMatchmakingInfo LegendsMatchmakingInfo { get; set; }

        public LogicArrayList<LogicServerCommand> ServerCommands { get; set; }

        public override void Encode(ByteStream stream)
        {
            base.Encode(stream);

            stream.WriteVInt(this.MaintenanceTime);
            stream.WriteVInt(this.LayoutId);
            stream.WriteVInt(this.MapId);

            int commandCount = this.ServerCommands?.Size() ?? 0;
            stream.WriteVInt(commandCount);
            for (int i = 0; i < commandCount; i++)
            {
                LogicCommandManager.EncodeCommand(stream, this.ServerCommands[i]);
            }
            if (this.LastPlayerSaveTime >= 0)
            {
                stream.WriteByte(PLAYER_SAVE_TIME);
                stream.WriteVInt(this.LastPlayerSaveTime);
            }
            if (this.LegendsMatchmakingInfo != null)
            {
                // A nonzero presence byte distinguishes the extension from frame padding.
                stream.WriteByte(1);
                this.LegendsMatchmakingInfo.Encode(stream);
            }
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.MaintenanceTime = stream.ReadVInt();
            this.LayoutId = stream.ReadVInt();
            this.MapId = stream.ReadVInt();
            this.LastPlayerSaveTime = -1;
            this.ServerCommands = new LogicArrayList<LogicServerCommand>();
            this.LegendsMatchmakingInfo = null;
            if (stream.IsAtEnd())
                return;

            for (int i = stream.ReadVInt(); i > 0; i--)
            {
                this.ServerCommands.Add((LogicServerCommand) LogicCommandManager.DecodeCommand(stream));
            }

            int extension = stream.IsAtEnd() ? 0 : stream.ReadByte();
            if (extension == PLAYER_SAVE_TIME)
            {
                this.LastPlayerSaveTime = stream.ReadVInt();
                extension = stream.IsAtEnd() ? 0 : stream.ReadByte();
            }
            if (extension == 1)
            {
                this.LegendsMatchmakingInfo = new LegendsMatchmakingInfo();
                this.LegendsMatchmakingInfo.Decode(stream);
            }
        }

        public override GameStateType GetGameStateType()
        {
            return GameStateType.HOME;
        }
    }
}
