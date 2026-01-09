using System;
using System.Collections.Generic;
using ns26;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("PlayParticlesList")]
	public class PlayParticlesList : MonoBehaviour
	{
		public List<GameObject> m_objects => method_3<Class251<GameObject>>("m_objects")?.method_25();

		public PlayParticlesList(IntPtr address, string className)
			: base(address, className)
		{
		}

		public PlayParticlesList(IntPtr address)
			: this(address, "PlayParticlesList")
		{
		}

		public void PlayParticle(int theIndex)
		{
			method_8("PlayParticle", theIndex);
		}
	}
}
