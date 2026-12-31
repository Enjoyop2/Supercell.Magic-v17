namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class AllianceGiftEntry : StreamEntry
    {
        private int m_itemsLeft;
        private int m_giftSize;
        private LogicArrayList<LogicLong> m_collectedPlayerIds;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_itemsLeft = stream.ReadVInt();
            this.m_giftSize = stream.ReadVInt();

            int count = stream.ReadInt();

            if (count > 50)
            {
                Debugger.Error(string.Format("Number of collected players ({0}) is too high.", count));
            }

            this.m_collectedPlayerIds = null;

            if (count > 0)
            {
                this.m_collectedPlayerIds = new LogicArrayList<LogicLong>(count);

                for (int i = 0; i < count; i++)
                {
                    this.m_collectedPlayerIds.Add(stream.ReadLong());
                }
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_itemsLeft);
            encoder.WriteVInt(this.m_giftSize);

            if (this.m_collectedPlayerIds != null)
            {
                encoder.WriteInt(this.m_collectedPlayerIds.Size());

                for (int i = 0; i < this.m_collectedPlayerIds.Size(); i++)
                {
                    encoder.WriteLong(this.m_collectedPlayerIds[i]);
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

            this.m_itemsLeft = 0;
            this.m_giftSize = 0;
            this.m_collectedPlayerIds = null;
        }

        public int GetItemsLeft()
        {
            return this.m_itemsLeft;
        }

        public void SetItemsLeft(int value)
        {
            this.m_itemsLeft = value;
        }

        public int GetGiftSize()
        {
            return this.m_giftSize;
        }

        public void SetGiftSize(int value)
        {
            this.m_giftSize = value;
        }

        public LogicArrayList<LogicLong> GetCollectedPlayerIds()
        {
            return this.m_collectedPlayerIds;
        }

        public void SetCollectedPlayerIds(LogicArrayList<LogicLong> value)
        {
            this.m_collectedPlayerIds = value;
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
            return avatarId != null && !LogicLong.Equals(this.GetSenderAvatarId(), avatarId) && !this.HasPlayerCollected(avatarId);
        }

        public bool HasPlayerCollected(LogicLong avatarId)
        {
            if (avatarId != null && this.m_collectedPlayerIds != null)
            {
                for (int i = 0; i < this.m_collectedPlayerIds.Size(); i++)
                {
                    if (LogicLong.Equals(this.m_collectedPlayerIds[i], avatarId))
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

            this.m_itemsLeft = jsonObject.GetJSONNumber("items_left").GetIntValue();
            this.m_giftSize = jsonObject.GetJSONNumber("gift_size").GetIntValue();

            LogicJSONArray collectedPlayersArray = jsonObject.GetJSONArray("collected_players");

            if (collectedPlayersArray != null)
            {
                this.m_collectedPlayerIds = new LogicArrayList<LogicLong>(collectedPlayersArray.Size());

                for (int i = 0; i < collectedPlayersArray.Size(); i++)
                {
                    LogicJSONArray idArray = collectedPlayersArray.GetJSONArray(i);
                    this.m_collectedPlayerIds.Add(new LogicLong(idArray.GetJSONNumber(0).GetIntValue(), idArray.GetJSONNumber(1).GetIntValue()));
                }
            }
        }

        public override void Save(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = new LogicJSONObject();

            base.Save(baseObject);

            jsonObject.Put("base", baseObject);
            jsonObject.Put("items_left", new LogicJSONNumber(this.m_itemsLeft));
            jsonObject.Put("gift_size", new LogicJSONNumber(this.m_giftSize));

            if (this.m_collectedPlayerIds != null)
            {
                LogicJSONArray collectedPlayersArray = new LogicJSONArray(this.m_collectedPlayerIds.Size());

                for (int i = 0; i < this.m_collectedPlayerIds.Size(); i++)
                {
                    LogicJSONArray idArray = new LogicJSONArray(2);

                    idArray.Add(new LogicJSONNumber(this.m_collectedPlayerIds[i].GetHigherInt()));
                    idArray.Add(new LogicJSONNumber(this.m_collectedPlayerIds[i].GetLowerInt()));

                    collectedPlayersArray.Add(idArray);
                }

                jsonObject.Put("collected_players", collectedPlayersArray);
            }
        }
    }
}