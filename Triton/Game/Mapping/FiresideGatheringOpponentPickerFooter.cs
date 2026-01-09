using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("FiresideGatheringOpponentPickerFooter")]
	public class FiresideGatheringOpponentPickerFooter : MonoBehaviour
	{
		public UberText m_TitleText => method_3<UberText>("m_TitleText");

		public UberText m_BodyText => method_3<UberText>("m_BodyText");

		public static string m_emptyListTitleText => MonoClass.smethod_8(TritonHs.MainAssemblyPath, "", "FiresideGatheringOpponentPickerFooter", "m_emptyListTitleText");

		public static string m_emptyListBodyText => MonoClass.smethod_8(TritonHs.MainAssemblyPath, "", "FiresideGatheringOpponentPickerFooter", "m_emptyListBodyText");

		public static string m_partialListTitleText => MonoClass.smethod_8(TritonHs.MainAssemblyPath, "", "FiresideGatheringOpponentPickerFooter", "m_partialListTitleText");

		public static string m_partialListBodyText => MonoClass.smethod_8(TritonHs.MainAssemblyPath, "", "FiresideGatheringOpponentPickerFooter", "m_partialListBodyText");

		public FiresideGatheringOpponentPickerFooter(IntPtr address, string className)
			: base(address, className)
		{
		}

		public FiresideGatheringOpponentPickerFooter(IntPtr address)
			: this(address, "FiresideGatheringOpponentPickerFooter")
		{
		}

		public void SetTextOnFooter(bool listEmpty)
		{
			method_8("SetTextOnFooter", listEmpty);
		}
	}
}
