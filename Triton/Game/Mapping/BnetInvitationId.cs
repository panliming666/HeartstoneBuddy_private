using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("BnetInvitationId")]
	public class BnetInvitationId : MonoClass
	{
		public ulong m_val => method_2<ulong>("m_val");

		public BnetInvitationId(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BnetInvitationId(IntPtr address)
			: this(address, "BnetInvitationId")
		{
		}

		public static bool op_Equality(BnetInvitationId a, BnetInvitationId b)
		{
			return MonoClass.smethod_14<bool>(TritonHs.MainAssemblyPath, "", "BnetInvitationId", "op_Equality", new object[2] { a, b });
		}

		public static bool op_Inequality(BnetInvitationId a, BnetInvitationId b)
		{
			return MonoClass.smethod_14<bool>(TritonHs.MainAssemblyPath, "", "BnetInvitationId", "op_Inequality", new object[2] { a, b });
		}

		public ulong GetVal()
		{
			return method_11<ulong>("GetVal", Array.Empty<object>());
		}

		public void SetVal(ulong val)
		{
			method_8("SetVal", val);
		}

		public new bool Equals(object obj)
		{
			return method_10<bool>("Equals", new Class276.Enum20[1] { Class276.Enum20.Class }, new object[1] { obj });
		}

		public bool Equals(BnetInvitationId other)
		{
			return method_10<bool>("Equals", new Class276.Enum20[1] { Class276.Enum20.Class }, new object[1] { other });
		}

		public new int GetHashCode()
		{
			return method_11<int>("GetHashCode", Array.Empty<object>());
		}

		public new string ToString()
		{
			return method_13("ToString");
		}
	}
}
