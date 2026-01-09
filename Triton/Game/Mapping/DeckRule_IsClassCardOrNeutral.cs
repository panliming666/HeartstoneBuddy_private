using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("DeckRule_IsClassCardOrNeutral")]
	public class DeckRule_IsClassCardOrNeutral : DeckRule
	{
		public DeckRule_IsClassCardOrNeutral(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DeckRule_IsClassCardOrNeutral(IntPtr address)
			: this(address, "DeckRule_IsClassCardOrNeutral")
		{
		}

		public static bool CardIsClassCardOrNeutral(EntityBase def, TAG_CLASS deckClass)
		{
			return MonoClass.smethod_14<bool>(TritonHs.MainAssemblyPath, "", "DeckRule_IsClassCardOrNeutral", "CardIsClassCardOrNeutral", new object[2] { def, deckClass });
		}

		public new bool Filter(EntityDef def)
		{
			return method_11<bool>("Filter", new object[1] { def });
		}
	}
}
