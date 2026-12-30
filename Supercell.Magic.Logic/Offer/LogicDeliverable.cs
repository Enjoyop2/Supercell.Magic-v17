using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Offer
{
	public class LogicDeliverable
	{
		private bool b_revoke;

		public virtual void Decode(ByteStream stream)
		{
			b_revoke = stream.ReadBoolean();
		}

		public virtual void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteBoolean(b_revoke);
		}

		public virtual void Destruct()
		{
			// Destruct.
		}

		public virtual void WriteToJSON(LogicJSONObject jsonObject)
		{
			Debugger.DoAssert(GetDeliverableType() != 0, "Deliverable type not set!");
			jsonObject.Put("type", new LogicJSONString(GetDeliverableType().ToString()));
		}

		public virtual void ReadFromJSON(LogicJSONObject jsonObject)
		{
			// ReadFromJSON.
		}

		public virtual int GetDeliverableType()
		{
			return -1;
		}

		public virtual LogicDeliverableBundle Compensate(LogicLevel level)
		{
			return null;
		}

		public virtual bool Deliver(LogicLevel level)
		{
			return true;
		}

		/// <summary>With <paramref name="checkLimits" /> the reward also has to fit below the limit of the player.</summary>
		public virtual bool CanBeDeliver(LogicLevel level, bool checkLimits)
		{
			return true;
		}

		public virtual bool IsAvailable(LogicLevel level, int count)
		{
			return true;
		}

		public virtual bool IsRevokable()
		{
			return false;
		}

		public bool IsRevoke()
		{
			return b_revoke;
		}

		/// <summary>A revoked deliverable takes back what a refunded purchase gave.</summary>
		public virtual void SetRevoke(bool revoke)
		{
			b_revoke = revoke;
		}

		public virtual LogicData GetData()
		{
			return null;
		}

		public virtual LogicDeliverable Clone()
		{
			LogicDeliverable deliverable = LogicDeliverableFactory.CreateByType(GetDeliverableType());
			ByteStream stream = new ByteStream(256);

			Encode(stream);
			stream.ResetOffset();
			deliverable.Decode(stream);

			return deliverable;
		}

		/// <summary>A copy with the amounts that depend on the player filled in.</summary>
		public virtual LogicDeliverable CloneFinal(LogicClientAvatar avatar)
		{
			return Clone();
		}
	}
}