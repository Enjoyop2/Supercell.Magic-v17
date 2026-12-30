using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class AllianceStreamEntryReactionSet
	{
		private LogicArrayList<AllianceStreamEntryReaction> m_reactions;

		public AllianceStreamEntryReactionSet()
		{
			m_reactions = new LogicArrayList<AllianceStreamEntryReaction>();
		}

		public void Decode(ByteStream stream)
		{
			m_reactions.Clear();

			for (int i = 0, count = stream.ReadVInt(); i < count; i++)
			{
				AllianceStreamEntryReaction reaction = new AllianceStreamEntryReaction();
				reaction.Decode(stream);
				m_reactions.Add(reaction);
			}
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(m_reactions.Size());

			for (int i = 0; i < m_reactions.Size(); i++)
			{
				m_reactions[i].Encode(encoder);
			}
		}

		public void Destruct()
		{
			m_reactions = new LogicArrayList<AllianceStreamEntryReaction>();
		}

		public LogicArrayList<AllianceStreamEntryReaction> GetReactions()
		{
			return m_reactions;
		}

		public bool SetReaction(LogicLong avatarId, int reactionType)
		{
			if (avatarId == null)
			{
				return false;
			}

			AllianceStreamEntryReaction reaction = null;

			for (int i = 0; i < m_reactions.Size(); i++)
			{
				if (LogicLong.Equals(avatarId, m_reactions[i].GetAvatarId()))
				{
					reaction = m_reactions[i];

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
				m_reactions.Add(reaction);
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

			for (int i = 0; i < m_reactions.Size(); i++)
			{
				if (LogicLong.Equals(avatarId, m_reactions[i].GetAvatarId()))
				{
					m_reactions[i].Destruct();
					m_reactions.Remove(i);

					return true;
				}
			}

			return false;
		}

		public int GetReactionType(LogicLong avatarId)
		{
			if (avatarId != null)
			{
				for (int i = 0; i < m_reactions.Size(); i++)
				{
					if (LogicLong.Equals(avatarId, m_reactions[i].GetAvatarId()))
					{
						return m_reactions[i].GetReactionType();
					}
				}
			}

			return -1;
		}

		public int GetReactionCount(int reactionType)
		{
			int count = 0;

			for (int i = 0; i < m_reactions.Size(); i++)
			{
				if (m_reactions[i].GetReactionType() == reactionType)
				{
					count += 1;
				}
			}

			return count;
		}

		public LogicJSONArray Save()
		{
			LogicJSONArray jsonArray = new LogicJSONArray(m_reactions.Size());

			for (int i = 0; i < m_reactions.Size(); i++)
			{
				LogicLong avatarId = m_reactions[i].GetAvatarId();

				if (avatarId != null)
				{
					LogicJSONArray reactionArray = new LogicJSONArray(3);

					reactionArray.Add(new LogicJSONNumber(avatarId.GetHigherInt()));
					reactionArray.Add(new LogicJSONNumber(avatarId.GetLowerInt()));
					reactionArray.Add(new LogicJSONNumber(m_reactions[i].GetReactionType()));

					jsonArray.Add(reactionArray);
				}
			}

			return jsonArray;
		}

		public void Load(LogicJSONArray jsonArray)
		{
			m_reactions.Clear();

			for (int i = 0; i < jsonArray.Size(); i++)
			{
				LogicJSONArray reactionArray = jsonArray.GetJSONArray(i);

				SetReaction(new LogicLong(reactionArray.GetJSONNumber(0).GetIntValue(), reactionArray.GetJSONNumber(1).GetIntValue()),
								 reactionArray.GetJSONNumber(2).GetIntValue());
			}
		}
	}
}