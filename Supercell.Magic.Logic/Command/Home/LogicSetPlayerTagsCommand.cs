namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>Sets the tags that describe the player.</summary>
    public sealed class LogicSetPlayerTagsCommand : LogicCommand
    {
        private LogicArrayList<LogicData> m_tags;

        public override void Decode(ByteStream stream)
        {
            int count = LogicMath.Min(stream.ReadByte(), LogicDataTables.GetGlobals().GetClanTagCount());

            this.m_tags = new LogicArrayList<LogicData>();

            for (int i = 0; i < count; i++)
            {
                LogicData tag = ByteStreamHelper.ReadDataReference(stream, LogicDataType.PLAYER_TAG);

                if (tag != null)
                {
                    this.m_tags.Add(tag);
                }
            }

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            int count = LogicMath.Min(this.m_tags.Size(), LogicDataTables.GetGlobals().GetClanTagCount());

            encoder.WriteByte((byte) count);

            for (int i = 0; i < count; i++)
            {
                ByteStreamHelper.WriteDataReference(encoder, this.m_tags[i]);
            }

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_PLAYER_TAGS;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetPlayerTagsCommand::execute (0x1008FAE48)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            LogicArrayList<LogicData> tags = new LogicArrayList<LogicData>();

            for (int i = 0; i < this.m_tags.Size() && tags.Size() < LogicDataTables.GetGlobals().GetClanTagCount(); i++)
            {
                if (tags.IndexOf(this.m_tags[i]) == -1)
                {
                    tags.Add(this.m_tags[i]);
                }
            }

            LogicArrayList<LogicData> currentTags = playerAvatar.GetPlayerTags();
            bool changed = tags.Size() != currentTags.Size();

            for (int i = 0; i < tags.Size() && !changed; i++)
            {
                changed = tags[i] != currentTags[i];
            }

            if (!changed)
            {
                return -2;
            }

            playerAvatar.SetPlayerTags(tags);
            playerAvatar.GetChangeListener().Slot1008(tags);
            level.GetGameListener().OnPlayerTagsChanged();
            return 0;
        }
    }
}
