using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("Hearthstone.LettuceVillage")]
	public class LettuceVillage : MonoBehaviour
	{

		public LettuceVillage(IntPtr address, string className)
			: base(address, className)
		{
		}

		public LettuceVillage(IntPtr address)
			: this(address, "LettuceVillage")
		{
		}

		public void ShowPVPScreen()
		{
			method_8("ShowPVPScreen");
		}
		
    }

}
