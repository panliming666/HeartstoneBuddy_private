using System;
using System.Collections.Generic;
using ns26;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("Tutorial_02")]
	public class Tutorial_02 : TutorialEntity
	{
		public Notification endTurnNotifier => method_3<Notification>("endTurnNotifier");

		public Notification manaNotifier => method_3<Notification>("manaNotifier");

		public Notification manaNotifier2 => method_3<Notification>("manaNotifier2");

		public Notification handBounceArrow => method_3<Notification>("handBounceArrow");

		public GameObject costLabel => method_3<GameObject>("costLabel");

		public int numManaThisTurn => method_2<int>("numManaThisTurn");

		public Tutorial_02(IntPtr address, string className)
			: base(address, className)
		{
		}

		public Tutorial_02(IntPtr address)
			: this(address, "Tutorial_02")
		{
		}

		public new void PreloadAssets()
		{
			method_8("PreloadAssets");
		}

		public new void NotifyOfGameOver(TAG_PLAYSTATE gameResult)
		{
			method_8("NotifyOfGameOver", gameResult);
		}

		public new void NotifyOfCardMousedOver(Entity mousedOverEntity)
		{
			method_8("NotifyOfCardMousedOver", mousedOverEntity);
		}

		public new void NotifyOfCardMousedOff(Entity mousedOffEntity)
		{
			method_8("NotifyOfCardMousedOff", mousedOffEntity);
		}

		public new void NotifyOfCoinFlipResult()
		{
			method_8("NotifyOfCoinFlipResult");
		}

		public new bool NotifyOfEndTurnButtonPushed()
		{
			return method_11<bool>("NotifyOfEndTurnButtonPushed", Array.Empty<object>());
		}

		public void ShowEndTurnBouncingArrow()
		{
			method_8("ShowEndTurnBouncingArrow");
		}

		public new List<string> NotifyOfKeywordHelpPanelDisplay(Entity entity)
		{
			return method_14<Class249>("NotifyOfKeywordHelpPanelDisplay", new object[1] { entity })?.method_25();
		}

		public new void NotifyOfCardGrabbed(Entity entity)
		{
			method_8("NotifyOfCardGrabbed", entity);
		}

		public new void NotifyOfCardDropped(Entity entity)
		{
			method_8("NotifyOfCardDropped", entity);
		}

		public new void NotifyOfManaCrystalSpawned()
		{
			method_8("NotifyOfManaCrystalSpawned");
		}

		public void FadeInManaSpotlight()
		{
			method_8("FadeInManaSpotlight");
		}

		public void Plus1ActorLoadedCallback(AssetReference assetRef, GameObject go, object callbackData)
		{
			method_8("Plus1ActorLoadedCallback", assetRef, go, callbackData);
		}

		public new void NotifyOfEnemyManaCrystalSpawned()
		{
			method_8("NotifyOfEnemyManaCrystalSpawned");
		}

		public void Plus1ActorLoadedCallbackEnemy(AssetReference assetRef, GameObject go, object callbackData)
		{
			method_8("Plus1ActorLoadedCallbackEnemy", assetRef, go, callbackData);
		}

		public void ManaLabelLoadedCallback(AssetReference assetRef, GameObject go, object callbackData)
		{
			method_8("ManaLabelLoadedCallback", assetRef, go, callbackData);
		}

		public new void NotifyOfTooltipZoneMouseOver(TooltipZone tooltip)
		{
			method_8("NotifyOfTooltipZoneMouseOver", tooltip);
		}

		public new string GetTurnStartReminderText()
		{
			return method_13("GetTurnStartReminderText");
		}

		public new void NotifyOfDefeatCoinAnimation()
		{
			method_8("NotifyOfDefeatCoinAnimation");
		}

		public new void NotifyOfManaError()
		{
			method_8("NotifyOfManaError");
		}

		public new List<RewardData> GetCustomRewards()
		{
			return method_14<Class271<RewardData>>("GetCustomRewards", Array.Empty<object>())?.method_25();
		}
	}
}
