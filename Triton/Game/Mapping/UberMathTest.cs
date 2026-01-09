using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("UberMathTest")]
	public class UberMathTest : MonoBehaviour
	{
		public float m_NoiseScale => method_2<float>("m_NoiseScale");

		public int m_Resolution => method_2<int>("m_Resolution");

		public float m_GridSize => method_2<float>("m_GridSize");

		public float m_ParticleSize => method_2<float>("m_ParticleSize");

		public float m_TimeScale => method_2<float>("m_TimeScale");

		public GameObject m_particleGameObject => method_3<GameObject>("m_particleGameObject");

		public float m_gridIncrement => method_2<float>("m_gridIncrement");

		public float m_time => method_2<float>("m_time");

		public UberMathTest(IntPtr address, string className)
			: base(address, className)
		{
		}

		public UberMathTest(IntPtr address)
			: this(address, "UberMathTest")
		{
		}

		public void Start()
		{
			method_8("Start");
		}

		public void Update()
		{
			method_8("Update");
		}

		public void Simplex2DTest()
		{
			method_8("Simplex2DTest");
		}

		public void CreateParticles(int res)
		{
			method_8("CreateParticles", res);
		}

		public void Update2Dparticles()
		{
			method_8("Update2Dparticles");
		}
	}
}
