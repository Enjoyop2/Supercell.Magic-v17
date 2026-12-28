namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Gives up a super licence. Its super troops leave the army and the training queue.</summary>
    public sealed class LogicCancelSuperLicenceCommand : LogicCommand
    {
        private LogicSuperLicenceData m_licenceData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_licenceData = (LogicSuperLicenceData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.SUPER_LICENCE);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_licenceData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CANCEL_SUPER_LICENCE;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicCancelSuperLicenceCommand::execute (0x1008416A8)
            if (!level.GetSuperLicencesManager().HasActiveLicence(this.m_licenceData))
            {
                return -1;
            }

            level.GetSuperLicencesManager().RemoveLicence(this.m_licenceData);

            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
            LogicCombatItemData data = this.m_licenceData.GetReplacement();
            int unitCount = homeOwnerAvatar.GetUnitCount(data);

            if (unitCount > 0)
            {
                homeOwnerAvatar.CommodityCountChangeHelper(0, data, -unitCount);
                level.GetComponentManagerById(0).DivideAvatarUnitsToStorages(0);
            }

            LogicUnitProduction production = level.GetGameObjectManagerAt(0).GetUnitProduction(data.GetProductionQueueType());

            while (production.IsInQueue(data))
            {
                production.RemoveUnit(data, -1);
            }

            return 0;
        }
    }
}
