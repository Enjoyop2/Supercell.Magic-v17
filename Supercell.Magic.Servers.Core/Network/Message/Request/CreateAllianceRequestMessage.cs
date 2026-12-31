namespace Supercell.Magic.Servers.Core.Network.Message.Request
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public class CreateAllianceRequestMessage : ServerRequestMessage
    {
        public string AllianceName { get; set; }
        public string AllianceDescription { get; set; }

        public AllianceType AllianceType { get; set; }
        public int AllianceBadgeId { get; set; }
        public int RequiredScore { get; set; }
        public int RequiredDuelScore { get; set; }
        public int RequiredTownHallLevel { get; set; }
        public int WarFrequency { get; set; }

        public bool PublicWarLog { get; set; }
        public bool ArrangedWarEnabled { get; set; }
        public bool FamilyFriendly { get; set; }

        public LogicData OriginData { get; set; }
        public LogicData ChatLocale { get; set; }
        public LogicArrayList<LogicData> TagList { get; set; } = new LogicArrayList<LogicData>();

        public override void Encode(ByteStream stream)
        {
            stream.WriteString(this.AllianceName);
            stream.WriteString(this.AllianceDescription);
            stream.WriteVInt((int) this.AllianceType);
            stream.WriteVInt(this.AllianceBadgeId);
            stream.WriteVInt(this.RequiredScore);
            stream.WriteVInt(this.RequiredDuelScore);
            stream.WriteVInt(this.RequiredTownHallLevel);
            stream.WriteVInt(this.WarFrequency);
            stream.WriteBoolean(this.PublicWarLog);
            stream.WriteBoolean(this.ArrangedWarEnabled);
            stream.WriteBoolean(this.FamilyFriendly);
            ByteStreamHelper.WriteDataReference(stream, this.OriginData);
            stream.WriteVInt(this.TagList.Size());

            for (int i = 0; i < this.TagList.Size(); i++)
            {
                ByteStreamHelper.WriteDataReference(stream, this.TagList[i]);
            }
            if (this.ChatLocale != null)
            {
                stream.WriteByte(1);
                ByteStreamHelper.WriteDataReference(stream, this.ChatLocale);
            }
        }

        public override void Decode(ByteStream stream)
        {
            this.AllianceName = stream.ReadString(900000);
            this.AllianceDescription = stream.ReadString(900000);
            this.AllianceType = (AllianceType) stream.ReadVInt();
            this.AllianceBadgeId = stream.ReadVInt();
            this.RequiredScore = stream.ReadVInt();
            this.RequiredDuelScore = stream.ReadVInt();
            this.RequiredTownHallLevel = stream.ReadVInt();
            this.WarFrequency = stream.ReadVInt();
            this.PublicWarLog = stream.ReadBoolean();
            this.ArrangedWarEnabled = stream.ReadBoolean();
            this.FamilyFriendly = stream.ReadBoolean();
            this.OriginData = ByteStreamHelper.ReadDataReference(stream);
            this.TagList = new LogicArrayList<LogicData>();

            for (int i = stream.ReadVInt(); i > 0; i--)
            {
                this.TagList.Add(ByteStreamHelper.ReadDataReference(stream));
            }
            this.ChatLocale = !stream.IsAtEnd() && stream.ReadByte() == 1 ? ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHAT_LOCALE) : null;
        }

        public override ServerMessageType GetMessageType()
        {
            return ServerMessageType.CREATE_ALLIANCE_REQUEST;
        }
    }
}