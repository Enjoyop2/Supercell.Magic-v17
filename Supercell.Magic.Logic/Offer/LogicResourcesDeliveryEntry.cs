using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Offer
{
	public class LogicResourcesDeliveryEntry : LogicDeliveryEntry
	{
		private LogicArrayList<LogicDeliverableResource> m_resources;

		public LogicResourcesDeliveryEntry(int source = 0) : base(source)
		{
		}

		public override void Destruct()
		{
			base.Destruct();
			m_resources = null;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(m_resources != null);

			if (m_resources != null)
			{
				encoder.WriteVInt(m_resources.Size());

				for (int i = 0; i < m_resources.Size(); i++)
				{
					encoder.WriteBoolean(m_resources[i] != null);
					m_resources[i]?.Encode(encoder);
				}
			}
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_resources = null;

			if (stream.ReadBoolean())
			{
				m_resources = new LogicArrayList<LogicDeliverableResource>();

				for (int i = stream.ReadVInt(); i > 0; i--)
				{
					LogicDeliverableResource resource = null;

					if (stream.ReadBoolean())
					{
						resource = new LogicDeliverableResource();
						resource.Decode(stream);
					}

					m_resources.Add(resource);
				}
			}
		}

		public override int GetDeliveryEntryType()
		{
			return 2;
		}

		public override bool Deliver(LogicLevel level, LogicDeliveryResult result)
		{
			if (level.GetHomeOwnerAvatar() == null || m_resources == null)
			{
				return false;
			}

			for (int i = 0; i < m_resources.Size(); i++)
			{
				LogicDeliveryHelper.Deliver(level, m_resources[i], result);
			}

			return true;
		}
	}
}