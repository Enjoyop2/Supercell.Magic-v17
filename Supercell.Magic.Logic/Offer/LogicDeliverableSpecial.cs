using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Offer
{
	public class LogicDeliverableSpecial : LogicDeliverable
	{
		private int i_id;

		public LogicDeliverableSpecial()
		{
			i_id = -1;
		}

		public override void Destruct()
		{
			base.Destruct();
			i_id = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_id = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_id);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);
			jsonObject.Put("id", new LogicJSONNumber(i_id));
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);
			i_id = LogicJSONHelper.GetInt(jsonObject, "id");
		}

		public override int GetDeliverableType()
		{
			return 4;
		}

		public override bool Deliver(LogicLevel level)
		{
			if (IsRevoke())
			{
				return true;
			}

			LogicClientAvatar avatar = (LogicClientAvatar)level.GetHomeOwnerAvatar();

			switch (i_id)
			{
				case 0:
					avatar.SetRedPackageState(avatar.GetRedPackageState() | 0x13);
					break;
				default:
					Debugger.Warning("Unknown special delivery id " + i_id);
					break;
			}

			return true;
		}

		public int GetId()
		{
			return i_id;
		}

		public void SetId(int value)
		{
			i_id = value;
		}
	}
}