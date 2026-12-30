using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicUpdatePurchaseCountCommand : LogicServerCommand
	{
		private int i_offerUid;
		private int i_count;

		public int GetOfferUid() => i_offerUid;

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_count = stream.ReadVInt();
			i_offerUid = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_count);
			encoder.WriteVInt(i_offerUid);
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

			level.GetOfferManager().GetOffer(i_offerUid)?.Purchase(i_count);
			level.GetOfferManager().RefreshStatus();
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.UPDATE_PURCHASE_COUNT;
		}

		public void SetDatas(int offerUid, int count)
		{
			i_offerUid = offerUid;
			i_count = count;
		}
	}
}