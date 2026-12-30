using System;
using System.Collections.Generic;

namespace Supercell.Magic.Servers.Core.Database
{
	public sealed class ViewResult<T> : IViewResult<T>
	{
		public bool Success
		{
			get; set;
		}
		public string Error
		{
			get; set;
		}
		public IEnumerable<T> Values { get; set; } = Array.Empty<T>();
	}
}