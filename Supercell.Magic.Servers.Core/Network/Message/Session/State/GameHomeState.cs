namespace Supercell.Magic.Servers.Core.Network.Message.Session
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public class GameHomeState : GameState
    {
        private const byte PLAYER_SAVE_TIME = 2;
        private const byte STAR_BONUS_DELIVERIES = 3;
        public int LastPlayerSaveTime { get; set; } = -1;
        public int MaintenanceTime { get; set; }
        public int LayoutId { get; set; }
        public int MapId { get; set; }
        public LegendsMatchmakingInfo LegendsMatchmakingInfo { get; set; }

        public LogicArrayList<LogicServerCommand> ServerCommands { get; set; }
        public List<StarBonusDeliveryEntry> StarBonusDeliveries { get; set; } = new();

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
            if (this.StarBonusDeliveries.Count > 0)
            {
                stream.WriteByte(STAR_BONUS_DELIVERIES);
                stream.WriteVInt(this.StarBonusDeliveries.Count);
                foreach (var entry in this.StarBonusDeliveries)
                    entry.Encode(stream);
            }
            if (this.LegendsMatchmakingInfo != null)
            {
                // Distinguish the extension from frame padding.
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
            this.StarBonusDeliveries.Clear();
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
            if (extension == STAR_BONUS_DELIVERIES)
            {
                for (int i = stream.ReadVInt(); i > 0; i--)
                {
                    var entry = new StarBonusDeliveryEntry();
                    entry.Decode(stream);
                    this.StarBonusDeliveries.Add(entry);
                }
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
