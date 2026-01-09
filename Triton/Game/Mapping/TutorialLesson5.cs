using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TutorialLesson5")]
	public class TutorialLesson5 : MonoBehaviour
	{
		public UberText m_heroPower => method_3<UberText>("m_heroPower");

		public UberText m_used => method_3<UberText>("m_used");

		public UberText m_yourTurn => method_3<UberText>("m_yourTurn");

		public TutorialLesson5(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TutorialLesson5(IntPtr address)
			: this(address, "TutorialLesson5")
		{
		}

		public void Awake()
		{
			method_8("Awake");
		}
	}
}
