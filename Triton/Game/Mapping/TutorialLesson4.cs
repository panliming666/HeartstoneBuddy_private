using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TutorialLesson4")]
	public class TutorialLesson4 : MonoBehaviour
	{
		public UberText m_tauntDescriptionTitle => method_3<UberText>("m_tauntDescriptionTitle");

		public UberText m_tauntDescription => method_3<UberText>("m_tauntDescription");

		public UberText m_taunt => method_3<UberText>("m_taunt");

		public TutorialLesson4(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TutorialLesson4(IntPtr address)
			: this(address, "TutorialLesson4")
		{
		}

		public void Awake()
		{
			method_8("Awake");
		}
	}
}
