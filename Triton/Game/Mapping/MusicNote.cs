using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("MusicNote")]
	public class MusicNote : MonoClass
	{
		public GameObject m_CollisionObject => method_3<GameObject>("m_CollisionObject");

		public MusicNote(IntPtr address, string className)
			: base(address, className)
		{
		}

		public MusicNote(IntPtr address)
			: this(address, "MusicNote")
		{
		}
	}
}
