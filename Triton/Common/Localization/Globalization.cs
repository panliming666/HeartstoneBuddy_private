using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Triton.Common.Localization
{
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	public class Globalization
	{
		private static ResourceManager resourceManager_0;

		private static CultureInfo cultureInfo_0;

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static ResourceManager ResourceManager
		{
			get
			{
				if (resourceManager_0 == null)
				{
					resourceManager_0 = new ResourceManager("Triton.Common.Localization.Globalization", typeof(Globalization).Assembly);
				}
				return resourceManager_0;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static CultureInfo Culture
		{
			get
			{
				return cultureInfo_0;
			}
			set
			{
				cultureInfo_0 = value;
			}
		}

		public static string ArenaCheckboxText => ResourceManager.GetString("ArenaCheckboxText", cultureInfo_0);

		public static string BotStartingMessage => ResourceManager.GetString("BotStartingMessage", cultureInfo_0);

		public static string BotStoppedMessage => ResourceManager.GetString("BotStoppedMessage", cultureInfo_0);

		public static string CustomDeck => ResourceManager.GetString("CustomDeck", cultureInfo_0);

		public static string ExpertAICheckboxText => ResourceManager.GetString("ExpertAICheckboxText", cultureInfo_0);

		public static string Hearthbuddy_is_up_to_date_ => ResourceManager.GetString("Hearthbuddy_is_up_to_date_", cultureInfo_0);

		public static string LoadingWithElipsis => ResourceManager.GetString("LoadingWithElipsis", cultureInfo_0);

		public static string PracticeCheckboxText => ResourceManager.GetString("PracticeCheckboxText", cultureInfo_0);

		public static string RandomDeckCheckBoxText => ResourceManager.GetString("RandomDeckCheckBoxText", cultureInfo_0);

		public static string RankedPvpCheckboxText => ResourceManager.GetString("RankedPvpCheckboxText", cultureInfo_0);

		public static string RunsForStatusLabelText => ResourceManager.GetString("RunsForStatusLabelText", cultureInfo_0);

		public static string RushCheckboxText => ResourceManager.GetString("RushCheckboxText", cultureInfo_0);

		public static string SettingsGroupboxText => ResourceManager.GetString("SettingsGroupboxText", cultureInfo_0);

		public static string Start => ResourceManager.GetString("Start", cultureInfo_0);

		public static string StartButtonText => ResourceManager.GetString("StartButtonText", cultureInfo_0);

		public static string Stop => ResourceManager.GetString("Stop", cultureInfo_0);

		public static string StopButtonText => ResourceManager.GetString("StopButtonText", cultureInfo_0);

		public static string UpdateDownloadUpdaterFailed => ResourceManager.GetString("UpdateDownloadUpdaterFailed", cultureInfo_0);

		public static string UpdateVersionPulledBack => ResourceManager.GetString("UpdateVersionPulledBack", cultureInfo_0);

		public static string UpdateVersionPulledBackMessageCaption => ResourceManager.GetString("UpdateVersionPulledBackMessageCaption", cultureInfo_0);

		public static string WinsLossesTotalStatusLabelText => ResourceManager.GetString("WinsLossesTotalStatusLabelText", cultureInfo_0);

		internal Globalization()
		{
		}
	}
}
