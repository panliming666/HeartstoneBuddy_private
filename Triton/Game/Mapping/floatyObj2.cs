using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("floatyObj2")]
	public class floatyObj2 : MonoBehaviour
	{
		public float frequencyMin => method_2<float>("frequencyMin");

		public float frequencyMax => method_2<float>("frequencyMax");

		public float magnitude => method_2<float>("magnitude");

		public float frequencyMinRot => method_2<float>("frequencyMinRot");

		public float frequencyMaxRot => method_2<float>("frequencyMaxRot");

		public float magnitudeRot => method_2<float>("magnitudeRot");

		public float m_interval => method_2<float>("m_interval");

		public float m_rotationInterval => method_2<float>("m_rotationInterval");

		public floatyObj2(IntPtr address, string className)
			: base(address, className)
		{
		}

		public floatyObj2(IntPtr address)
			: this(address, "floatyObj2")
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
	}
}
