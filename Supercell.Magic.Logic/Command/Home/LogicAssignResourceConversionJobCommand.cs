namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicAssignResourceConversionJobCommand : LogicCommand
    {
        private int m_apprenticeType;
        private int m_targetResourceId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_apprenticeType = stream.ReadVInt();
            this.m_targetResourceId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_targetResourceId, 2))
                this.m_targetResourceId = 0;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_apprenticeType);
            encoder.WriteInt(this.m_targetResourceId);
        }

        public override int Execute(LogicLevel level)
        {
            LogicResourceData target = LogicDataTables.GetDataById(this.m_targetResourceId) as LogicResourceData;
            if (target == null)
                return -1;
            if (this.m_apprenticeType != 3 && this.m_apprenticeType != 4)
                return -12;
            if (level.GetVillageType() != 0)
                return -2;
            if (level.GetState() != 1)
                return -10;

            LogicVillagerApprenticeManager manager = level.GetVillagerApprenticeManager();
            if (manager == null)
                return -3;
            if (!(manager.GetApprentice(this.m_apprenticeType) is LogicAlchemistApprentice apprentice))
                return -4;
            int index = apprentice.GetLevel();
            if (index < 0)
                return -6;
            if (apprentice.GetState() != LogicVillagerApprentice.STATE_READY)
                return -5;

            LogicVillagerApprenticeData data = apprentice.GetData();
            LogicResourceData source = apprentice.GetSourceResource();
            int selected = apprentice.GetAmountSelected();
            int multiplier = data.GetMaxSourceResourceMultiplier(index);
            int sourceBase = data.GetMaxSourceResourceBase(source);
            int cost = multiplier * sourceBase / 100 * selected;
            if (cost < 100)
                return -12;
            if (source == null)
                return -7;
            if (source == target)
                return -8;
            if (sourceBase == 0)
                return -9;

            int targetBase = data.GetMaxTargetResourceBase(target);
            if (sourceBase < 1 || targetBase < 1 || selected < 1 || selected > 100 ||
                LogicResourceConversion.GetAmountSelected(apprentice, target) != selected)
                return -13;

            cost /= 100;
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            if (!avatar.HasEnoughResources(source, cost, true, this, false))
                return -11;

            if (source.IsPremiumCurrency())
            {
                avatar.UseDiamonds(cost);
                avatar.GetChangeListener().DiamondPurchaseMade(33, data.GetGlobalID(), 0, cost, level.GetVillageType());
            }
            else
            {
                avatar.CommodityCountChangeHelper(0, source, -cost);
            }

            int amount = data.GetResourceConvertionMultiplier(index) * targetBase / 100 * multiplier / 100 * selected / 100;
            avatar.CommodityCountChangeHelper(0, target, amount);
            apprentice.StartJob(data.GetBoostTimeSeconds(index), level);
            manager.StartCooldown(LogicDataTables.GetGlobals().GetVillagersCooldownTime());
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ASSIGN_RESOURCE_CONVERSION_JOB;
        }
    }
}
