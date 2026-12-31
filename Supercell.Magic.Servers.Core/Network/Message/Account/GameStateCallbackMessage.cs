namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using System.Collections.Generic;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Message.Avatar.Stream;

    using Supercell.Magic.Servers.Core.Network.Message.Session.Change;

    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public class GameStateCallbackMessage : ServerAccountMessage
    {
        // These values stand where old messages have the number of avatar changes.
        private const int LAST_BUILDER_BASE_ATTACK = -1;
        private const int STAR_BONUS_DELIVERY = -2;
        private const int EXECUTED_DELIVERIES = -3;

        public LogicClientAvatar LogicClientAvatar { get; set; }
        public LogicArrayList<AvatarChange> AvatarChanges { get; set; }
        public LogicArrayList<LogicServerCommand> ExecutedServerCommands { get; set; }

        public List<WarDonationRequestMessage> WarPayments { get; set; } = new();

        public List<int> RejectedDonations { get; set; } = new();
        public BillingOffer BillingOffer { get; set; }
        public bool NoticePayment { get; set; }

        public bool LeagueSignup { get; set; }
        public bool LegendSignup { get; set; }
        public bool LegendLayoutChanged { get; set; }
        public int LegendShield { get; set; }
        public long? LegendReplayId { get; set; }
        public bool ReengagementVictory { get; set; }

        /// <summary>The star bonus of the finished battle. Every message about that battle has the same entry.</summary>
        public StarBonusDeliveryEntry StarBonusDelivery { get; set; }
        /// <summary>Ids of the deliveries that this home has paid out since it was loaded.</summary>
        public List<long> ExecutedDeliveries { get; set; } = new();

        public int SaveTime { get; set; }
        public int RemainingShieldTime { get; set; }
        public int RemainingGuardTime { get; set; }
        public int NextPersonalBreakTime { get; set; }
        public byte[] HomeJSON { get; set; }
        
        public long SessionId { get; set; }
        public long LastBuilderBaseAttackId { get; set; }

        public override void Encode(ByteStream stream)
        {
            stream.WriteLongLong(this.SessionId);
            if (this.LastBuilderBaseAttackId != 0)
            {
                stream.WriteVInt(LAST_BUILDER_BASE_ATTACK);
                stream.WriteLongLong(this.LastBuilderBaseAttackId);
            }
            if (this.StarBonusDelivery != null)
            {
                stream.WriteVInt(STAR_BONUS_DELIVERY);
                this.StarBonusDelivery.Encode(stream);
            }
            if (this.ExecutedDeliveries.Count > 0)
            {
                stream.WriteVInt(EXECUTED_DELIVERIES);
                stream.WriteVInt(this.ExecutedDeliveries.Count);
                foreach (long id in this.ExecutedDeliveries)
                    stream.WriteLongLong(id);
            }
            stream.WriteVInt(this.AvatarChanges.Size());

            for (int i = 0; i < this.AvatarChanges.Size(); i++)
            {
                AvatarChangeFactory.Encode(stream, this.AvatarChanges[i]);
            }

            this.LogicClientAvatar.Encode(stream);
            
            if (this.HomeJSON != null)
            {
                stream.WriteBoolean(true);
                stream.WriteVInt(this.ExecutedServerCommands.Size());

                for (int i = 0; i < this.ExecutedServerCommands.Size(); i++)
                {
                    LogicCommandManager.EncodeCommand(stream, this.ExecutedServerCommands[i]);
                }

                stream.WriteVInt(this.SaveTime);
                stream.WriteVInt(this.RemainingShieldTime);
                stream.WriteVInt(this.RemainingGuardTime);
                stream.WriteVInt(this.NextPersonalBreakTime);
                stream.WriteBytes(this.HomeJSON, this.HomeJSON.Length);
                bool legend = this.LeagueSignup || this.LegendSignup || this.LegendLayoutChanged || this.LegendShield != 0;
                bool hasDetails = this.NoticePayment || legend || this.BillingOffer != null || this.RejectedDonations.Count > 0;
                if (this.WarPayments.Count > 0 || hasDetails)
                {
                    stream.WriteVInt(this.WarPayments.Count);
                    foreach (var payment in this.WarPayments)
                        payment.EncodeReceipt(stream);
                }
                if (hasDetails)
                {
                    stream.WriteBoolean(this.LegendSignup);
                    stream.WriteBoolean(this.LegendLayoutChanged);
                    stream.WriteBoolean(this.LeagueSignup);
                    stream.WriteVInt(this.LegendShield);
                    if (this.BillingOffer != null)
                    {
                        stream.WriteBoolean(true);
                        this.BillingOffer.Encode(stream);
                    }
                    if (this.NoticePayment || this.RejectedDonations.Count > 0)
                    {
                        if (this.BillingOffer == null)
                            stream.WriteBoolean(false);
                        stream.WriteVInt(this.RejectedDonations.Count);
                        foreach (int id in this.RejectedDonations)
                            stream.WriteVInt(id);
                        if (this.NoticePayment)
                            stream.WriteByte(1);
                    }
                }
            }
            else
            {
                stream.WriteBoolean(false);
                stream.WriteBoolean(this.LegendReplayId.HasValue);
                if (this.LegendReplayId.HasValue)
                    stream.WriteLongLong(this.LegendReplayId.Value);
                else
                    stream.WriteBoolean(this.ReengagementVictory);
            }
        }

        public override void Decode(ByteStream stream)
        {
            this.SessionId = stream.ReadLongLong();
            this.WarPayments.Clear();
            this.AvatarChanges = new LogicArrayList<AvatarChange>();

            int countChanges = stream.ReadVInt();
            this.LastBuilderBaseAttackId = 0;
            this.StarBonusDelivery = null;
            this.ExecutedDeliveries.Clear();
            if (countChanges == LAST_BUILDER_BASE_ATTACK)
            {
                this.LastBuilderBaseAttackId = stream.ReadLongLong();
                countChanges = stream.ReadVInt();
            }
            if (countChanges == STAR_BONUS_DELIVERY)
            {
                this.StarBonusDelivery = new StarBonusDeliveryEntry();
                this.StarBonusDelivery.Decode(stream);
                countChanges = stream.ReadVInt();
            }
            if (countChanges == EXECUTED_DELIVERIES)
            {
                for (int i = stream.ReadVInt(); i > 0; i--)
                    this.ExecutedDeliveries.Add(stream.ReadLongLong());
                countChanges = stream.ReadVInt();
            }

            for (int i = countChanges; i > 0; i--)
            {
                this.AvatarChanges.Add(AvatarChangeFactory.Decode(stream));
            }

            this.LogicClientAvatar = new LogicClientAvatar();
            this.LogicClientAvatar.Decode(stream);

            if (stream.ReadBoolean())
            {
                this.ExecutedServerCommands = new LogicArrayList<LogicServerCommand>();

                for (int i = stream.ReadVInt(); i > 0; i--)
                {
                    this.ExecutedServerCommands.Add((LogicServerCommand)LogicCommandManager.DecodeCommand(stream));
                }

                this.SaveTime = stream.ReadVInt();
                this.RemainingShieldTime = stream.ReadVInt();
                this.RemainingGuardTime = stream.ReadVInt();
                this.NextPersonalBreakTime = stream.ReadVInt();
                this.HomeJSON = stream.ReadBytes(stream.ReadBytesLength(), 900000);
                if (stream.GetOffset() < stream.GetLength())
                {
                    int count = stream.ReadVInt();
                    const int minimumPaymentBytes = 3 * sizeof(long) + 3 * sizeof(int);
                    if (count < 0 || count > (stream.GetLength() - stream.GetOffset()) / minimumPaymentBytes)
                        throw new System.ArgumentOutOfRangeException(nameof(count));
                    bool hasDebits = count <= (stream.GetLength() - stream.GetOffset()) / WarDonationRequestMessage.RECEIPT_SIZE;
                    for (int i = 0; i < count; i++)
                    {
                        var payment = new WarDonationRequestMessage();
                        if (hasDebits)
                            payment.DecodeReceipt(stream);
                        else
                            payment.Decode(stream);
                        this.WarPayments.Add(payment);
                    }
                    if (!stream.IsAtEnd())
                    {
                        this.LegendSignup = stream.ReadBoolean();
                        this.LegendLayoutChanged = stream.ReadBoolean();
                        this.LeagueSignup = stream.ReadBoolean();
                        this.LegendShield = stream.ReadVInt();
                        if (!stream.IsAtEnd() && stream.ReadBoolean())
                            this.BillingOffer = BillingOffer.Read(stream);
                        if (!stream.IsAtEnd())
                            for (int i = stream.ReadVInt(); i > 0; i--)
                                this.RejectedDonations.Add(stream.ReadVInt());
                        this.NoticePayment = !stream.IsAtEnd() && stream.ReadByte() == 1;
                    }
                }
            }
            else if (stream.ReadBoolean())
                this.LegendReplayId = stream.ReadLongLong();
            else
                this.ReengagementVictory = stream.ReadBoolean();
        }

        public override ServerMessageType GetMessageType()
        {
            return ServerMessageType.GAME_STATE_CALLBACK;
        }
    }
}