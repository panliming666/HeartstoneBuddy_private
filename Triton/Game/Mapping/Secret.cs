using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("Secret")]
	public class Secret : MonoBehaviour
	{
		public UberText secretLabelTop => method_3<UberText>("secretLabelTop");

		public UberText secretLabelMiddle => method_3<UberText>("secretLabelMiddle");

		public UberText secretLabelBottom => method_3<UberText>("secretLabelBottom");

		public Secret(IntPtr address, string className)
			: base(address, className)
		{
		}

		public Secret(IntPtr address)
			: this(address, "Secret")
		{
		}

		public void Start()
		{
			method_8("Start");
		}
	}
}
