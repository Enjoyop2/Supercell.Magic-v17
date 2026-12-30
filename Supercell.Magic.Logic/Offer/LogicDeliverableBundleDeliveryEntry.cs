using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Offer
{
	public class LogicDeliverableBundleDeliveryEntry : LogicDeliveryEntry
	{
		private LogicDeliverableBundle m_bundle;

		public LogicDeliverableBundleDeliveryEntry(int source = 0) : base(source)
		{
		}

		public override void Destruct()
		{
			base.Destruct();

			if (m_bundle != null)
			{
				m_bundle.Destruct();
				m_bundle = null;
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(m_bundle != null);
			m_bundle?.Encode(encoder);
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_bundle = null;

			if (stream.ReadBoolean())
			{
				m_bundle = new LogicDeliverableBundle();
				m_bundle.Decode(stream);
			}
		}

		public override int GetDeliveryEntryType()
		{
			return 3;
		}

		public override bool Deliver(LogicLevel level, LogicDeliveryResult result)
		{
			if (level.GetHomeOwnerAvatar() == null || m_bundle == null)
			{
				return false;
			}

			LogicDeliveryHelper.Deliver(level, m_bundle, result);
			return true;
		}
	}
}