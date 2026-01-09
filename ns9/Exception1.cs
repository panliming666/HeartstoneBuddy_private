using System;

namespace ns9
{
	internal class Exception1 : ApplicationException
	{
		public Exception1()
			: base("Invalid Parameter")
		{
		}
	}
}
