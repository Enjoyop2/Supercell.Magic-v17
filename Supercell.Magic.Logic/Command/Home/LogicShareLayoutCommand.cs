namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Cooldown;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>Asks for a link to a layout.</summary>
    public sealed class LogicShareLayoutCommand : LogicCommand
    {
        private int m_layoutId;
        private bool m_draft;
        private int m_villageType;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_layoutId = stream.ReadVInt();
            this.m_draft = stream.ReadBoolean();
            this.m_villageType = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_layoutId);
            encoder.WriteBoolean(this.m_draft);
            encoder.WriteVInt(this.m_villageType);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SHARE_LAYOUT;
        }

        public override bool IsCapitalDistrictEditModeCommand()
        {
            return true;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicShareLayoutCommand::execute (0x10090A0DC)
            LogicVariableData variableData = LogicDataTables.GetVariableByName("MaxLayoutShareRequestsPerHour", null);
            int requestsPerHour = LogicMath.Clamp(level.GetPlayerAvatar().GetVariable(variableData), 5, 100);
            LogicCooldownManager cooldownManager = level.GetCooldownManager();

            if (cooldownManager.GetCooldownSeconds(variableData.GetGlobalID()) >= 3600)
            {
                return -1;
            }

            if (this.m_villageType < 0 || this.m_villageType > 1)
            {
                return -2;
            }

            if (this.m_layoutId < 0 || this.m_layoutId > 12)
            {
                return -3;
            }

            if (!LogicGamePlayUtil.IsValidLayout(level, this.m_villageType, this.m_layoutId, false))
            {
                return -4;
            }

            LogicCooldown cooldown = cooldownManager.GetCooldown(variableData.GetGlobalID());
            int seconds = (int) (1.0 / requestsPerHour * 3600.0);

            if (cooldown != null)
            {
                cooldown.ExtendTime(seconds);
            }
            else
            {
                cooldownManager.AddCooldown(variableData.GetGlobalID(), seconds);
            }

            level.GetGameListener().LayoutShareCodeRequested(this.m_villageType, this.m_layoutId, this.m_draft, level.GetValue1296());
            return 0;
        }
    }
}
