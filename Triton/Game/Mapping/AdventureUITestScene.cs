using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("AdventureUITestScene")]
	public class AdventureUITestScene : MonoBehaviour
	{
		public AdventureUITestScene(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AdventureUITestScene(IntPtr address)
			: this(address, "AdventureUITestScene")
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
