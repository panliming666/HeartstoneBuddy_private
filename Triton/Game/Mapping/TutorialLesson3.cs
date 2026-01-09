using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TutorialLesson3")]
	public class TutorialLesson3 : MonoBehaviour
	{
		public UberText m_attacker => method_3<UberText>("m_attacker");

		public UberText m_defender => method_3<UberText>("m_defender");

		public TutorialLesson3(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TutorialLesson3(IntPtr address)
			: this(address, "TutorialLesson3")
		{
		}

		public void Awake()
		{
			method_8("Awake");
		}
	}
}
