using System;

namespace SmartAssembly.Attributes
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field, Inherited = true)]
	public sealed class DoNotCaptureAttribute : Attribute
	{
	}
}
