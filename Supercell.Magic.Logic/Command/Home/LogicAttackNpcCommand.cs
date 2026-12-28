namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The player attacks a goblin village.</summary>
    public sealed class LogicAttackNpcCommand : LogicCommand
    {
        private LogicNpcData m_npcData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_npcData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.NPC) as LogicNpcData;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_npcData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ATTACK_NPC;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicAttackNpcCommand::execute (0x100823EFC)
            if (this.m_npcData == null)
            {
                return -2;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (level.GetState() != 1 || !playerAvatar.CanAttackNpc(this.m_npcData))
            {
                return -1;
            }

            playerAvatar.GetChangeListener().Slot984(this.m_npcData);
            level.GetGameListener().AttackNpcCommandExecuted();
            return 0;
        }
    }
}
