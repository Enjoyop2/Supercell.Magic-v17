using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>The player starts to buy an offer in the web store. The meaning of the two texts is not proven.</summary>
	public sealed class LogicStartScidOfferPurchaseCommand : LogicCommand
	{
		private string s_value16;
		private string s_value32;
		private int i_offerUid;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			s_value16 = stream.ReadStringReference(1024);
			s_value32 = stream.ReadStringReference(4096);
			i_offerUid = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteStringReference(s_value16);
			encoder.WriteStringReference(s_value32);
			encoder.WriteVInt(i_offerUid);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.START_SCID_OFFER_PURCHASE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicStartScidOfferPurchaseCommand::execute (0x100925B4C)
			int result = LogicStartOfferPurchaseCommand.StartPurchase(level, i_offerUid, true);

			if (result == 0)
			{
				level.GetGameListener().StartScidOfferPurchase(i_offerUid, s_value16, s_value32);
			}

			return result;
		}
	}
}