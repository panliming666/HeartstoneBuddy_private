using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ScoreBox")]
	public class ScoreBox : MonoBehaviour
	{
		public UberText m_Label => method_3<UberText>("m_Label");

		public UberText m_Value => method_3<UberText>("m_Value");

		public ScoreBox(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ScoreBox(IntPtr address)
			: this(address, "ScoreBox")
		{
		}
	}
}
