using System.Collections.Generic;

using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class AllianceEventProgress
	{
		private int i_value56;

		private readonly SortedDictionary<long, AllianceEventAvatarContribution> m_value8;
		private LogicLong m_value48;

		public AllianceEventProgress()
		{
			m_value8 = new SortedDictionary<long, AllianceEventAvatarContribution>();
		}

		public void Decode(ByteStream stream)
		{
			i_value56 = stream.ReadVInt();
			m_value48 = stream.ReadBoolean() ? stream.ReadLong() : null;

			for (int i = stream.ReadVInt(); i > 0; i--)
			{
				long key = stream.ReadVLong();

				AllianceEventAvatarContribution contribution = new AllianceEventAvatarContribution();
				contribution.Decode(stream);
				m_value8[key] = contribution;
			}
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(i_value56);

			if (m_value48 != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_value48);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			EncodeCustom(encoder);
		}

		public void EncodeCustom(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(m_value8.Count);

			foreach (KeyValuePair<long, AllianceEventAvatarContribution> pair in m_value8)
			{
				encoder.WriteVLong(pair.Key);
				pair.Value.Encode(encoder);
			}
		}

		public void Destruct()
		{
			m_value48 = null;
			DestructCustom();
		}

		public void DestructCustom()
		{
			foreach (AllianceEventAvatarContribution contribution in m_value8.Values)
			{
				contribution.Destruct();
			}

			m_value8.Clear();
		}
	}
}