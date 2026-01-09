using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("SpellStateAnimObject")]
	public class SpellStateAnimObject : MonoClass
	{
		public enum Target
		{
			AS_SPECIFIED,
			ACTOR,
			ROOT_OBJECT
		}

		public GameObject m_GameObject => method_3<GameObject>("m_GameObject");

		public Target m_Target => method_2<Target>("m_Target");

		public int m_AnimLayer => method_2<int>("m_AnimLayer");

		public float m_AnimSpeed => method_2<float>("m_AnimSpeed");

		public float m_CrossFadeSec => method_2<float>("m_CrossFadeSec");

		public bool m_ControlParticles => method_2<bool>("m_ControlParticles");

		public bool m_EmitParticles => method_2<bool>("m_EmitParticles");

		public string m_Comment => method_4("m_Comment");

		public bool m_Enabled => method_2<bool>("m_Enabled");

		public bool m_prevParticleEmitValue => method_2<bool>("m_prevParticleEmitValue");

		public SpellStateAnimObject(IntPtr address, string className)
			: base(address, className)
		{
		}

		public SpellStateAnimObject(IntPtr address)
			: this(address, "SpellStateAnimObject")
		{
		}

		public void Init()
		{
			method_8("Init");
		}

		public void SetupAnimation()
		{
			method_8("SetupAnimation");
		}

		public void OnLoad(SpellState state)
		{
			method_8("OnLoad", state);
		}

		public void Play()
		{
			method_8("Play");
		}

		public void Stop()
		{
			method_9("Stop", new Class276.Enum20[0]);
		}

		public void Show()
		{
			method_8("Show");
		}

		public void Hide()
		{
			method_8("Hide");
		}
	}
}
