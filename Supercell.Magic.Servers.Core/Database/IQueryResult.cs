using System.Collections.Generic;

namespace Supercell.Magic.Servers.Core.Database
{
	public interface IQueryResult<T>
	{
		bool Success
		{
			get;
		}
		QueryStatus Status
		{
			get;
		}
		List<T> Rows
		{
			get;
		}
		string Message
		{
			get;
		}
	}
}