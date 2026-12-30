using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class AllianceGiftEntry : StreamEntry
	{
		private int m_itemsLeft;
		private int m_giftSize;
		private LogicArrayList<LogicLong> m_value104;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_itemsLeft = stream.ReadVInt();
			m_giftSize = stream.ReadVInt();

			int count = stream.ReadInt();

			if (count > 50)
			{
				Debugger.Error(string.Format("Number of collected players ({0}) is too high.", count));
			}

			m_value104 = null;

			if (count > 0)
			{
				m_value104 = new LogicArrayList<LogicLong>(count);

				for (int i = 0; i < count; i++)
				{
					m_value104.Add(stream.ReadLong());
				}
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_itemsLeft);
			encoder.WriteVInt(m_giftSize);

			if (m_value104 != null)
			{
				encoder.WriteInt(m_value104.Size());

				for (int i = 0; i < m_value104.Size(); i++)
				{
					encoder.WriteLong(m_value104[i]);
				}
			}
			else
			{
				encoder.WriteInt(0);
			}
		}

		public override void Destruct()
		{
			base.Destruct();

			m_itemsLeft = 0;
			m_giftSize = 0;
			m_value104 = null;
		}

		public int GetItemsLeft()
		{
			return m_itemsLeft;
		}

		public void SetItemsLeft(int value)
		{
			m_itemsLeft = value;
		}

		public int GetGiftSize()
		{
			return m_giftSize;
		}

		public void SetGiftSize(int value)
		{
			m_giftSize = value;
		}

		public LogicArrayList<LogicLong> GetValue104()
		{
			return m_value104;
		}

		public void SetValue104(LogicArrayList<LogicLong> value)
		{
			m_value104 = value;
		}

		public override bool IsReactable()
		{
			return true;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.ALLIANCE_GIFT;
		}

		public bool GetCanPlayerCollect(LogicLong avatarId)
		{
			return avatarId != null && !LogicLong.Equals(GetSenderAvatarId(), avatarId) && !HasPlayerCollected(avatarId);
		}

		public bool HasPlayerCollected(LogicLong avatarId)
		{
			if (avatarId != null && m_value104 != null)
			{
				for (int i = 0; i < m_value104.Size(); i++)
				{
					if (LogicLong.Equals(m_value104[i], avatarId))
					{
						return true;
					}
				}
			}

			return false;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

			if (baseObject == null)
			{
				Debugger.Error("AllianceGiftEntry::load base is NULL");
			}

			base.Load(baseObject);

			m_itemsLeft = jsonObject.GetJSONNumber("items_left").GetIntValue();
			m_giftSize = jsonObject.GetJSONNumber("gift_size").GetIntValue();

			LogicJSONArray collectedPlayersArray = jsonObject.GetJSONArray("collected_players");

			if (collectedPlayersArray != null)
			{
				m_value104 = new LogicArrayList<LogicLong>(collectedPlayersArray.Size());

				for (int i = 0; i < collectedPlayersArray.Size(); i++)
				{
					LogicJSONArray idArray = collectedPlayersArray.GetJSONArray(i);
					m_value104.Add(new LogicLong(idArray.GetJSONNumber(0).GetIntValue(), idArray.GetJSONNumber(1).GetIntValue()));
				}
			}
		}

		public override void Save(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = new LogicJSONObject();

			base.Save(baseObject);

			jsonObject.Put("base", baseObject);
			jsonObject.Put("items_left", new LogicJSONNumber(m_itemsLeft));
			jsonObject.Put("gift_size", new LogicJSONNumber(m_giftSize));

			if (m_value104 != null)
			{
				LogicJSONArray collectedPlayersArray = new LogicJSONArray(m_value104.Size());

				for (int i = 0; i < m_value104.Size(); i++)
				{
					LogicJSONArray idArray = new LogicJSONArray(2);

					idArray.Add(new LogicJSONNumber(m_value104[i].GetHigherInt()));
					idArray.Add(new LogicJSONNumber(m_value104[i].GetLowerInt()));

					collectedPlayersArray.Add(idArray);
				}

				jsonObject.Put("collected_players", collectedPlayersArray);
			}
		}
	}
}