using System;
using System.Collections.Generic;
using ns26;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("TB10_DeckRecipe")]
	public class TB10_DeckRecipe : MissionEntity
	{
		public struct RecipeMessage
		{
			public string Message;

			public float Delay;
		}

		public Notification DeckRecipePopup => method_3<Notification>("DeckRecipePopup");

		public Vector3 popUpPos => method_2<Vector3>("popUpPos");

		public string textID => method_4("textID");

		public bool doPopup => method_2<bool>("doPopup");

		public bool doLeftArrow => method_2<bool>("doLeftArrow");

		public bool doUpArrow => method_2<bool>("doUpArrow");

		public bool doDownArrow => method_2<bool>("doDownArrow");

		public float delayTime => method_2<float>("delayTime");

		public float popupDuration => method_2<float>("popupDuration");

		public float popupScale => method_2<float>("popupScale");

		public static Dictionary<int, RecipeMessage> popupMsgs => MonoClass.smethod_7<Class252<int, RecipeMessage>>(TritonHs.MainAssemblyPath, "", "TB10_DeckRecipe", "popupMsgs")?.method_25();

		public TB10_DeckRecipe(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TB10_DeckRecipe(IntPtr address)
			: this(address, "TB10_DeckRecipe")
		{
		}

		public new void PreloadAssets()
		{
			method_8("PreloadAssets");
		}
	}
}
