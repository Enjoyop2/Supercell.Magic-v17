namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicAcceptArrangedWarCommand : LogicCommand
    {
        private LogicArrayList<LogicLong> m_includedPlayerIds;
        private LogicLong m_enemyAllianceId;
        private LogicLong m_streamEntryId;
        private LogicData m_battleModifierData;
        private LogicArrayList<LogicLong> m_excludedPlayerIds;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_battleModifierData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER) as LogicData;

            this.m_excludedPlayerIds = null;

            if (stream.ReadBoolean())
            {
                int count = stream.ReadVInt();

                // Each slot has a presence bit.
                if (count > (long) (stream.GetLength() - stream.GetOffset()) * 8)
                {
                    Debugger.Error("Too many items in array decode, var:tmpvar__21");
                }

                this.m_excludedPlayerIds = new LogicArrayList<LogicLong>();

                for (int i = 0; i < count; i++)
                {
                    this.m_excludedPlayerIds.Add(stream.ReadBoolean() ? stream.ReadLong() : null);
                }
            }

            this.m_includedPlayerIds = null;

            if (stream.ReadBoolean())
            {
                int count = stream.ReadVInt();

                if (count > (long) (stream.GetLength() - stream.GetOffset()) * 8)
                {
                    Debugger.Error("Too many items in array decode, var:tmpvar__6");
                }

                this.m_includedPlayerIds = new LogicArrayList<LogicLong>();

                for (int i = 0; i < count; i++)
                {
                    this.m_includedPlayerIds.Add(stream.ReadBoolean() ? stream.ReadLong() : null);
                }
            }

            this.m_enemyAllianceId = stream.ReadBoolean() ? stream.ReadLong() : null;

            this.m_streamEntryId = stream.ReadBoolean() ? stream.ReadLong() : null;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_battleModifierData);

            encoder.WriteBoolean(this.m_excludedPlayerIds != null);

            if (this.m_excludedPlayerIds != null)
            {
                encoder.WriteVInt(this.m_excludedPlayerIds.Size());

                for (int i = 0; i < this.m_excludedPlayerIds.Size(); i++)
                {
                    encoder.WriteBoolean(this.m_excludedPlayerIds[i] != null);

                    if (this.m_excludedPlayerIds[i] != null)
                    {
                        encoder.WriteLong(this.m_excludedPlayerIds[i]);
                    }
                }
            }

            encoder.WriteBoolean(this.m_includedPlayerIds != null);

            if (this.m_includedPlayerIds != null)
            {
                encoder.WriteVInt(this.m_includedPlayerIds.Size());

                for (int i = 0; i < this.m_includedPlayerIds.Size(); i++)
                {
                    encoder.WriteBoolean(this.m_includedPlayerIds[i] != null);

                    if (this.m_includedPlayerIds[i] != null)
                    {
                        encoder.WriteLong(this.m_includedPlayerIds[i]);
                    }
                }
            }

            encoder.WriteBoolean(this.m_enemyAllianceId != null);

            if (this.m_enemyAllianceId != null)
            {
                encoder.WriteLong(this.m_enemyAllianceId);
            }

            encoder.WriteBoolean(this.m_streamEntryId != null);

            if (this.m_streamEntryId != null)
            {
                encoder.WriteLong(this.m_streamEntryId);
            }
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ACCEPT_ARRANGED_WAR;
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_excludedPlayerIds != null && this.m_excludedPlayerIds.Size() > LogicDataTables.GetGlobals().GetWarMaxExcludeMembers() ||
                this.m_includedPlayerIds != null && this.m_includedPlayerIds.Size() > 50)
            {
                level.GetGameListener().StartAllianceWarFailed(3);
                return -1;
            }

            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

            if (!homeOwnerAvatar.IsInAlliance())
            {
                level.GetGameListener().StartAllianceWarFailed(5);
                return -2;
            }

            LogicAvatarAllianceRole allianceRole = homeOwnerAvatar.GetAllianceRole();

            if (allianceRole != LogicAvatarAllianceRole.CO_LEADER && allianceRole != LogicAvatarAllianceRole.LEADER)
            {
                level.GetGameListener().StartAllianceWarFailed(1);
                return -3;
            }

            homeOwnerAvatar.GetChangeListener().AcceptArrangedWar(this.m_excludedPlayerIds, this.m_includedPlayerIds, this.m_enemyAllianceId, this.m_streamEntryId, this.m_battleModifierData);
            level.GetGameListener().StartArrangedWar();
            return 0;
        }
    }
}
