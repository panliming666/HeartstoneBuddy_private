using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("SetParenttByName")]
	public class SetParenttByName : MonoBehaviour
	{
		public string m_ParentName => method_4("m_ParentName");

		public SetParenttByName(IntPtr address, string className)
			: base(address, className)
		{
		}

		public SetParenttByName(IntPtr address)
			: this(address, "SetParenttByName")
		{
		}

		public void Start()
		{
			method_8("Start");
		}

		public GameObject FindGameObject(string gameObjName)
		{
			return method_14<GameObject>("FindGameObject", new object[1] { gameObjName });
		}
	}
}
