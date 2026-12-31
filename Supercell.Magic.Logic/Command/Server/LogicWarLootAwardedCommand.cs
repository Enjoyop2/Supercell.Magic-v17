namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class LogicWarLootAwardedCommand : LogicServerCommand
    {
        private LogicLong m_warInstanceId;

        private int m_goldCount;
        private int m_elixirCount;
        private int m_darkElixirCount;
        private int m_commonOreCount;
        private int m_rareOreCount;
        private int m_epicOreCount;
        private int m_arrangedWar;

        public void SetWarInstanceId(LogicLong value) => this.m_warInstanceId = value;

        public void SetGoldCount(int value) => this.m_goldCount = value;

        public void SetElixirCount(int value) => this.m_elixirCount = value;

        public void SetDarkElixirCount(int value) => this.m_darkElixirCount = value;

        public void SetCommonOreCount(int value) => this.m_commonOreCount = value;

        public void SetRareOreCount(int value) => this.m_rareOreCount = value;

        public void SetEpicOreCount(int value) => this.m_epicOreCount = value;

        public void SetArrangedWar(int value) => this.m_arrangedWar = value;

        public override void Decode(ByteStream stream)
        {
            this.m_goldCount = stream.ReadInt();
            this.m_elixirCount = stream.ReadInt();
            this.m_darkElixirCount = stream.ReadInt();
            this.m_commonOreCount = stream.ReadInt();
            this.m_rareOreCount = stream.ReadInt();
            this.m_epicOreCount = stream.ReadInt();
            this.m_arrangedWar = stream.ReadInt();

            if (stream.ReadBoolean())
            {
                this.m_warInstanceId = stream.ReadLong();
            }

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_goldCount);
            encoder.WriteInt(this.m_elixirCount);
            encoder.WriteInt(this.m_darkElixirCount);
            encoder.WriteInt(this.m_commonOreCount);
            encoder.WriteInt(this.m_rareOreCount);
            encoder.WriteInt(this.m_epicOreCount);
            encoder.WriteInt(this.m_arrangedWar);
            encoder.WriteBoolean(this.m_warInstanceId != null);

            if (this.m_warInstanceId != null)
            {
                encoder.WriteLong(this.m_warInstanceId);
            }

            base.Encode(encoder);
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar != null && this.m_warInstanceId != null &&
                playerAvatar.AwardWarLoot(this.m_goldCount, this.m_elixirCount, this.m_darkElixirCount, this.m_commonOreCount, this.m_rareOreCount, this.m_epicOreCount,
                                          this.m_arrangedWar, this.m_warInstanceId.Clone()))
            {
                playerAvatar.DeliverWarLoot(level);
                level.GetGameListener().WarLootAwarded();
                return 0;
            }

            return -1;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.WAR_LOOT_AWARDED;
        }
    }
}