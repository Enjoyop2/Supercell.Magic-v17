using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicUpdatePurchaseCountCommand : LogicServerCommand
	{
		private int m_offerUid;
		private int m_count;

		public int GetOfferUid() => m_offerUid;

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_count = stream.ReadVInt();
			m_offerUid = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_count);
			encoder.WriteVInt(m_offerUid);
		}

		public override int Execute(LogicLevel level)
		{
			if (level.GetState() != 1)
			{
				return -1;
			}

			if (level.GetHomeOwnerAvatar() == null)
			{
				return -2;
			}

			level.GetOfferManager().GetOffer(m_offerUid)?.Purchase(m_count);
			level.GetOfferManager().RefreshStatus();
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.UPDATE_PURCHASE_COUNT;
		}

		public void SetDatas(int offerUid, int count)
		{
			m_offerUid = offerUid;
			m_count = count;
		}
	}
}