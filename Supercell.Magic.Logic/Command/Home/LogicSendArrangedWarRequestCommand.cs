namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicSendArrangedWarRequestCommand : LogicCommand
    {
        private LogicArrayList<LogicLong> m_excludedPlayerIds;
        private LogicArrayList<LogicLong> m_includedPlayerIds;
        private LogicLong m_enemyClanId;
        private LogicData m_battleModifier;

        private string m_message;

        private int m_timeId1;
        private int m_timeId2;
        private int m_value56;

        public LogicSendArrangedWarRequestCommand()
        {
            this.m_excludedPlayerIds = new LogicArrayList<LogicLong>();
            this.m_includedPlayerIds = new LogicArrayList<LogicLong>();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_excludedPlayerIds = LogicStartAllianceWarCommand.DecodePlayerIds(stream, "Number of excluded players ({0}) is too high.");
            this.m_includedPlayerIds = LogicStartAllianceWarCommand.DecodePlayerIds(stream, "Number of included players ({0}) is too high.");
            this.m_enemyClanId = stream.ReadLong();
            this.m_timeId1 = stream.ReadInt();
            this.m_timeId2 = stream.ReadInt();
            this.m_value56 = stream.ReadInt();
            this.m_message = stream.ReadString(900000);
            this.m_battleModifier = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            LogicStartAllianceWarCommand.EncodePlayerIds(encoder, this.m_excludedPlayerIds);
            LogicStartAllianceWarCommand.EncodePlayerIds(encoder, this.m_includedPlayerIds);
            encoder.WriteLong(this.m_enemyClanId);
            encoder.WriteInt(this.m_timeId1);
            encoder.WriteInt(this.m_timeId2);
            encoder.WriteInt(this.m_value56);
            encoder.WriteString(this.m_message);
            ByteStreamHelper.WriteDataReference(encoder, this.m_battleModifier);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SEND_ARRANGED_WAR_REQUEST;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_excludedPlayerIds = null;
            this.m_includedPlayerIds = null;
            this.m_enemyClanId = null;
            this.m_battleModifier = null;
            this.m_message = null;
        }

        public override int Execute(LogicLevel level)
        {
            if (LogicStartAllianceWarCommand.HasTooManyPlayerIds(this.m_excludedPlayerIds, this.m_includedPlayerIds))
            {
                return -1;
            }

            if (this.m_enemyClanId == null)
            {
                return -4;
            }

            if (this.m_value56 != 1 && this.m_value56 != 2)
            {
                return -5;
            }

            if (this.m_battleModifier != null && !level.GetLiveGlobalManager().IsHardModeForWarEnabled())
            {
                return -6;
            }

            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

            if (!homeOwnerAvatar.IsInAlliance())
            {
                return -2;
            }

            if (homeOwnerAvatar.GetAllianceRole() != LogicAvatarAllianceRole.LEADER && homeOwnerAvatar.GetAllianceRole() != LogicAvatarAllianceRole.CO_LEADER)
            {
                return -3;
            }

            LogicBuilding allianceCastle = level.GetGameObjectManagerAt(0).GetAllianceCastle();

            if (allianceCastle == null)
            {
                return -4;
            }

            LogicBunkerComponent bunkerComponent = allianceCastle.GetBunkerComponent();

            if (bunkerComponent == null || bunkerComponent.GetArrangedWarCooldownTime() != 0)
            {
                return -5;
            }

            bunkerComponent.StartArrangedWarCooldownTime();
            homeOwnerAvatar.GetChangeListener().StartArrangedWar(this.m_excludedPlayerIds, this.m_includedPlayerIds, this.m_enemyClanId, this.m_message,
                                                                 this.m_timeId1, this.m_timeId2, this.m_value56, this.m_battleModifier);
            return 0;
        }
    }
}