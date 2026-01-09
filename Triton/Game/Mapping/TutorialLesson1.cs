using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TutorialLesson1")]
	public class TutorialLesson1 : MonoBehaviour
	{
		public UberText m_health => method_3<UberText>("m_health");

		public UberText m_attack => method_3<UberText>("m_attack");

		public UberText m_minion => method_3<UberText>("m_minion");

		public TutorialLesson1(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TutorialLesson1(IntPtr address)
			: this(address, "TutorialLesson1")
		{
		}

		public void Awake()
		{
			method_8("Awake");
		}
	}
}
