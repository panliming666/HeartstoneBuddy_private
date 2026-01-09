using System;

namespace Triton.Bot
{
	public class BotChangedEventArgs : EventArgs
	{
		public IBot Old;

		public IBot New;

		internal BotChangedEventArgs(IBot old, IBot @new)
		{
			Old = old;
			New = @new;
		}
	}
}
