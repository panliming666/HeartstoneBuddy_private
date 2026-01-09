using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("TournamentScene")]
	public class TournamentScene : PlayGameScene
	{
		public TournamentScene(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TournamentScene(IntPtr address)
			: this(address, "TournamentScene")
		{
		}

		public static TournamentScene Get()
		{
			return MonoClass.smethod_15<TournamentScene>(TritonHs.MainAssemblyPath, "", "TournamentScene", "Get", Array.Empty<object>());
		}

		public new void Awake()
		{
			method_8("Awake");
		}

		public void OnDestroy()
		{
			method_8("OnDestroy");
		}

		public new string GetScreenPath()
		{
			return method_13("GetScreenPath");
		}

		public new void Unload()
		{
			method_8("Unload");
		}
	}
}
