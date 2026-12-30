using System.Collections.Generic;

namespace Supercell.Magic.Servers.Core.Database
{
	public interface IViewResult<T>
	{
		bool Success
		{
			get;
		}
		string Error
		{
			get;
		}
		IEnumerable<T> Values
		{
			get;
		}
	}
}