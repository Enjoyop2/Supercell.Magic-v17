using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicTransactionsRevokedCommand : LogicServerCommand
	{
		private int i_diamondCount;

		public void SetAmount(int diamondCount)
		{
			i_diamondCount = diamondCount;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_diamondCount = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_diamondCount);
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar != null)
			{
				if (i_diamondCount >= 1)
				{
					playerAvatar.UseDiamonds(i_diamondCount);
					playerAvatar.AddCumulativePurchasedDiamonds(-i_diamondCount);
				}

				return 0;
			}

			return -1;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.TRANSACTIONS_REVOKED;
		}
	}
}