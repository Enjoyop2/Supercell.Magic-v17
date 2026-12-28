namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>Remembers the newest defence of the Builder Base whose reward the player has collected.</summary>
    public sealed class LogicSetBuilderBaseDefensesSeenCommand : LogicCommand
    {
        // Rows of variables.csv.
        private const int DEFENSE_REWARD_COLLECTED_ID_HIGH = 119;
        private const int DEFENSE_REWARD_COLLECTED_ID_LOW = 120;

        private LogicLong m_id;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_id = stream.ReadLong();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteLong(this.m_id);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_BUILDER_BASE_DEFENSES_SEEN;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetBuilderBaseDefensesSeenCommand::execute (0x1008E71C8)
            if (level.GetState() != 1)
            {
                return -1;
            }

            if (level.GetVillageType() != 1)
            {
                return -2;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicLong collectedId = new LogicLong(playerAvatar.GetVariableById(LogicSetBuilderBaseDefensesSeenCommand.DEFENSE_REWARD_COLLECTED_ID_HIGH),
                                                 playerAvatar.GetVariableById(LogicSetBuilderBaseDefensesSeenCommand.DEFENSE_REWARD_COLLECTED_ID_LOW));

            if ((long) collectedId <= (long) this.m_id)
            {
                playerAvatar.SetVariableById(LogicSetBuilderBaseDefensesSeenCommand.DEFENSE_REWARD_COLLECTED_ID_LOW, this.m_id.GetLowerInt());
                playerAvatar.SetVariableById(LogicSetBuilderBaseDefensesSeenCommand.DEFENSE_REWARD_COLLECTED_ID_HIGH, this.m_id.GetHigherInt());
                level.GetGameObjectManager().GetLootCart()?.GetListener().RefreshState();
            }

            return 0;
        }
    }
}
