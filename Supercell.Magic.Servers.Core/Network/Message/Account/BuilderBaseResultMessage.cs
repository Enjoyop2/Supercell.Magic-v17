namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using System.Collections.Generic;
    using Supercell.Magic.Servers.Core.Network.Message.Session.Change;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The result belongs to the attacker. Game resolves the defender from the original match.</summary>
    public sealed class BuilderBaseResultMessage : ServerAccountMessage
    {
        public long BattleId { get; set; }
        public int Stars { get; set; }
        public int Destruction { get; set; }
        public string BattleLog { get; set; }
        public string DefenderBattleLog { get; set; }
        public int GamesTaskId { get; set; }
        public int GamesTaskProgress { get; set; }
        public List<CommodityCountAvatarChange> ArmySelections { get; } = new();
        public string ReplayJSON { get; set; }

        public override ServerMessageType GetMessageType() => ServerMessageType.BUILDER_BASE_RESULT;

        public override void Encode(ByteStream stream)
        {
            stream.WriteLongLong(this.BattleId);
            stream.WriteVInt(this.Stars);
            stream.WriteVInt(this.Destruction);
            stream.WriteString(this.BattleLog);
            stream.WriteString(this.DefenderBattleLog);
            stream.WriteVInt(this.ArmySelections.Count);
            foreach (var selection in this.ArmySelections)
                selection.Encode(stream);
            stream.WriteVInt(this.GamesTaskId);
            stream.WriteVInt(this.GamesTaskProgress);
            stream.WriteString(this.ReplayJSON); // Last, because the reader stops in front of a text that is too long.
        }

        public override void Decode(ByteStream stream)
        {
            this.BattleId = stream.ReadLongLong();
            this.Stars = stream.ReadVInt();
            this.Destruction = stream.ReadVInt();
            this.BattleLog = stream.ReadString(900000);
            this.DefenderBattleLog = stream.ReadString(900000);
            this.ArmySelections.Clear();
            for (int i = stream.ReadVInt(); i > 0; --i)
            {
                var selection = new CommodityCountAvatarChange();
                selection.Decode(stream);
                this.ArmySelections.Add(selection);
            }
            this.GamesTaskId = stream.ReadVInt();
            this.GamesTaskProgress = stream.ReadVInt();
            this.ReplayJSON = stream.ReadString(900000);
        }
    }
}
