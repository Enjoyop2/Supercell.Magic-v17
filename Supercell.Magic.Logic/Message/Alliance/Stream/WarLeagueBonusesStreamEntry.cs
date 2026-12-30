using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class WarLeagueBonusesStreamEntry : StreamEntry
	{
		private LogicArrayList<string> m_value96;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			int count = stream.ReadInt();

			m_value96 = null;

			if (count > 0)
			{
				m_value96 = new LogicArrayList<string>(count);

				for (int i = 0; i < count; i++)
				{
					m_value96.Add(stream.ReadStringReference(900000));
				}
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			if (m_value96 != null)
			{
				encoder.WriteInt(m_value96.Size());

				for (int i = 0; i < m_value96.Size(); i++)
				{
					encoder.WriteStringReference(m_value96[i]);
				}
			}
			else
			{
				encoder.WriteInt(0);
			}
		}

		public override void Destruct()
		{
			base.Destruct();

			m_value96 = null;
		}

		public override bool IsReactable()
		{
			return true;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.WAR_LEAGUE_BONUSES;
		}
	}
}