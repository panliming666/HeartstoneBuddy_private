using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("CustomDeckBones")]
	public class CustomDeckBones : MonoClass
	{
		public Transform m_gradientOneLine => method_3<Transform>("m_gradientOneLine");

		public Transform m_gradientTwoLine => method_3<Transform>("m_gradientTwoLine");

		public Transform m_deckLabelOneLine => method_3<Transform>("m_deckLabelOneLine");

		public Transform m_deckLabelTwoLine => method_3<Transform>("m_deckLabelTwoLine");

		public CustomDeckBones(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CustomDeckBones(IntPtr address)
			: this(address, "CustomDeckBones")
		{
		}
	}
}
