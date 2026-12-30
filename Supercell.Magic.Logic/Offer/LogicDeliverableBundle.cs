using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Offer
{
	public class LogicDeliverableBundle : LogicDeliverable
	{
		private LogicArrayList<LogicDeliverable> m_deliverables;

		public LogicDeliverableBundle()
		{
			m_deliverables = new LogicArrayList<LogicDeliverable>();
		}

		public override void Destruct()
		{
			base.Destruct();

			if (m_deliverables != null)
			{
				while (m_deliverables.Size() != 0)
				{
					m_deliverables[0].Destruct();
					m_deliverables.Remove(0);
				}

				m_deliverables = null;
			}
		}

		public override void Decode(ByteStream stream)
		{
			m_deliverables.Clear();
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
				m_deliverables.Add(deliverable);
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_deliverables.Size());

			for (int i = 0; i < m_deliverables.Size(); i++)
			{
				encoder.WriteVInt(m_deliverables[i].GetDeliverableType());
				m_deliverables[i].Encode(encoder);
			}
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);

			LogicJSONArray jsonArray = new LogicJSONArray(m_deliverables.Size());

			for (int i = 0; i < m_deliverables.Size(); i++)
			{
				LogicJSONObject obj = new LogicJSONObject();
				m_deliverables[i].WriteToJSON(obj);
				jsonArray.Add(obj);
			}

			jsonObject.Put("dels", jsonArray);
			jsonObject.Put("revoke", new LogicJSONBoolean(IsRevoke()));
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
						m_deliverables.Add(LogicJSONHelper.GetLogicDeliverable(obj));
					}
				}

				SetRevoke(LogicJSONHelper.GetBool(jsonObject, "revoke"));
			}
		}

		public override int GetDeliverableType()
		{
			return 5;
		}

		public override bool Deliver(LogicLevel level)
		{
			for (int i = 0; i < m_deliverables.Size(); i++)
			{
				m_deliverables[i].Deliver(level);
			}

			return true;
		}

		public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
		{
			for (int i = 0; i < m_deliverables.Size(); i++)
			{
				if (!m_deliverables[i].CanBeDeliver(level, checkLimits))
				{
					return false;
				}
			}

			return true;
		}

		public override bool IsRevokable()
		{
			for (int i = 0; i < m_deliverables.Size(); i++)
			{
				if (!m_deliverables[i].IsRevokable())
				{
					return false;
				}
			}

			return true;
		}

		public override void SetRevoke(bool revoke)
		{
			base.SetRevoke(revoke);

			for (int i = 0; i < m_deliverables.Size(); i++)
			{
				m_deliverables[i].SetRevoke(revoke);
			}
		}

		public override LogicDeliverable Clone()
		{
			LogicDeliverableBundle bundle = (LogicDeliverableBundle)LogicDeliverableFactory.CreateByType(GetDeliverableType());

			bundle.SetRevoke(IsRevoke());

			for (int i = 0; i < m_deliverables.Size(); i++)
			{
				bundle.AddDeliverable(m_deliverables[i].Clone());
			}

			return bundle;
		}

		public override LogicDeliverable CloneFinal(LogicClientAvatar avatar)
		{
			LogicDeliverableBundle bundle = (LogicDeliverableBundle)LogicDeliverableFactory.CreateByType(GetDeliverableType());

			bundle.SetRevoke(IsRevoke());

			for (int i = 0; i < m_deliverables.Size(); i++)
			{
				bundle.AddDeliverable(m_deliverables[i].CloneFinal(avatar));
			}

			return bundle;
		}

		public LogicDeliverable GetFirstDeliverableWithType(int type)
		{
			for (int i = 0; i < m_deliverables.Size(); i++)
			{
				if (m_deliverables[i].GetDeliverableType() == type)
				{
					return m_deliverables[i];
				}
			}

			return null;
		}

		public bool HasDeliverableWithType(int type)
		{
			return GetFirstDeliverableWithType(type) != null;
		}

		public override LogicDeliverableBundle Compensate(LogicLevel level)
		{
			Debugger.Warning("LogicDeliverableBundle cannot handle compensations. Use LogicDeliveryHelper instead.");
			return null;
		}

		public void AddResources(LogicResourceData data, int count)
		{
			LogicDeliverableResource instance = null;

			for (int i = 0; i < m_deliverables.Size(); i++)
			{
				LogicDeliverable deliverable = m_deliverables[i];

				if (deliverable.GetDeliverableType() == 1)
				{
					LogicDeliverableResource deliverableResource = (LogicDeliverableResource)deliverable;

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

				m_deliverables.Add(deliverableResource);
			}
		}

		public void AddDeliverable(LogicDeliverable deliverable)
		{
			m_deliverables.Add(deliverable);
		}

		public int GetDeliverableCount()
		{
			return m_deliverables.Size();
		}

		public LogicDeliverable GetDeliverable(int index)
		{
			return m_deliverables[index];
		}
	}
}