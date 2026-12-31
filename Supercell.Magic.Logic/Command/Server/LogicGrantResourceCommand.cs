namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicGrantResourceCommand : LogicServerCommand
    {
        private int m_resourceAmount;

        public override void Decode(ByteStream stream)
        {
            this.m_resourceAmount = stream.ReadInt();
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_resourceAmount);
            base.Encode(encoder);
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_resourceAmount < 1)
                return -1;

            LogicClientAvatar avatar = level.GetPlayerAvatar();
            if (avatar == null)
                return -2;

            // Variable 209 includes overflow.
            LogicResourceData prestige = (LogicResourceData) LogicDataTables.GetDataById(3000030, LogicDataType.RESOURCE);
            int before = avatar.GetResourceCount(prestige);
            avatar.SetVariableById(209, avatar.GetVariableById(209) + this.m_resourceAmount);
            avatar.CommodityCountChangeHelper(0, prestige, this.m_resourceAmount, source: 5);
            if (avatar.GetResourceCount(prestige) > before)
                level.GetGameListener()?.ResourceGranted();
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.GRANT_RESOURCE;
        }
    }
}
