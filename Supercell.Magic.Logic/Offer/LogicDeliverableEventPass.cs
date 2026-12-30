using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Offer
{
	/// <summary>v17.360.13 LogicDeliverableEventPass: the paid track of the running event track.</summary>
	public class LogicDeliverableEventPass : LogicDeliverable
	{
		private LogicBillingPackageData m_eventPass;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_eventPass = (LogicBillingPackageData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.BILLING_PACKAGE);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			ByteStreamHelper.WriteDataReference(encoder, m_eventPass);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);

			if (m_eventPass != null)
			{
				LogicJSONHelper.SetLogicData(jsonObject, "eventPass", m_eventPass);
			}
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);
			m_eventPass = LogicJSONHelper.GetLogicData(jsonObject, "eventPass") as LogicBillingPackageData;
		}

		public override int GetDeliverableType()
		{
			return 14;
		}

		public override bool Deliver(LogicLevel level)
		{
			if (!CanBeDeliver(level, false))
			{
				return false;
			}

			level.GetProgressTrackEventManager().GivePremiumEventAccess(false);
			return true;
		}

		public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
		{
			return IsAvailable(level, 0);
		}

		public override bool IsAvailable(LogicLevel level, int count)
		{
			LogicProgressTrackEventManager manager = level.GetProgressTrackEventManager();
			return manager.GetActiveEvent() != null && !manager.HasPremiumEventAccess() && !manager.GetActiveEvent().UseMiniPass();
		}
	}
}