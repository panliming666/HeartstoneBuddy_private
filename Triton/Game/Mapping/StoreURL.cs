using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("StoreURL")]
	public class StoreURL : MonoClass
	{
		public enum Param
		{
			NONE,
			LOCALE,
			REGION
		}

		public string m_format => method_4("m_format");

		public Param m_param1 => method_2<Param>("m_param1");

		public Param m_param2 => method_2<Param>("m_param2");

		public StoreURL(IntPtr address, string className)
			: base(address, className)
		{
		}

		public StoreURL(IntPtr address)
			: this(address, "StoreURL")
		{
		}

		public string GetURL()
		{
			return method_13("GetURL");
		}

		public string GetParamString(Param paramType)
		{
			return method_13("GetParamString", paramType);
		}
	}
}
