using System;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Serialization
{
	public class ErrorEventArgs : EventArgs
	{
		[CompilerGenerated]
		private object object_0;

		[CompilerGenerated]
		private ErrorContext errorContext_0;

		public object CurrentObject
		{
			[CompilerGenerated]
			get
			{
				return object_0;
			}
			[CompilerGenerated]
			private set
			{
				object_0 = value;
			}
		}

		public ErrorContext ErrorContext
		{
			[CompilerGenerated]
			get
			{
				return errorContext_0;
			}
			[CompilerGenerated]
			private set
			{
				errorContext_0 = value;
			}
		}

		public ErrorEventArgs(object currentObject, ErrorContext errorContext)
		{
			CurrentObject = currentObject;
			ErrorContext = errorContext;
		}
	}
}
