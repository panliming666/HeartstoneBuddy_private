using System;
using System.Runtime.CompilerServices;
using System.Windows;

namespace Hearthbuddy.Controls
{
	/// <summary>
	/// Routed event arguments for the TimeSelectedChanged event
	/// </summary>
	public class TimeSelectedChangedRoutedEventArgs : RoutedEventArgs
	{
		[CompilerGenerated]
		private TimeSpan timeSpan_0;

		[CompilerGenerated]
		private TimeSpan timeSpan_1;

		/// <summary>
		/// Gets or sets the new time
		/// </summary>
		public TimeSpan NewTime
		{
			[CompilerGenerated]
			get
			{
				return timeSpan_0;
			}
			[CompilerGenerated]
			set
			{
				timeSpan_0 = value;
			}
		}

		/// <summary>
		/// Gets or sets the old time
		/// </summary>
		public TimeSpan OldTime
		{
			[CompilerGenerated]
			get
			{
				return timeSpan_1;
			}
			[CompilerGenerated]
			set
			{
				timeSpan_1 = value;
			}
		}

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="routedEvent">The event that is raised </param>
		public TimeSelectedChangedRoutedEventArgs(RoutedEvent routedEvent)
			: base(routedEvent)
		{
		}
	}
}
