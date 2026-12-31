namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicBuyMultipleResourcesCommand : LogicCommand
    {

        private readonly LogicArrayList<LogicDataSlot> m_resources;
        private LogicCommand m_command;

        public LogicBuyMultipleResourcesCommand()
        {
            this.m_resources = new LogicArrayList<LogicDataSlot>();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_resources.Clear();
            int count = stream.ReadVInt();

            if (count > (long) (stream.GetLength() - stream.GetOffset()) * 8)
            {
                Debugger.Error("Too many items in array decode, var:m_resources");
            }

            for (int i = 0; i < count; i++)
            {
                if (stream.ReadBoolean())
                {
                    LogicDataSlot slot = new LogicDataSlot(null, 0);
                    slot.Decode(stream);
                    this.m_resources.Add(slot);
                }
                else
                {
                    this.m_resources.Add(null);
                }
            }

            this.m_command = stream.ReadBoolean() ? LogicCommandManager.DecodeCommand(stream) : null;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_resources.Size());

            for (int i = 0; i < this.m_resources.Size(); i++)
            {
                encoder.WriteBoolean(this.m_resources[i] != null);
                this.m_resources[i]?.Encode(encoder);
            }

            encoder.WriteBoolean(this.m_command != null);

            if (this.m_command != null)
            {
                LogicCommandManager.EncodeCommand(encoder, this.m_command);
            }
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUY_MULTIPLE_RESOURCES;
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicArrayList<LogicResourceData> fullResources = new LogicArrayList<LogicResourceData>();
            int totalCost = 0;

            for (int i = 0; i < this.m_resources.Size(); i++)
            {
                LogicResourceData resourceData = this.m_resources[i]?.GetData() as LogicResourceData;

                if (resourceData == null || !resourceData.IsNormalResource())
                {
                    return -2;
                }

                int count = this.m_resources[i].GetCount();
                if (count < 0)
                {
                    return -3;
                }

                totalCost += LogicGamePlayUtil.GetResourceDiamondCost(count, resourceData, level);

                if (playerAvatar.GetUnusedResourceCap(resourceData) < count)
                {
                    fullResources.Add(resourceData);
                }
            }

            if (fullResources.Size() > 0)
            {
                if (fullResources.Size() == 1)
                {
                    level.GetGameListener().NotEnoughResourceStorage(fullResources[0]);
                }
                else
                {
                    level.GetGameListener().NotEnoughResourceStorageGeneric();
                }

                return -4;
            }

            if (!playerAvatar.HasEnoughDiamonds(totalCost, true, level))
            {
                return -1;
            }

            playerAvatar.UseDiamonds(totalCost);

            for (int i = 0; i < this.m_resources.Size(); i++)
            {
                LogicResourceData resourceData = (LogicResourceData) this.m_resources[i].GetData();
                int count = this.m_resources[i].GetCount();

                playerAvatar.GetChangeListener().DiamondPurchaseMade(5, resourceData.GetGlobalID(), count, LogicGamePlayUtil.GetResourceDiamondCost(count, resourceData, level), level.GetVillageType());
                playerAvatar.CommodityCountChangeHelper(0, resourceData, count);
            }

            if (this.m_command == null)
            {
                level.GetGameListener().ResourcesBought(this.m_resources);
            }
            else if ((int) this.m_command.GetCommandType() >= 5000 && (int) this.m_command.GetCommandType() < 7000)
            {
                this.m_command.Execute(level);
            }

            return 0;
        }
    }
}
