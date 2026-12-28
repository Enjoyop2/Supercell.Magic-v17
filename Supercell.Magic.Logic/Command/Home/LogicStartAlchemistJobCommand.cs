namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicStartAlchemistJobCommand : LogicCommand
    {
        private LogicResourceData m_resourceData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_resourceData = (LogicResourceData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.RESOURCE);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_resourceData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.START_ALCHEMIST_JOB;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_resourceData = null;
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_resourceData == null)
            {
                return -1;
            }

            if (level.GetVillageType() != 0)
            {
                return -2;
            }

            if (level.GetState() != 1)
            {
                return -10;
            }

            LogicAlchemistApprentice apprentice = (LogicAlchemistApprentice) level.GetVillagerApprenticeManager().GetApprentice(LogicVillagerApprenticeData.TYPE_ALCHEMIST);

            if (apprentice == null)
            {
                return -4;
            }

            if (apprentice.GetState() != LogicVillagerApprentice.STATE_READY)
            {
                return -5;
            }

            if (apprentice.GetLevel() < 0)
            {
                return -6;
            }

            LogicVillagerApprenticeData data = apprentice.GetData();
            LogicResourceData sourceResource = apprentice.GetSourceResource();

            if (sourceResource == null)
            {
                return -7;
            }

            if (sourceResource == this.m_resourceData)
            {
                return -8;
            }

            int maxSourceResource = data.GetMaxSourceResourceBase(sourceResource);

            if (maxSourceResource == 0)
            {
                return -9;
            }

            int apprenticeLevel = apprentice.GetLevel();
            int sourceMultiplier = data.GetMaxSourceResourceMultiplier(apprenticeLevel);
            int cost = sourceMultiplier * maxSourceResource / 100 * apprentice.GetAmountSelected();

            if (cost < 100)
            {
                return -10;
            }

            cost /= 100;

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (!playerAvatar.HasEnoughResources(sourceResource, cost, true, this, false))
            {
                return -11;
            }

            playerAvatar.CommodityCountChangeHelper(0, sourceResource, -cost);

            int maxTargetResource = data.GetResourceConvertionMultiplier(apprenticeLevel) * data.GetMaxTargetResourceBase(this.m_resourceData) / 100;
            int count = maxTargetResource * sourceMultiplier / 100 * apprentice.GetAmountSelected() / 100;

            playerAvatar.CommodityCountChangeHelper(0, this.m_resourceData, count);
            apprentice.StartJob(data.GetBoostTimeSeconds(apprenticeLevel), level);
            level.GetVillagerApprenticeManager().StartCooldown(LogicDataTables.GetGlobals().GetVillagersCooldownTime());
            return 0;
        }
    }
}
