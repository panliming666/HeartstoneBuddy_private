using System;
using System.Runtime.CompilerServices;

namespace ns8
{
	internal class EventArgs0 : EventArgs
	{
		[CompilerGenerated]
		private string string_0;

		public string String_0
		{
			[CompilerGenerated]
			get
			{
				return string_0;
			}
			[CompilerGenerated]
			set
			{
				string_0 = value;
			}
		}

		public EventArgs0(string message)
		{
			String_0 = message;
		}
	}
}
