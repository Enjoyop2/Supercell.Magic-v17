using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class SharedLayoutStreamEntry : StreamEntry
	{
		private string s_sharedLayoutCode;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			s_sharedLayoutCode = stream.ReadString(900000);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteString(s_sharedLayoutCode);
		}

		public override void Destruct()
		{
			base.Destruct();

			s_sharedLayoutCode = null;
		}

		public string GetSharedLayoutCode()
		{
			return s_sharedLayoutCode;
		}

		public override bool IsReactable()
		{
			return true;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.SHARED_LAYOUT;
		}
	}
}