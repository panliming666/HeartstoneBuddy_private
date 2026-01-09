using System;
using System.Runtime.CompilerServices;

namespace Triton.Bot
{
	public class NewGameEventArgs : EventArgs
	{
		[CompilerGenerated]
		private int int_0;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return int_0;
			}
			[CompilerGenerated]
			set
			{
				int_0 = value;
			}
		}

		internal NewGameEventArgs(int id)
		{
			Id = id;
		}
	}
}
