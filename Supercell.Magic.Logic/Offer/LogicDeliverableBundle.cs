namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicDeliverableBundle : LogicDeliverable
    {
        private LogicArrayList<LogicDeliverable> m_deliverables;

        // A reward of the bundle is of an unknown type.
        private bool m_value32;

        public LogicDeliverableBundle()
        {
            this.m_deliverables = new LogicArrayList<LogicDeliverable>();
        }

        public override void Destruct()
        {
            base.Destruct();

            if (this.m_deliverables != null)
            {
                while (this.m_deliverables.Size() != 0)
                {
                    this.m_deliverables[0].Destruct();
                    this.m_deliverables.Remove(0);
                }

                this.m_deliverables = null;
            }
        }

        public override void Decode(ByteStream stream)
        {
            this.m_deliverables.Clear();
            this.m_value32 = false;
            base.Decode(stream);

            int count = stream.ReadVInt();

            if (count > 128)
            {
                Debugger.Error("Too many items in array decode.");
            }

            for (int i = count; i > 0; i--)
            {
                LogicDeliverable deliverable = LogicDeliverableFactory.CreateByType(stream.ReadVInt());
                deliverable.Decode(stream);
                this.m_deliverables.Add(deliverable);
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_deliverables.Size());

            for (int i = 0; i < this.m_deliverables.Size(); i++)
            {
                encoder.WriteVInt(this.m_deliverables[i].GetDeliverableType());
                this.m_deliverables[i].Encode(encoder);
            }
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);

            LogicJSONArray jsonArray = new LogicJSONArray(this.m_deliverables.Size());

            for (int i = 0; i < this.m_deliverables.Size(); i++)
            {
                LogicJSONObject obj = new LogicJSONObject();
                this.m_deliverables[i].WriteToJSON(obj);
                jsonArray.Add(obj);
            }

            jsonObject.Put("dels", jsonArray);
            jsonObject.Put("revoke", new LogicJSONBoolean(this.IsRevoke()));
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);

            LogicJSONArray jsonArray = jsonObject.GetJSONArray("dels");

            if (jsonArray != null)
            {
                for (int i = 0; i < jsonArray.Size(); i++)
                {
                    LogicJSONObject obj = jsonArray.GetJSONObject(i);

                    if (obj != null)
                    {
                        this.m_deliverables.Add(LogicJSONHelper.GetLogicDeliverable(obj));
                    }
                }

                this.SetRevoke(LogicJSONHelper.GetBool(jsonObject, "revoke"));
            }
        }

        public override int GetDeliverableType()
        {
            return 5;
        }

        public override bool Deliver(LogicLevel level)
        {
            for (int i = 0; i < this.m_deliverables.Size(); i++)
            {
                this.m_deliverables[i].Deliver(level);
            }

            return true;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
        {
            for (int i = 0; i < this.m_deliverables.Size(); i++)
            {
                if (!this.m_deliverables[i].CanBeDeliver(level, checkLimits))
                {
                    return false;
                }
            }

            return true;
        }

        public override bool IsRevokable()
        {
            for (int i = 0; i < this.m_deliverables.Size(); i++)
            {
                if (!this.m_deliverables[i].IsRevokable())
                {
                    return false;
                }
            }

            return true;
        }

        public override void SetRevoke(bool revoke)
        {
            base.SetRevoke(revoke);

            for (int i = 0; i < this.m_deliverables.Size(); i++)
            {
                this.m_deliverables[i].SetRevoke(revoke);
            }
        }

        public override LogicDeliverable Clone()
        {
            LogicDeliverableBundle bundle = (LogicDeliverableBundle) LogicDeliverableFactory.CreateByType(this.GetDeliverableType());

            bundle.SetRevoke(this.IsRevoke());
            bundle.m_value32 = this.m_value32;

            for (int i = 0; i < this.m_deliverables.Size(); i++)
            {
                bundle.AddDeliverable(this.m_deliverables[i].Clone());
            }

            return bundle;
        }

        public override LogicDeliverable CloneFinal(LogicClientAvatar avatar)
        {
            LogicDeliverableBundle bundle = (LogicDeliverableBundle) LogicDeliverableFactory.CreateByType(this.GetDeliverableType());

            bundle.SetRevoke(this.IsRevoke());
            bundle.m_value32 = this.m_value32;

            for (int i = 0; i < this.m_deliverables.Size(); i++)
            {
                bundle.AddDeliverable(this.m_deliverables[i].CloneFinal(avatar));
            }

            return bundle;
        }

        public LogicDeliverable GetFirstDeliverableWithType(int type)
        {
            for (int i = 0; i < this.m_deliverables.Size(); i++)
            {
                if (this.m_deliverables[i].GetDeliverableType() == type)
                {
                    return this.m_deliverables[i];
                }
            }

            return null;
        }

        public bool HasDeliverableWithType(int type)
        {
            return this.GetFirstDeliverableWithType(type) != null;
        }

        public override LogicDeliverableBundle Compensate(LogicLevel level)
        {
            Debugger.Warning("LogicDeliverableBundle cannot handle compensations. Use LogicDeliveryHelper instead.");
            return null;
        }

        public void AddResources(LogicResourceData data, int count)
        {
            LogicDeliverableResource instance = null;

            for (int i = 0; i < this.m_deliverables.Size(); i++)
            {
                LogicDeliverable deliverable = this.m_deliverables[i];

                if (deliverable.GetDeliverableType() == 1)
                {
                    LogicDeliverableResource deliverableResource = (LogicDeliverableResource) deliverable;

                    if (deliverableResource.GetResourceData() == data)
                    {
                        instance = deliverableResource;
                        break;
                    }
                }
            }

            if (instance != null)
            {
                instance.SetResourceAmount(instance.GetResourceAmount() + count);
            }
            else
            {
                LogicDeliverableResource deliverableResource = new LogicDeliverableResource();

                deliverableResource.SetResourceData(data);
                deliverableResource.SetResourceAmount(count);

                this.m_deliverables.Add(deliverableResource);
            }
        }

        public void AddDeliverable(LogicDeliverable deliverable)
        {
            if (deliverable != null)
            {
                this.m_deliverables.Add(deliverable);
            }
            else
            {
                this.m_value32 = true;
            }
        }

        public bool GetValue32()
        {
            return this.m_value32;
        }

        public int GetDeliverableCount()
        {
            return this.m_deliverables.Size();
        }

        public LogicDeliverable GetDeliverable(int index)
        {
            return this.m_deliverables[index];
        }
    }
}