using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("SharedPrefabEnvironmentPlaceholderSorta")]
	public class SharedPrefabEnvironmentPlaceholderSorta : MonoBehaviour
	{
		public SharedPrefabEnvironmentPlaceholderSorta(IntPtr address, string className)
			: base(address, className)
		{
		}

		public SharedPrefabEnvironmentPlaceholderSorta(IntPtr address)
			: this(address, "SharedPrefabEnvironmentPlaceholderSorta")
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
