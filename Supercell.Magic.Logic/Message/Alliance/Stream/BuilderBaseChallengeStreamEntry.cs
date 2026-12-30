using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class BuilderBaseChallengeStreamEntry : StreamEntry
	{
		private string s_message;
		private string s_value104;
		private int i_value120;
		private int i_value128;
		private bool b_closed;
		private int i_validityInSeconds;

		public BuilderBaseChallengeStreamEntry()
		{
			s_value104 = string.Empty;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			s_message = stream.ReadString(900000);
			s_value104 = stream.ReadStringReference(900000);
			i_value120 = stream.ReadVInt();
			i_value128 = stream.ReadVInt();
			b_closed = stream.ReadBoolean();
			i_validityInSeconds = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteString(s_message);
			encoder.WriteStringReference(s_value104);
			encoder.WriteVInt(i_value120);
			encoder.WriteVInt(i_value128);
			encoder.WriteBoolean(b_closed);
			encoder.WriteVInt(i_validityInSeconds);
		}

		public override void Destruct()
		{
			base.Destruct();

			s_message = null;
			s_value104 = string.Empty;
			i_value120 = 0;
			i_value128 = 0;
			b_closed = false;
			i_validityInSeconds = 0;
		}

		public string GetMessage()
		{
			return s_message;
		}

		public void SetMessage(string value)
		{
			s_message = value;
		}

		public bool GetClosed()
		{
			return b_closed;
		}

		public void SetClosed(bool value)
		{
			b_closed = value;
		}

		public int GetValidityInSeconds()
		{
			return i_validityInSeconds;
		}

		public void SetValidityInSeconds(int value)
		{
			i_validityInSeconds = value;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.BUILDER_BASE_CHALLENGE;
		}
	}
}