using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("RarityGem")]
	public class RarityGem : MonoBehaviour
	{
		public RarityGem(IntPtr address, string className)
			: base(address, className)
		{
		}

		public RarityGem(IntPtr address)
			: this(address, "RarityGem")
		{
		}

		public void SetRarityGem(TAG_RARITY rarity, TAG_CARD_SET cardSet)
		{
			method_8("SetRarityGem", rarity, cardSet);
		}
	}
}
