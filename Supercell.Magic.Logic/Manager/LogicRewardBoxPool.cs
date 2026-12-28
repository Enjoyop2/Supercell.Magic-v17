namespace Supercell.Magic.Logic.Manager
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicRewardBoxPool: how many of each chest are left in a pool.</summary>
    public class LogicRewardBoxPool
    {
        private string m_poolId;

        private readonly Dictionary<string, int> m_boxes = new Dictionary<string, int>();

        public LogicRewardBoxPool()
        {
        }

        public LogicRewardBoxPool(string poolId)
        {
            this.m_poolId = poolId;
        }

        public Dictionary<string, int> GetBoxes()
        {
            return this.m_boxes;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_poolId = LogicJSONHelper.GetString(jsonObject, "m_poolId", string.Empty, false);

            LogicJSONArray boxArray = jsonObject.GetJSONArray("boxes");

            for (int i = 0; boxArray != null && i < boxArray.Size(); i++)
            {
                LogicJSONObject boxObject = boxArray.GetJSONObject(i);
                this.m_boxes[LogicJSONHelper.GetString(boxObject, "key")] = LogicJSONHelper.GetInt(boxObject, "value");
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();
            LogicJSONArray boxArray = new LogicJSONArray(this.m_boxes.Count);

            jsonObject.Put("m_poolId", new LogicJSONString(this.m_poolId));

            foreach (KeyValuePair<string, int> box in this.m_boxes)
            {
                LogicJSONObject boxObject = new LogicJSONObject();
                boxObject.Put("key", new LogicJSONString(box.Key));
                boxObject.Put("value", new LogicJSONNumber(box.Value));
                boxArray.Add(boxObject);
            }

            jsonObject.Put("boxes", boxArray);

            return jsonObject;
        }
    }
}
