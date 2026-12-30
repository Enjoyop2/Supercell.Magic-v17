using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class AllianceStreamEntryWarSignupSet
	{
		private LogicArrayList<AllianceStreamEntryWarSignup> m_warSignups;

		public AllianceStreamEntryWarSignupSet()
		{
			m_warSignups = new LogicArrayList<AllianceStreamEntryWarSignup>();
		}

		public void Decode(ByteStream stream)
		{
			m_warSignups.Clear();

			for (int i = 0, count = stream.ReadVInt(); i < count; i++)
			{
				AllianceStreamEntryWarSignup warSignup = new AllianceStreamEntryWarSignup();
				warSignup.Decode(stream);
				m_warSignups.Add(warSignup);
			}
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(m_warSignups.Size());

			for (int i = 0; i < m_warSignups.Size(); i++)
			{
				m_warSignups[i].Encode(encoder);
			}
		}

		public void Destruct()
		{
			m_warSignups = new LogicArrayList<AllianceStreamEntryWarSignup>();
		}

		public bool AddWarSignup(LogicLong avatarId, bool value)
		{
			if (avatarId == null)
			{
				return false;
			}

			AllianceStreamEntryWarSignup warSignup = null;

			for (int i = 0; i < m_warSignups.Size(); i++)
			{
				if (LogicLong.Equals(avatarId, m_warSignups[i].GetAvatarId()))
				{
					warSignup = m_warSignups[i];

					if (warSignup.GetValue8() == value)
					{
						return false;
					}

					break;
				}
			}

			if (warSignup == null)
			{
				warSignup = new AllianceStreamEntryWarSignup();
				warSignup.SetAvatarId(avatarId.Clone());
				m_warSignups.Add(warSignup);
			}

			warSignup.SetValue8(value);

			return true;
		}

		public bool RemoveWarSignup(LogicLong avatarId)
		{
			if (avatarId == null)
			{
				return false;
			}

			for (int i = 0; i < m_warSignups.Size(); i++)
			{
				if (LogicLong.Equals(avatarId, m_warSignups[i].GetAvatarId()))
				{
					m_warSignups[i].Destruct();
					m_warSignups.Remove(i);

					return true;
				}
			}

			return false;
		}

		/// <summary>0 without a sign-up, 1 for a sign-up with the flag, 2 for one without it.</summary>
		public int GetWarSignupStatus(LogicLong avatarId)
		{
			if (avatarId != null)
			{
				for (int i = 0; i < m_warSignups.Size(); i++)
				{
					if (LogicLong.Equals(avatarId, m_warSignups[i].GetAvatarId()))
					{
						return m_warSignups[i].GetValue8() ? 1 : 2;
					}
				}
			}

			return 0;
		}

		public int GetWarSignupCountByStatus(bool value)
		{
			int count = 0;

			for (int i = 0; i < m_warSignups.Size(); i++)
			{
				if (m_warSignups[i].GetValue8() == value)
				{
					count += 1;
				}
			}

			return count;
		}
	}
}