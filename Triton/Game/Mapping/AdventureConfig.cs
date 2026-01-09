using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("AdventureConfig")]
	public class AdventureConfig : MonoBehaviour
	{
		public AdventureDbId m_SelectedAdventure => method_2<AdventureDbId>("m_SelectedAdventure");

		public AdventureModeDbId m_SelectedMode => method_2<AdventureModeDbId>("m_SelectedMode");

		public AdventureSubScenes m_CurrentSubScene => method_2<AdventureSubScenes>("m_CurrentSubScene");

		public ScenarioDbId m_StartMission => method_2<ScenarioDbId>("m_StartMission");

		public AdventureConfig(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AdventureConfig(IntPtr address)
			: this(address, "AdventureConfig")
		{
		}

		public static AdventureConfig Get()
		{
			return MonoClass.smethod_15<AdventureConfig>(TritonHs.MainAssemblyPath, "", "AdventureConfig", "Get", Array.Empty<object>());
		}

		public static AdventureSubScenes GetSubSceneFromMode(AdventureDbId adventureId, AdventureModeDbId modeId)
		{
			return MonoClass.smethod_14<AdventureSubScenes>(TritonHs.MainAssemblyPath, "", "AdventureConfig", "GetSubSceneFromMode", new object[2] { adventureId, modeId });
		}

		public AdventureDbId GetSelectedAdventure()
		{
			return method_11<AdventureDbId>("GetSelectedAdventure", Array.Empty<object>());
		}

		public AdventureModeDbId GetSelectedMode()
		{
			return method_11<AdventureModeDbId>("GetSelectedMode", Array.Empty<object>());
		}

		public AdventureModeDbId GetClientChooserAdventureMode(AdventureDbId adventureDbId)
		{
			return method_11<AdventureModeDbId>("GetClientChooserAdventureMode", new object[1] { adventureDbId });
		}

		public bool CanPlayMode(AdventureDbId adventureId, AdventureModeDbId modeId, bool checkEventTimings = true)//bald:ÐÞ¸´Ã°ÏÕÄ£Ê½¼Ó , bool checkEventTimings = true
		{
			return method_11<bool>("CanPlayMode", new object[3] { adventureId, modeId, checkEventTimings });
		}

		public bool IsFeaturedMode(AdventureDbId adventureId, AdventureModeDbId modeId)
		{
			return method_11<bool>("IsFeaturedMode", new object[2] { adventureId, modeId });
		}

		public bool MarkFeaturedMode(AdventureDbId adventureId, AdventureModeDbId modeId)
		{
			return method_11<bool>("MarkFeaturedMode", new object[2] { adventureId, modeId });
		}

		public string GetSelectedAdventureAndModeString()
		{
			return method_13("GetSelectedAdventureAndModeString");
		}

		public void SetSelectedAdventureMode(AdventureDbId adventureId, AdventureModeDbId modeId)
		{
			method_8("SetSelectedAdventureMode", adventureId, modeId);
		}

		public AdventureSubScenes GetCurrentSubScene()
		{
			return method_11<AdventureSubScenes>("GetCurrentSubScene", Array.Empty<object>());
		}

		public ScenarioDbId GetMission()
		{
			return method_11<ScenarioDbId>("GetMission", Array.Empty<object>());
		}

		public ScenarioDbId GetLastSelectedMission()
		{
			return method_11<ScenarioDbId>("GetLastSelectedMission", Array.Empty<object>());
		}

		public bool IsScenarioDefeatedAndInitCache(ScenarioDbId mission)
		{
			return method_11<bool>("IsScenarioDefeatedAndInitCache", new object[1] { mission });
		}

		public bool IsScenarioJustDefeated(ScenarioDbId mission)
		{
			return method_11<bool>("IsScenarioJustDefeated", new object[1] { mission });
		}

		public AdventureBossDef GetBossDef(ScenarioDbId mission)
		{
			return method_14<AdventureBossDef>("GetBossDef", new object[1] { mission });
		}

		public string GetBossDefAssetPath(ScenarioDbId mission)
		{
			return method_13("GetBossDefAssetPath", mission);
		}

		public void ClearBossDefs()
		{
			method_8("ClearBossDefs");
		}

		public void SetMission(ScenarioDbId mission, bool showDetails)
		{
			method_8("SetMission", mission, showDetails);
		}

		public bool DoesSelectedMissionRequireDeck()
		{
			return method_11<bool>("DoesSelectedMissionRequireDeck", Array.Empty<object>());
		}

		public bool DoesMissionRequireDeck(ScenarioDbId scenario)
		{
			return method_11<bool>("DoesMissionRequireDeck", new object[1] { scenario });
		}

		public void ResetSubScene(AdventureSubScenes subscene)
		{
			method_9("ResetSubScene", new Class276.Enum20[1] { Class276.Enum20.ValueType }, subscene);
		}

		public void ChangeSubScene(AdventureSubScenes subscene)
		{
			method_8("ChangeSubScene", subscene);
		}

		public void ChangeToLastSubScene(bool fireevent)
		{
			method_8("ChangeToLastSubScene", fireevent);
		}

		public void ChangeSubSceneToSelectedAdventure()
		{
			method_8("ChangeSubSceneToSelectedAdventure");
		}

		public bool IsMissionAvailable(int missionId)
		{
			return method_11<bool>("IsMissionAvailable", new object[1] { missionId });
		}

		public void SetWingAckIfGreater(int wingId, int ackProgress)
		{
			method_8("SetWingAckIfGreater", wingId, ackProgress);
		}

		public bool ShouldDisplayAdventure(AdventureDbId adventureID)
		{
			return method_11<bool>("ShouldDisplayAdventure", new object[1] { adventureID });
		}

		public int GetWingBossesDefeated(AdventureDbId advId, AdventureModeDbId mode, WingDbId wing, int defaultvalue)
		{
			return method_11<int>("GetWingBossesDefeated", new object[4] { advId, mode, wing, defaultvalue });
		}

		public void UpdateWingBossesDefeated(AdventureDbId advId, AdventureModeDbId mode, WingDbId wing, int bossesDefeated)
		{
			method_8("UpdateWingBossesDefeated", advId, mode, wing, bossesDefeated);
		}

		public string GetWingUniqueId(AdventureDbId advId, AdventureModeDbId modeId, WingDbId wing)
		{
			return method_13("GetWingUniqueId", advId, modeId, wing);
		}

		public void Awake()
		{
			method_8("Awake");
		}

		public void OnDestroy()
		{
			method_8("OnDestroy");
		}

		public void OnAdventureSceneAwake()
		{
			method_8("OnAdventureSceneAwake");
		}

		public void OnAdventureSceneUnload()
		{
			method_8("OnAdventureSceneUnload");
		}

		public void ResetSubScene()
		{
			method_9("ResetSubScene", new Class276.Enum20[0]);
		}

		public void FireAdventureModeChangeEvent()
		{
			method_8("FireAdventureModeChangeEvent");
		}

		public void FireSubSceneChangeEvent(bool forward)
		{
			method_8("FireSubSceneChangeEvent", forward);
		}

		public void FireSelectedModeChangeEvent()
		{
			method_8("FireSelectedModeChangeEvent");
		}

		public void UpdatePresence()
		{
			method_8("UpdatePresence");
		}
	}
}
