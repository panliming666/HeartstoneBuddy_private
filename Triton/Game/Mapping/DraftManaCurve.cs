using System;
using System.Collections.Generic;
using ns26;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("DraftManaCurve")]
	public class DraftManaCurve : MonoBehaviour
	{
		public List<ManaCostBar> m_bars => method_3<Class271<ManaCostBar>>("m_bars")?.method_25();

		public List<int> m_manaCosts => method_3<Class270<int>>("m_manaCosts")?.method_25();

		public static int MAX_CARDS => MonoClass.smethod_6<int>(TritonHs.MainAssemblyPath, "", "DraftManaCurve", "MAX_CARDS");

		public static float SIZE_PER_CARD => MonoClass.smethod_6<float>(TritonHs.MainAssemblyPath, "", "DraftManaCurve", "SIZE_PER_CARD");

		public DraftManaCurve(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DraftManaCurve(IntPtr address)
			: this(address, "DraftManaCurve")
		{
		}

		public void Awake()
		{
			method_8("Awake");
		}

		public void UpdateBars()
		{
			method_8("UpdateBars");
		}

		public void AddCardOfCost(int cost)
		{
			method_8("AddCardOfCost", cost);
		}

		public void ResetBars()
		{
			method_8("ResetBars");
		}

		public void AddCardToManaCurve(EntityDef entityDef)
		{
			method_8("AddCardToManaCurve", entityDef);
		}
	}
}
