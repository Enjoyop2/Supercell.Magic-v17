using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicServerCommand : LogicCommand
	{
		private int m_id;

		public LogicServerCommand()
		{
			m_id = -1;
		}

		public override void Destruct()
		{
			base.Destruct();
			m_id = -1;
		}

		public int GetId()
		{
			return m_id;
		}

		public void SetId(int id)
		{
			m_id = id;
		}

		public override void Decode(ByteStream stream)
		{
			// v17.360.13 LogicServerCommand::decode (0x10099f9e8): base first, then VInt id
			base.Decode(stream);
			m_id = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			// v17.360.13 LogicServerCommand::encode (0x10099f9b4): base first, then VInt id
			base.Encode(encoder);
			encoder.WriteVInt(m_id);
		}

		public sealed override bool IsServerCommand()
		{
			return true;
		}
	}
}