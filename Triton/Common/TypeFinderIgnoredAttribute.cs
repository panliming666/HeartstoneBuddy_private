using System;

namespace Triton.Common
{
	[AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = false)]
	public sealed class TypeFinderIgnoredAttribute : Attribute
	{
	}
}
