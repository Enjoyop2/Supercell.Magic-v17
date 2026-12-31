namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class AllianceStreamEntryReactionSet
    {
        private LogicArrayList<AllianceStreamEntryReaction> m_reactions;

        public AllianceStreamEntryReactionSet()
        {
            this.m_reactions = new LogicArrayList<AllianceStreamEntryReaction>();
        }

        public void Decode(ByteStream stream)
        {
            this.m_reactions.Clear();

            for (int i = 0, count = stream.ReadVInt(); i < count; i++)
            {
                AllianceStreamEntryReaction reaction = new AllianceStreamEntryReaction();
                reaction.Decode(stream);
                this.m_reactions.Add(reaction);
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_reactions.Size());

            for (int i = 0; i < this.m_reactions.Size(); i++)
            {
                this.m_reactions[i].Encode(encoder);
            }
        }

        public void Destruct()
        {
            this.m_reactions = new LogicArrayList<AllianceStreamEntryReaction>();
        }

        public LogicArrayList<AllianceStreamEntryReaction> GetReactions()
        {
            return this.m_reactions;
        }

        public bool SetReaction(LogicLong avatarId, int reactionType)
        {
            if (avatarId == null)
            {
                return false;
            }

            AllianceStreamEntryReaction reaction = null;

            for (int i = 0; i < this.m_reactions.Size(); i++)
            {
                if (LogicLong.Equals(avatarId, this.m_reactions[i].GetAvatarId()))
                {
                    reaction = this.m_reactions[i];

                    if (reaction.GetReactionType() == reactionType)
                    {
                        return false;
                    }

                    break;
                }
            }

            if (reaction == null)
            {
                reaction = new AllianceStreamEntryReaction();
                reaction.SetAvatarId(avatarId.Clone());
                this.m_reactions.Add(reaction);
            }

            reaction.SetReactionType(reactionType);

            return true;
        }

        public bool RemoveReaction(LogicLong avatarId)
        {
            if (avatarId == null)
            {
                return false;
            }

            for (int i = 0; i < this.m_reactions.Size(); i++)
            {
                if (LogicLong.Equals(avatarId, this.m_reactions[i].GetAvatarId()))
                {
                    this.m_reactions[i].Destruct();
                    this.m_reactions.Remove(i);

                    return true;
                }
            }

            return false;
        }

        public int GetReactionType(LogicLong avatarId)
        {
            if (avatarId != null)
            {
                for (int i = 0; i < this.m_reactions.Size(); i++)
                {
                    if (LogicLong.Equals(avatarId, this.m_reactions[i].GetAvatarId()))
                    {
                        return this.m_reactions[i].GetReactionType();
                    }
                }
            }

            return -1;
        }

        public int GetReactionCount(int reactionType)
        {
            int count = 0;

            for (int i = 0; i < this.m_reactions.Size(); i++)
            {
                if (this.m_reactions[i].GetReactionType() == reactionType)
                {
                    count += 1;
                }
            }

            return count;
        }

        public LogicJSONArray Save()
        {
            LogicJSONArray jsonArray = new LogicJSONArray(this.m_reactions.Size());

            for (int i = 0; i < this.m_reactions.Size(); i++)
            {
                LogicLong avatarId = this.m_reactions[i].GetAvatarId();

                if (avatarId != null)
                {
                    LogicJSONArray reactionArray = new LogicJSONArray(3);

                    reactionArray.Add(new LogicJSONNumber(avatarId.GetHigherInt()));
                    reactionArray.Add(new LogicJSONNumber(avatarId.GetLowerInt()));
                    reactionArray.Add(new LogicJSONNumber(this.m_reactions[i].GetReactionType()));

                    jsonArray.Add(reactionArray);
                }
            }

            return jsonArray;
        }

        public void Load(LogicJSONArray jsonArray)
        {
            this.m_reactions.Clear();

            for (int i = 0; i < jsonArray.Size(); i++)
            {
                LogicJSONArray reactionArray = jsonArray.GetJSONArray(i);

                this.SetReaction(new LogicLong(reactionArray.GetJSONNumber(0).GetIntValue(), reactionArray.GetJSONNumber(1).GetIntValue()),
                                 reactionArray.GetJSONNumber(2).GetIntValue());
            }
        }
    }
}
