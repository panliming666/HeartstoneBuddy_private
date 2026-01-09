using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("EntityBase")]
	public class EntityBase : MonoClass
	{
		public TagMap m_tags => method_3<TagMap>("m_tags");

		public string m_cardId => method_4("m_cardIdInternal");

		public EntityBase(IntPtr address, string className)
			: base(address, className)
		{
		}

		public EntityBase(IntPtr address)
			: this(address, "EntityBase")
		{
		}

		public bool HasTag(GAME_TAG tag)
		{
			return method_11<bool>("HasTag", new object[1] { tag });
		}

		public TagMap GetTags()
		{
			return method_14<TagMap>("GetTags", Array.Empty<object>());
		}

		public int GetTag(int tag)
		{
			return method_10<int>("GetTag", new Class276.Enum20[1] { Class276.Enum20.I4 }, new object[1] { tag });
		}

		public int GetTag(GAME_TAG enumTag)
		{
			return method_10<int>("GetTag", new Class276.Enum20[1] { Class276.Enum20.ValueType }, new object[1] { enumTag });
		}

        public TagEnum GetTag<TagEnum>(GAME_TAG enumTag)
        {
            int tag = this.GetTag(enumTag);
            return (TagEnum)((object)Enum.ToObject(typeof(TagEnum), tag));
        }

        public void SetTag(int tag, int tagValue)
		{
			method_9("SetTag", new Class276.Enum20[2]
			{
				Class276.Enum20.I4,
				Class276.Enum20.I4
			}, tag, tagValue);
		}

		public void SetTag(GAME_TAG tag, int tagValue)
		{
			method_9("SetTag", new Class276.Enum20[2]
			{
				Class276.Enum20.ValueType,
				Class276.Enum20.I4
			}, tag, tagValue);
		}

		public void ReplaceTags(TagMap tags)
		{
			method_9("ReplaceTags", new Class276.Enum20[1] { Class276.Enum20.Class }, tags);
		}

		public bool HasReferencedTag(GAME_TAG enumTag)
		{
			return method_10<bool>("HasReferencedTag", new Class276.Enum20[1] { Class276.Enum20.ValueType }, new object[1] { enumTag });
		}

		public bool HasReferencedTag(int tag)
		{
			return method_10<bool>("HasReferencedTag", new Class276.Enum20[1] { Class276.Enum20.I4 }, new object[1] { tag });
		}

		public int GetReferencedTag(GAME_TAG enumTag)
		{
			return method_10<int>("GetReferencedTag", new Class276.Enum20[1] { Class276.Enum20.ValueType }, new object[1] { enumTag });
		}

		public int GetReferencedTag(int tag)
		{
			return method_10<int>("GetReferencedTag", new Class276.Enum20[1] { Class276.Enum20.I4 }, new object[1] { tag });
		}

		public bool HasCharge()
		{
			return method_11<bool>("HasCharge", Array.Empty<object>());
		}

		public bool ReferencesCharge()
		{
			return this.HasReferencedTag(GAME_TAG.CHARGE);
		}

		public bool HasBattlecry()
		{
			return method_11<bool>("HasBattlecry", Array.Empty<object>());
		}

		public bool ReferencesBattlecry()
		{
			return this.HasReferencedTag(GAME_TAG.BATTLECRY);
		}

		public bool CanBeTargetedBySpells()
		{
			return !this.HasTag(GAME_TAG.CANT_BE_TARGETED_BY_SPELLS) && !this.HasTag(GAME_TAG.UNTOUCHABLE);
		}

		public bool CanBeTargetedByHeroPowers()
		{
			return !this.HasTag(GAME_TAG.CANT_BE_TARGETED_BY_HERO_POWERS) && !this.HasTag(GAME_TAG.UNTOUCHABLE);
		}

		public bool CanBeTargetedByBattlecries()
		{
			return !this.HasTag(GAME_TAG.CANT_BE_TARGETED_BY_BATTLECRIES) && !this.HasTag(GAME_TAG.UNTOUCHABLE);
		}

		public bool HasTriggerVisual()
		{
			return method_11<bool>("HasTriggerVisual", Array.Empty<object>());
		}

		public bool HasInspire()
		{
			return method_11<bool>("HasInspire", Array.Empty<object>());
		}

		public bool IsImmune()
		{
			return HasTag(GAME_TAG.IMMUNE) || HasTag(GAME_TAG.UNTOUCHABLE);
		}

		public bool DontShowImmune()
		{
			return this.HasTag(GAME_TAG.DONT_SHOW_IMMUNE);
		}

		public bool IsPoisonous()
		{
			return method_11<bool>("IsPoisonous", Array.Empty<object>());
		}

		public bool HasLifesteal()
		{
			return method_11<bool>("HasLifesteal", Array.Empty<object>());
		}

		public bool HasAura()
		{
			return HasTag(GAME_TAG.AURA);
		}

		public bool HasHealthMin()
		{
			return GetTag(GAME_TAG.HEALTH_MINIMUM)>0;
		}

		public bool ReferencesImmune()
		{
			return this.HasReferencedTag(GAME_TAG.IMMUNE);
		}

		public bool IsEnraged()
		{
			return method_11<bool>("IsEnraged", Array.Empty<object>());
		}

		public bool IsFreeze()
		{
			return HasTag(GAME_TAG.FREEZE);
		}

		public int GetDamage()
		{
			return method_11<int>("GetDamage", Array.Empty<object>());
		}

		public bool IsFrozen()
		{
			return method_11<bool>("IsFrozen", Array.Empty<object>());
		}

		public bool IsAsleep(bool switchedControllers)
		{
			return method_11<bool>("IsAsleep", new object[1] { switchedControllers });
		}

		public bool IsStealthed()
		{
			return method_11<bool>("IsStealthed", Array.Empty<object>());
		}

		public bool ReferencesStealth()
		{
			return this.HasReferencedTag(GAME_TAG.STEALTH);
		}

		public bool HasTaunt()
		{
			return method_11<bool>("HasTaunt", Array.Empty<object>());
		}

		public bool ReferencesTaunt()
		{
			return this.HasReferencedTag(GAME_TAG.TAUNT);
		}

		public bool HasDivineShield()
		{
			return HasTag(GAME_TAG.DIVINE_SHIELD);
		}

		public bool ReferencesDivineShield()
		{
			return this.HasReferencedTag(GAME_TAG.DIVINE_SHIELD);
		}

		public bool ReferencesAutoAttack()
		{
			return method_11<bool>("ReferencesAutoAttack", Array.Empty<object>());
		}

		public bool IsHero()
		{
			return method_11<bool>("IsHero", Array.Empty<object>());
		}

		public bool IsHeroPower()
		{
			return method_11<bool>("IsHeroPower", Array.Empty<object>());
		}

		public bool IsMinion()
		{
			return method_11<bool>("IsMinion", Array.Empty<object>());
		}

		public bool IsSpell()
		{
			return method_11<bool>("IsSpell", Array.Empty<object>());
		}

		public bool IsWeapon()
		{
			return method_11<bool>("IsWeapon", Array.Empty<object>());
		}

		public bool IsElite()
		{
			return method_11<bool>("IsElite", Array.Empty<object>());
		}

		public bool IsHeroSkin()
		{
			return method_11<bool>("IsHeroSkin", Array.Empty<object>());
		}

		public TAG_CARDTYPE GetCardType()
		{
			return method_11<TAG_CARDTYPE>("GetCardType", Array.Empty<object>());
		}

		public bool IsGame()
		{
			return method_11<bool>("IsGame", Array.Empty<object>());
		}

		public bool IsPlayer()
		{
			return method_11<bool>("IsPlayer", Array.Empty<object>());
		}

		public bool IsExhausted()
		{
			return method_11<bool>("IsExhausted", Array.Empty<object>());
		}

		public bool IsAttached()
		{
			return method_11<bool>("IsAttached", Array.Empty<object>());
		}

		public bool IsRecentlyArrived()
		{
			return this.HasTag(GAME_TAG.RECENTLY_ARRIVED);
		}

		public bool IsSecret()
		{
			return method_11<bool>("IsSecret", Array.Empty<object>());
		}

		public bool IsQuest()
		{
			return method_11<bool>("IsQuest", Array.Empty<object>());
		}

		public bool ReferencesSecret()
		{
			return this.HasReferencedTag(GAME_TAG.SECRET);
		}

		public bool CanAttack()
		{
			return !this.HasTag(GAME_TAG.CANT_ATTACK) && !this.HasTag(GAME_TAG.UNTOUCHABLE);
		}

		public bool CannotAttackHeroes()
		{
			return this.HasTag(GAME_TAG.CANNOT_ATTACK_HEROES);
		}

		public bool CanBeAttacked()
		{
			return !this.HasTag(GAME_TAG.CANT_BE_ATTACKED) && !this.HasTag(GAME_TAG.UNTOUCHABLE);
		}

		public bool CanBeTargetedByOpponents()
		{
			return !this.HasTag(GAME_TAG.CANT_BE_TARGETED_BY_OPPONENTS) && !this.HasTag(GAME_TAG.UNTOUCHABLE);
		}

		public bool IsMagnet()
		{
			return this.HasTag(GAME_TAG.MAGNET);
		}

		public int GetNumTurnsInPlay()
		{
			return method_11<int>("GetNumTurnsInPlay", Array.Empty<object>());
		}

		public int GetNumAttacksThisTurn()
		{
			return method_11<int>("GetNumAttacksThisTurn", Array.Empty<object>());
		}

		public TAG_SPELL_SCHOOL GetSpellPowerSchool()
		{
			return method_11<TAG_SPELL_SCHOOL>("GetSpellPowerSchool", Array.Empty<object>());
		}

		public bool HasSpellPower()
		{
			return method_11<bool>("HasSpellPower", Array.Empty<object>());
		}

		public bool HasHeroPowerDamage()
		{
			return method_11<bool>("HasHeroPowerDamage", Array.Empty<object>());
		}

		public bool IsAffectedBySpellPower()
		{
			return method_11<bool>("IsAffectedBySpellPower", Array.Empty<object>());
		}

		public bool HasSpellPowerDouble()
		{
			return method_11<bool>("HasSpellPowerDouble", Array.Empty<object>());
		}

		public bool ReferencesSpellPower()
		{
			return this.HasReferencedTag(GAME_TAG.SPELLPOWER);
		}

		public int GetCost()
		{
			return method_11<int>("GetCost", Array.Empty<object>());
		}

		public int GetATK()
		{
			return method_11<int>("GetATK", Array.Empty<object>());
		}

		public int GetHealth()
		{
			return method_11<int>("GetHealth", Array.Empty<object>());
		}

		public int GetDurability()
		{
			return GetTag(GAME_TAG.DURABILITY);
			//return method_11<int>("GetDurability", Array.Empty<object>());
		}

		public int GetArmor()
		{
			return method_11<int>("GetArmor", Array.Empty<object>());
		}

		public int GetAttached()
		{
			return method_11<int>("GetAttached", Array.Empty<object>());
		}

		public TAG_ZONE GetZone()
		{
			return method_11<TAG_ZONE>("GetZone", Array.Empty<object>());
		}

		public int GetZonePosition()
		{
			return method_11<int>("GetZonePosition", Array.Empty<object>());
		}

		public int GetCreatorId()
		{
			return method_11<int>("GetCreatorId", Array.Empty<object>());
		}

		public int GetControllerId()
		{
			return method_11<int>("GetControllerId", Array.Empty<object>());
		}

		public int GetFatigue()
		{
			return GetTag(GAME_TAG.FATIGUE);
		}

		public int GetWindfury()
		{
			return this.GetTag(GAME_TAG.WINDFURY);
		}

		public bool HasWindfury()
		{
			return method_11<bool>("HasWindfury", Array.Empty<object>());
		}

		public bool ReferencesWindfury()
		{
			return this.HasReferencedTag(GAME_TAG.WINDFURY);
		}

		public int GetExtraAttacksThisTurn()
		{
			return this.GetTag(GAME_TAG.EXTRA_ATTACKS_THIS_TURN);
		}

		public bool HasCombo()
		{
			return method_11<bool>("HasCombo", Array.Empty<object>());
		}

		public bool HasOverload()
		{
			return this.HasTag(GAME_TAG.OVERLOAD);
		}

		public bool HasDeathrattle()
		{
			return method_11<bool>("HasDeathrattle", Array.Empty<object>());
		}

		public bool ReferencesDeathrattle()
		{
			return this.HasReferencedTag(GAME_TAG.DEATHRATTLE);
		}

		public bool IsSilenced()
		{
			return method_11<bool>("IsSilenced", Array.Empty<object>());
		}

		public int GetEntityId()
		{
			return method_11<int>("GetEntityId", Array.Empty<object>());
		}

		public bool IsCharacter()
		{
			return method_11<bool>("IsCharacter", Array.Empty<object>());
		}

		public bool IsItem()
		{
			return GetTag(GAME_TAG.CARDTYPE) == 8;
		}

		public bool IsToken()
		{
			return this.GetTag(GAME_TAG.CARDTYPE) == 9;
		}

		public bool HasCustomKeywordEffect()
		{
			return HasTag(GAME_TAG.CUSTOM_KEYWORD_EFFECT);
		}

		public int GetDisplayedCreatorId()
		{
			return GetTag(GAME_TAG.DISPLAYED_CREATOR);
		}

		public bool IsCoreCard()
		{
			return method_11<bool>("IsCoreCard", Array.Empty<object>());
		}

		public TAG_CLASS GetClass()
		{
			return method_11<TAG_CLASS>("GetClass", Array.Empty<object>());
		}


		public bool IsMultiClass()
		{
			return method_11<bool>("IsMultiClass", Array.Empty<object>());
		}

		public bool IsAllowedInClass(TAG_CLASS classID)
		{
			return method_11<bool>("IsAllowedInClass", new object[1] { classID });
		}

		public TAG_MULTI_CLASS_GROUP GetMultiClassGroup()
		{
			return method_11<TAG_MULTI_CLASS_GROUP>("GetMultiClassGroup", Array.Empty<object>());
		}

		public string GetCardId()
		{
			return method_13("GetCardId");
		}

		public void SetCardId(string cardId)
		{
			method_8("SetCardId", cardId);
		}

		public TAG_CARD_SET GetCardSet()
		{
			return method_11<TAG_CARD_SET>("GetCardSet", Array.Empty<object>());
		}

		public bool HasRush()
		{
			return HasTag(GAME_TAG.RUSH);
		}

		public bool IsTwinspell()
		{
			return method_11<bool>("IsTwinspell", Array.Empty<object>());
		}

		public bool IsSideQuest()
		{
			return method_11<bool>("IsSideQuest", Array.Empty<object>());
		}

		public bool IsSecretOrQuestOrSideQuest()
		{
			return method_11<bool>("IsSecretOrQuestOrSideQuest", Array.Empty<object>());
		}
	}
}
