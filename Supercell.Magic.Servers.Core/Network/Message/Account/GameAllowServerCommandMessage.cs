namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Titan.DataStream;

    public class GameAllowServerCommandMessage : ServerAccountMessage
    {
        // The cluster transport sends the entire backing array, including zero
        // padding. Only admin deliveries append a presence byte and request ID.
        private const byte AdminRequestPresent = 1;
        public bool FromAdmin => SenderType == 0 && AdminRequestId != 0;
        internal long AdminRequestId { get; set; }
        public LogicServerCommand ServerCommand { get; set; }
        public AllianceUnitDonateResponseMessage Donation { get; set; }
        public long WarId { get; set; }
        public long AllianceId { get; set; }

        public override void Encode(ByteStream stream)
        {
            LogicCommandManager.EncodeCommand(stream, this.ServerCommand);
            if (this.ServerCommand is LogicWarLootAwardedCommand)
                stream.WriteLongLong(this.WarId);
            else if (this.ServerCommand is LogicAllianceExpEarnedCommand)
                stream.WriteLongLong(this.AllianceId);
            else if (this.ServerCommand is LogicAllianceUnitReceivedCommand && this.Donation != null)
            {
                stream.WriteLong(this.Donation.AccountId);
                this.Donation.Encode(stream);
            }
            if (AdminRequestId != 0)
            {
                stream.WriteByte(AdminRequestPresent);
                stream.WriteLongLong(AdminRequestId);
            }
        }

        public override void Decode(ByteStream stream)
        {
            this.ServerCommand = (LogicServerCommand) LogicCommandManager.DecodeCommand(stream);
            if (this.ServerCommand is LogicAllianceUnitReceivedCommand && !stream.IsAtEnd())
            {
                this.Donation = new AllianceUnitDonateResponseMessage { AccountId = stream.ReadLong() };
                this.Donation.Decode(stream);
            }
            this.WarId = this.ServerCommand is LogicWarLootAwardedCommand ? stream.ReadLongLong() : 0;
            this.AllianceId = this.ServerCommand is LogicAllianceExpEarnedCommand ? stream.ReadLongLong() : 0;
            AdminRequestId = SenderType == 0 && stream.GetLength() - stream.GetOffset() >= 1 + sizeof(long)
                             && stream.ReadByte() == AdminRequestPresent ? stream.ReadLongLong() : 0;
        }

        public override ServerMessageType GetMessageType()
        {
            return ServerMessageType.GAME_ALLOW_SERVER_COMMAND;
        }
    }
}