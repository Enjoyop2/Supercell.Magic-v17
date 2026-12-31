namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicExecuteDeliveryCommand : LogicCommand
    {
        private LogicDeliveryEntry m_deliveryEntry;

        public override void Destruct()
        {
            base.Destruct();

            if (this.m_deliveryEntry != null)
            {
                this.m_deliveryEntry.Destruct();
                this.m_deliveryEntry = null;
            }
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_deliveryEntry = DeliveryEntryFactory.CreateByType(stream.ReadInt());
            this.m_deliveryEntry?.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_deliveryEntry?.GetDeliveryEntryType() ?? 0);
            this.m_deliveryEntry?.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.EXECUTE_DELIVERY;
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_deliveryEntry == null)
            {
                return -4;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            if (!LogicLong.Equals(this.m_deliveryEntry.GetAvatarId(), playerAvatar.GetId()))
            {
                return -5;
            }

            LogicDeliveryEntry deliveryEntry = level.GetGameListener().CanDeliver(this.m_deliveryEntry);

            if (deliveryEntry == null)
            {
                return -3;
            }

            LogicDeliveryResult result = new LogicDeliveryResult();

            deliveryEntry.Deliver(level, result);
            level.GetGameListener().Delivered(deliveryEntry, result);
            return 0;
        }
    }
}
