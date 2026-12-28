namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class BuilderBaseReplayStreamEntry : StreamEntry
    {
        private string m_value120;
        private string m_value152;
        private int m_replayShardId;
        private LogicLong m_replayId;
        private int m_value172;
        private string m_value136;
        private int m_value176;
        private int m_value168;
        private bool m_value112;

        public BuilderBaseReplayStreamEntry()
        {
            this.m_value120 = string.Empty;
            this.m_value152 = string.Empty;
            this.m_value136 = string.Empty;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_value120 = stream.ReadStringReference(900000);
            this.m_value152 = stream.ReadStringReference(900000);
            this.m_replayShardId = stream.ReadVInt();

            if (stream.ReadBoolean())
            {
                this.m_replayId = stream.ReadLong();
            }

            this.m_value172 = stream.ReadVInt();
            this.m_value136 = stream.ReadStringReference(900000);
            this.m_value176 = stream.ReadVInt();
            this.m_value168 = stream.ReadVInt();
            this.m_value112 = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteStringReference(this.m_value120);
            encoder.WriteStringReference(this.m_value152);
            encoder.WriteVInt(this.m_replayShardId);

            if (this.m_replayId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_replayId);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteVInt(this.m_value172);
            encoder.WriteStringReference(this.m_value136);
            encoder.WriteVInt(this.m_value176);
            encoder.WriteVInt(this.m_value168);
            encoder.WriteBoolean(this.m_value112);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_value120 = string.Empty;
            this.m_value152 = string.Empty;
            this.m_replayShardId = 0;
            this.m_replayId = null;
            this.m_value172 = 0;
            this.m_value136 = string.Empty;
            this.m_value176 = 0;
            this.m_value168 = 0;
            this.m_value112 = false;
        }

        /// <summary>v17.360.13: StreamItem::BuilderBaseReplay::init (0x10011F790) shows it as "Name".</summary>
        public void SetValue120(string value)
        {
            this.m_value120 = value;
        }

        /// <summary>The JSON of the LogicBattleLog. The client hides an entry without one.</summary>
        public void SetValue152(string value)
        {
            this.m_value152 = value;
        }

        public void SetReplayShardId(int value)
        {
            this.m_replayShardId = value;
        }

        public void SetReplayId(LogicLong value)
        {
            this.m_replayId = value;
        }

        /// <summary>The major, the minor and the content version for BattleLogItem::isReplayCompatibleWithCurrentVersion.</summary>
        public void SetVersion(int value168, int value172, int value176)
        {
            this.m_value168 = value168;
            this.m_value172 = value172;
            this.m_value176 = value176;
        }

        /// <summary>The text of the member who shares it.</summary>
        public void SetValue136(string value)
        {
            this.m_value136 = value;
        }

        /// <summary>True for the battle log of the attacker, false for the one of the defender.</summary>
        public void SetValue112(bool value)
        {
            this.m_value112 = value;
        }

        public override bool IsReactable()
        {
            return true;
        }

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.BUILDER_BASE_REPLAY;
        }
    }
}
