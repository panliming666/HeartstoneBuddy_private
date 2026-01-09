using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("StoreSummary")]
	public class StoreSummary : UIBPopup
	{
		public UIBButton m_confirmButton => method_3<UIBButton>("m_confirmButton");

		public UIBButton m_cancelButton => method_3<UIBButton>("m_cancelButton");

		public UIBButton m_infoButton => method_3<UIBButton>("m_infoButton");

		public UIBButton m_termsOfSaleButton => method_3<UIBButton>("m_termsOfSaleButton");

		public UberText m_headlineText => method_3<UberText>("m_headlineText");

		public UberText m_itemsHeadlineText => method_3<UberText>("m_itemsHeadlineText");

		public UberText m_itemsText => method_3<UberText>("m_itemsText");

		public UberText m_priceHeadlineText => method_3<UberText>("m_priceHeadlineText");

		public UberText m_priceText => method_3<UberText>("m_priceText");

		public UberText m_taxDisclaimerText => method_3<UberText>("m_taxDisclaimerText");

		public UberText m_chargeDetailsText => method_3<UberText>("m_chargeDetailsText");

		public GameObject m_bottomSectionRoot => method_3<GameObject>("m_bottomSectionRoot");

		public GameObject m_confirmButtonCheckMark => method_3<GameObject>("m_confirmButtonCheckMark");

		public Material m_enabledConfirmButtonMaterial => method_3<Material>("m_enabledConfirmButtonMaterial");

		public Material m_disabledConfirmButtonMaterial => method_3<Material>("m_disabledConfirmButtonMaterial");

		public Material m_enabledConfirmCheckMarkMaterial => method_3<Material>("m_enabledConfirmCheckMarkMaterial");

		public Material m_disabledConfirmCheckMarkMaterial => method_3<Material>("m_disabledConfirmCheckMarkMaterial");

		public GameObject m_koreanRequirementRoot => method_3<GameObject>("m_koreanRequirementRoot");

		public Transform m_koreanBottomSectionBone => method_3<Transform>("m_koreanBottomSectionBone");

		public UberText m_koreanAgreementTermsText => method_3<UberText>("m_koreanAgreementTermsText");

		public CheckBox m_koreanAgreementCheckBox => method_3<CheckBox>("m_koreanAgreementCheckBox");

		public GameObject m_termsOfSaleRoot => method_3<GameObject>("m_termsOfSaleRoot");

		public Transform m_termsOfSaleBottomSectionBone => method_3<Transform>("m_termsOfSaleBottomSectionBone");

		public UberText m_termsOfSaleAgreementText => method_3<UberText>("m_termsOfSaleAgreementText");

		public PegUIElement m_offClickCatcher => method_3<PegUIElement>("m_offClickCatcher");

		public static Color ENABLED_CONFIRM_BUTTON_TEXT_COLOR => MonoClass.smethod_6<Color>(TritonHs.MainAssemblyPath, "", "StoreSummary", "ENABLED_CONFIRM_BUTTON_TEXT_COLOR");

		public static Color DISABLED_CONFIRM_BUTTON_TEXT_COLOR => MonoClass.smethod_6<Color>(TritonHs.MainAssemblyPath, "", "StoreSummary", "DISABLED_CONFIRM_BUTTON_TEXT_COLOR");

		public Network.Bundle m_bundle => method_3<Network.Bundle>("m_bundle");

		public int m_quantity => method_2<int>("m_quantity");

		public bool m_staticTextResized => method_2<bool>("m_staticTextResized");

		public bool m_confirmButtonEnabled => method_2<bool>("m_confirmButtonEnabled");

		public bool m_textInitialized => method_2<bool>("m_textInitialized");

		public StoreSummary(IntPtr address, string className)
			: base(address, className)
		{
		}

		public StoreSummary(IntPtr address)
			: this(address, "StoreSummary")
		{
		}

		public void Awake()
		{
			method_8("Awake");
		}

		public void Show(string productID, int quantity, string paymentMethodName)
		{
			method_9("Show", new Class276.Enum20[3]
			{
				Class276.Enum20.String,
				Class276.Enum20.I4,
				Class276.Enum20.String
			}, productID, quantity, paymentMethodName);
		}

		public void SetDetails(string productID, int quantity, string paymentMethodName)
		{
			method_8("SetDetails", productID, quantity, paymentMethodName);
		}

		public string GetItemsText()
		{
			return method_13("GetItemsText");
		}

		public string GetPriceText()
		{
			return method_13("GetPriceText");
		}

		public new void Show()
		{
			method_9("Show", new Class276.Enum20[0]);
		}

		public new void Hide(bool animate)
		{
			method_8("Hide", animate);
		}

		public void OnConfirmPressed(UIEvent e)
		{
			method_8("OnConfirmPressed", e);
		}

		public void OnCancelPressed(UIEvent e)
		{
			method_8("OnCancelPressed", e);
		}

		public void OnInfoPressed(UIEvent e)
		{
			method_8("OnInfoPressed", e);
		}

		public void OnTermsOfSalePressed(UIEvent e)
		{
			method_8("OnTermsOfSalePressed", e);
		}

		public void PreRender()
		{
			method_8("PreRender");
		}

		public void ToggleKoreanAgreement(UIEvent e)
		{
			method_8("ToggleKoreanAgreement", e);
		}

		public void EnableConfirmButton(bool enabled)
		{
			method_8("EnableConfirmButton", enabled);
		}
	}
}
