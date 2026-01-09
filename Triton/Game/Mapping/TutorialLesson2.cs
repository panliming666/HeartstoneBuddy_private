using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TutorialLesson2")]
	public class TutorialLesson2 : MonoBehaviour
	{
		public UberText m_cost => method_3<UberText>("m_cost");

		public UberText m_yourMana => method_3<UberText>("m_yourMana");

		public TutorialLesson2(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TutorialLesson2(IntPtr address)
			: this(address, "TutorialLesson2")
		{
		}

		public void Awake()
		{
			method_8("Awake");
		}
	}
}
