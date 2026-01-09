using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("UnityJsonSerializer")]
	public class UnityJsonSerializer : MonoClass
	{
		public UnityJsonSerializer(IntPtr address, string className)
			: base(address, className)
		{
		}

		public UnityJsonSerializer(IntPtr address)
			: this(address, "UnityJsonSerializer")
		{
		}

		public string Serialize(object obj)
		{
			return method_13("Serialize", obj);
		}
	}
}
