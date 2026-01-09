using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Buddy.Coroutines;
using log4net;
using Triton.Common.LogUtilities;
using Triton.Game.Mapping;

namespace Triton.Game
{
    /// <summary>
    /// 提供Card对象的扩展方法，用于获取卡牌的各种属性和执行卡牌相关操作
    /// </summary>
    public static class MappingExtensions
    {
        private static readonly ILog ilog_0 = Triton.Common.LogUtilities.Logger.GetLoggerInstanceForType();

        /// <summary>
        /// 获取卡牌的实时剩余生命值
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的实时剩余生命值</returns>
        public static int GetRealTimeRemainingHP(this Card @this)
        {
            return @this.GetEntity().GetRealTimeRemainingHP();
        }

        /// <summary>
        /// 获取卡牌的实时攻击力
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的实时攻击力</returns>
        public static int GetRealTimeAttack(this Card @this)
        {
            return @this.GetEntity().GetRealTimeAttack();
        }

        /// <summary>
        /// 获取卡牌的实时费用
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的实时费用</returns>
        public static int GetRealTimeCost(this Card @this)
        {
            return @this.GetEntity().GetRealTimeCost();
        }

        /// <summary>
        /// 判断卡牌是否具有嘲讽效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌具有嘲讽效果则返回true，否则返回false</returns>
        public static bool HasTaunt(this Card @this)
        {
            if (!@this.GetEntity().IsMinion())
            {
                return false;
            }
            if (@this.GetZone() == GameState.Get().GetFriendlySidePlayer().GetHandZone())
            {
                return @this.GetEntity().HasTaunt();
            }
            if (@this.GetActor() != null && (@this.GetActor().IsSpellActive(SpellType.TAUNT) || @this.GetActor().IsSpellActive(SpellType.TAUNT_PREMIUM)))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 查找卡牌相邻的随从
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>包含相邻随从的列表</returns>
        public static List<Card> FindAdjacentMinions(this Card @this)
        {
            Zone zone = @this.GetZone();
            int zonePosition = @this.GetZonePosition();
            Card cardAtPos = zone.GetCardAtPos(zonePosition - 1);
            Card cardAtPos2 = zone.GetCardAtPos(zonePosition + 1);
            List<Card> list = new List<Card>();
            if (cardAtPos != null)
            {
                list.Add(cardAtPos);
            }
            if (cardAtPos2 != null)
            {
                list.Add(cardAtPos2);
            }
            return list;
        }

        /// <summary>
        /// 执行卡牌抓取操作
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>异步任务</returns>
        public static async Task DoGrab(this Card @this)
        {
            Vector3 center = Client.CardInteractPoint(@this);
            await Client.MoveCursorHumanLike(center);
            Client.LeftClickAt(center);
        }

        /// <summary>
        /// 执行卡牌目标选择操作
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <param name="target">目标卡牌</param>
        /// <returns>异步任务</returns>
        public static async Task DoTargeting(this Card @this, Card target)
        {
            Vector3 center = Client.CardInteractPoint(target);
            await Client.MoveCursorHumanLike(center);
            Client.LeftClickAt(center);
        }

        /// <summary>
        /// 取消卡牌操作
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        public static void Cancel(this Card @this)
        {
            Client.RightClickAt(Client.CardInteractPoint(@this));
        }



        //         配套Client.cs无延迟版本光速打牌
        /// <summary>
        /// 执行攻击操作（无延迟版本）
        /// </summary>
        /// <param name="this">攻击者卡牌</param>
        /// <param name="attackee">被攻击者卡牌</param>
        /// <returns>异步任务</returns>
        public static async Task DoAttack(this Card @this, Card attackee)
        {
            // 获取坐标（复用现有方法）
            Vector3 attackerPos = Client.CardInteractPoint(@this);
            Vector3 targetPos = Client.CardInteractPoint(attackee);

            // 极速点击序列（无延迟版本）
            Client.InstantLeftClick(attackerPos);
            Client.InstantLeftClick(targetPos);
        }


        //此版本适配Client.cs的3点模拟快速打牌版本
        /*    public static async Task DoAttack(this Card @this, Card attackee)
            {
                using (TritonHs.Memory.TemporaryCacheState(enabledTemporarily: false))
                {
                    Vector3 center = Client.CardInteractPoint(@this);
                    Vector3 center2 = Client.CardInteractPoint(attackee);
                    await Client.MoveCursorHumanLike(center);
                    Client.LeftClickAt(center);
                    Stopwatch stopwatch = Stopwatch.StartNew();
                    while (!TargetReticleManager.Get().IsActive())
                    {
                        using (TritonHs.Memory.ReleaseFrame(reacquireAsHardLock: true))
                        {
                            Thread.Sleep(0);
                        }
                        if (stopwatch.ElapsedMilliseconds > 400L)
                        {
                            ilog_0.ErrorFormat("[DoAttack] {0} elapsed and no card was picked up to attack with.", stopwatch.ElapsedMilliseconds);
                            return;
                        }
                    }
                    await Client.MoveCursorHumanLike(center2);
                    Client.LeftClickAt(center2);
                }
            }*/


        /// <summary>
        /// 获取卡牌ID
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌ID字符串</returns>
        public static string GetCardId(this Card @this)
        {
            return @this.GetEntity().GetCardId();
        }

        /// <summary>
        /// 判断卡牌是否具有冲锋效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌具有冲锋效果则返回true，否则返回false</returns>
        public static bool HasCharge(this Card @this)
        {
            return @this.GetEntity().HasCharge();
        }

        /// <summary>
        /// 判断卡牌是否引用冲锋效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌引用冲锋效果则返回true，否则返回false</returns>
        public static bool ReferencesCharge(this Card @this)
        {
            return @this.GetEntity().ReferencesCharge();
        }

        /// <summary>
        /// 判断卡牌是否具有战吼效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌具有战吼效果则返回true，否则返回false</returns>
        public static bool HasBattlecry(this Card @this)
        {
            return @this.GetEntity().HasBattlecry();
        }

        /// <summary>
        /// 判断卡牌是否引用战吼效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌引用战吼效果则返回true，否则返回false</returns>
        public static bool ReferencesBattlecry(this Card @this)
        {
            return @this.GetEntity().ReferencesBattlecry();
        }

        /// <summary>
        /// 判断卡牌是否可以被法术指定为目标
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌可以被法术指定为目标则返回true，否则返回false</returns>
        public static bool CanBeTargetedBySpells(this Card @this)
        {
            return @this.GetEntity().CanBeTargetedBySpells();
        }

        /// <summary>
        /// 判断卡牌是否可以被英雄技能指定为目标
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌可以被英雄技能指定为目标则返回true，否则返回false</returns>
        public static bool CanBeTargetedByHeroPowers(this Card @this)
        {
            return @this.GetEntity().CanBeTargetedByHeroPowers();
        }

        /// <summary>
        /// 判断卡牌是否具有触发视觉效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌具有触发视觉效果则返回true，否则返回false</returns>
        public static bool HasTriggerVisual(this Card @this)
        {
            return @this.GetEntity().HasTriggerVisual();
        }

        /// <summary>
        /// 判断卡牌是否免疫
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌免疫则返回true，否则返回false</returns>
        public static bool IsImmune(this Card @this)
        {
            return @this.GetEntity().IsImmune();
        }

        /// <summary>
        /// 判断卡牌是否具有剧毒效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌具有剧毒效果则返回true，否则返回false</returns>
        public static bool IsPoisonous(this Card @this)
        {
            return @this.GetEntity().IsPoisonous();
        }

        /// <summary>
        /// 判断卡牌是否具有生命值最小值
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌具有生命值最小值则返回true，否则返回false</returns>
        public static bool HasHealthMin(this Card @this)
        {
            return @this.GetEntity().HasHealthMin();
        }

        /// <summary>
        /// 判断卡牌是否引用免疫效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌引用免疫效果则返回true，否则返回false</returns>
        public static bool ReferencesImmune(this Card @this)
        {
            return @this.GetEntity().ReferencesImmune();
        }

        /// <summary>
        /// 判断卡牌是否处于激怒状态
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌处于激怒状态则返回true，否则返回false</returns>
        public static bool IsEnraged(this Card @this)
        {
            return @this.GetEntity().IsEnraged();
        }

        /// <summary>
        /// 判断卡牌是否是冻结法术
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌是冻结法术则返回true，否则返回false</returns>
        public static bool IsFreeze(this Card @this)
        {
            return @this.GetEntity().IsFreeze();
        }

        /// <summary>
        /// 获取卡牌受到的伤害
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌受到的伤害值</returns>
        public static int GetDamage(this Card @this)
        {
            return @this.GetEntity().GetDamage();
        }

        /// <summary>
        /// 判断卡牌是否被冻结
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌被冻结则返回true，否则返回false</returns>
        public static bool IsFrozen(this Card @this)
        {
            return @this.GetEntity().IsFrozen();
        }

        /// <summary>
        /// 判断卡牌是否具有潜行效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌具有潜行效果则返回true，否则返回false</returns>
        public static bool IsStealthed(this Card @this)
        {
            return @this.GetEntity().IsStealthed();
        }

        /// <summary>
        /// 判断卡牌是否引用潜行效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌引用潜行效果则返回true，否则返回false</returns>
        public static bool ReferencesStealth(this Card @this)
        {
            return @this.GetEntity().ReferencesStealth();
        }

        /// <summary>
        /// 判断卡牌是否引用嘲讽效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌引用嘲讽效果则返回true，否则返回false</returns>
        public static bool ReferencesTaunt(this Card @this)
        {
            return @this.GetEntity().ReferencesTaunt();
        }

        /// <summary>
        /// 判断卡牌是否具有圣盾效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌具有圣盾效果则返回true，否则返回false</returns>
        public static bool HasDivineShield(this Card @this)
        {
            return @this.GetEntity().HasDivineShield();
        }

        /// <summary>
        /// 判断卡牌是否引用自动攻击效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌引用自动攻击效果则返回true，否则返回false</returns>
        public static bool ReferencesAutoAttack(this Card @this)
        {
            return @this.GetEntity().ReferencesAutoAttack();
        }

        /// <summary>
        /// 判断卡牌是否引用圣盾效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌引用圣盾效果则返回true，否则返回false</returns>
        public static bool ReferencesDivineShield(this Card @this)
        {
            return @this.GetEntity().ReferencesDivineShield();
        }

        /// <summary>
        /// 判断卡牌是否是英雄
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌是英雄则返回true，否则返回false</returns>
        public static bool IsHero(this Card @this)
        {
            return @this.GetEntity().IsHero();
        }

        /// <summary>
        /// 判断卡牌是否是英雄技能
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌是英雄技能则返回true，否则返回false</returns>
        public static bool IsHeroPower(this Card @this)
        {
            return @this.GetEntity().IsHeroPower();
        }

        /// <summary>
        /// 判断卡牌是否是随从
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌是随从则返回true，否则返回false</returns>
        public static bool IsMinion(this Card @this)
        {
            return @this.GetEntity().IsMinion();
        }

        /// <summary>
        /// 判断卡牌是否是法术
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌是法术则返回true，否则返回false</returns>
        public static bool IsSpell(this Card @this)
        {
            return @this.GetEntity().IsSpell();
        }

        /// <summary>
        /// 判断卡牌是否是武器
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌是武器则返回true，否则返回false</returns>
        public static bool IsWeapon(this Card @this)
        {
            return @this.GetEntity().IsWeapon();
        }

        /// <summary>
        /// 判断卡牌是否是精英
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌是精英则返回true，否则返回false</returns>
        public static bool IsElite(this Card @this)
        {
            return @this.GetEntity().IsElite();
        }

        /// <summary>
        /// 判断卡牌是否是游戏
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌是游戏则返回true，否则返回false</returns>
        public static bool IsGame(this Card @this)
        {
            return @this.GetEntity().IsGame();
        }

        /// <summary>
        /// 判断卡牌是否是玩家
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌是玩家则返回true，否则返回false</returns>
        public static bool IsPlayer(this Card @this)
        {
            return @this.GetEntity().IsPlayer();
        }

        /// <summary>
        /// 判断卡牌是否是增益效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌是增益效果则返回true，否则返回false</returns>
        public static bool IsEnchantment(this Card @this)
        {
            return @this.GetEntity().IsEnchantment();
        }

        /// <summary>
        /// 判断卡牌是否已疲惫
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌已疲惫则返回true，否则返回false</returns>
        public static bool IsExhausted(this Card @this)
        {
            return @this.GetEntity().IsExhausted();
        }

        /// <summary>
        /// 判断卡牌是否已附加
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌已附加则返回true，否则返回false</returns>
        public static bool IsAttached(this Card @this)
        {
            return @this.GetEntity().IsAttached();
        }

        /// <summary>
        /// 判断卡牌是否最近到达
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌最近到达则返回true，否则返回false</returns>
        public static bool IsRecentlyArrived(this Card @this)
        {
            return @this.GetEntity().IsRecentlyArrived();
        }

        /// <summary>
        /// 判断卡牌是否是奥秘
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌是奥秘则返回true，否则返回false</returns>
        public static bool IsSecret(this Card @this)
        {
            return @this.GetEntity().IsSecret();
        }

        /// <summary>
        /// 判断卡牌是否引用奥秘效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌引用奥秘效果则返回true，否则返回false</returns>
        public static bool ReferencesSecret(this Card @this)
        {
            return @this.GetEntity().ReferencesSecret();
        }

        /// <summary>
        /// 判断卡牌是否可以攻击
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌可以攻击则返回true，否则返回false</returns>
        public static bool CanAttack(this Card @this)
        {
            return @this.GetEntity().CanAttack();
        }

        /// <summary>
        /// 判断卡牌是否可以被攻击
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌可以被攻击则返回true，否则返回false</returns>
        public static bool CanBeAttacked(this Card @this)
        {
            return @this.GetEntity().CanBeAttacked();
        }

        /// <summary>
        /// 判断卡牌是否可以被对手指定为目标
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌可以被对手指定为目标则返回true，否则返回false</returns>
        public static bool CanBeTargetedByOpponents(this Card @this)
        {
            return @this.GetEntity().CanBeTargetedByOpponents();
        }

        /// <summary>
        /// 判断卡牌是否是磁力
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌是磁力则返回true，否则返回false</returns>
        public static bool IsMagnet(this Card @this)
        {
            return @this.GetEntity().IsMagnet();
        }

        /// <summary>
        /// 获取卡牌在场上的回合数
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌在场上的回合数</returns>
        public static int GetNumTurnsInPlay(this Card @this)
        {
            return @this.GetEntity().GetNumTurnsInPlay();
        }

        /// <summary>
        /// 获取卡牌本回合的攻击次数
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌本回合的攻击次数</returns>
        public static int GetNumAttacksThisTurn(this Card @this)
        {
            return @this.GetEntity().GetNumAttacksThisTurn();
        }

        /// <summary>
        /// 获取卡牌的法术强度
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的法术强度</returns>
        public static int GetSpellPower(this Card @this)
        {
            return (int)@this.GetEntity().GetSpellPowerSchool();
        }

        /// <summary>
        /// 判断卡牌是否具有法术强度
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌具有法术强度则返回true，否则返回false</returns>
        public static bool HasSpellPower(this Card @this)
        {
            return @this.GetEntity().HasSpellPower();
        }

        /// <summary>
        /// 判断卡牌是否受法术强度影响
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌受法术强度影响则返回true，否则返回false</returns>
        public static bool IsAffectedBySpellPower(this Card @this)
        {
            return @this.GetEntity().IsAffectedBySpellPower();
        }

        /// <summary>
        /// 判断卡牌是否具有双倍法术强度
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌具有双倍法术强度则返回true，否则返回false</returns>
        public static bool HasSpellPowerDouble(this Card @this)
        {
            return @this.GetEntity().HasSpellPowerDouble();
        }

        /// <summary>
        /// 判断卡牌是否引用法术强度
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌引用法术强度则返回true，否则返回false</returns>
        public static bool ReferencesSpellPower(this Card @this)
        {
            return @this.GetEntity().ReferencesSpellPower();
        }

        /// <summary>
        /// 获取卡牌的费用
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的费用</returns>
        public static int GetCost(this Card @this)
        {
            return @this.GetEntity().GetCost();
        }

        /// <summary>
        /// 获取卡牌的攻击力
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的攻击力</returns>
        public static int GetATK(this Card @this)
        {
            return @this.GetEntity().GetATK();
        }

        /// <summary>
        /// 获取卡牌的附加值
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的附加值</returns>
        public static int GetAttached(this Card @this)
        {
            return @this.GetEntity().GetAttached();
        }

        /// <summary>
        /// 获取卡牌的耐久度
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的耐久度</returns>
        public static int GetDurability(this Card @this)
        {
            return @this.GetEntity().GetDurability();
        }

        /// <summary>
        /// 获取卡牌的护甲值
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的护甲值</returns>
        public static int GetArmor(this Card @this)
        {
            return @this.GetEntity().GetArmor();
        }

        /// <summary>
        /// 获取卡牌的创建者ID
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的创建者ID</returns>
        public static int GetCreatorId(this Card @this)
        {
            return @this.GetEntity().GetCreatorId();
        }

        /// <summary>
        /// 获取卡牌的控制者ID
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的控制者ID</returns>
        public static int GetControllerId(this Card @this)
        {
            return @this.GetEntity().GetControllerId();
        }

        /// <summary>
        /// 获取卡牌的疲劳值
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的疲劳值</returns>
        public static int GetFatigue(this Card @this)
        {
            return @this.GetEntity().GetFatigue();
        }

        /// <summary>
        /// 获取卡牌的风怒值
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的风怒值</returns>
        public static int GetWindfury(this Card @this)
        {
            return @this.GetEntity().GetWindfury();
        }

        /// <summary>
        /// 判断卡牌是否具有风怒效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌具有风怒效果则返回true，否则返回false</returns>
        public static bool HasWindfury(this Card @this)
        {
            return @this.GetEntity().HasWindfury();
        }

        /// <summary>
        /// 判断卡牌是否引用风怒效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌引用风怒效果则返回true，否则返回false</returns>
        public static bool ReferencesWindfury(this Card @this)
        {
            return @this.GetEntity().ReferencesWindfury();
        }

        /// <summary>
        /// 判断卡牌是否具有连击效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌具有连击效果则返回true，否则返回false</returns>
        public static bool HasCombo(this Card @this)
        {
            return @this.GetEntity().HasCombo();
        }

        /// <summary>
        /// 判断卡牌是否具有过载效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌具有过载效果则返回true，否则返回false</returns>
        public static bool HasOverload(this Card @this)
        {
            return @this.GetEntity().HasOverload();
        }

        /// <summary>
        /// 判断卡牌是否具有亡语效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌具有亡语效果则返回true，否则返回false</returns>
        public static bool HasDeathrattle(this Card @this)
        {
            return @this.GetEntity().HasDeathrattle();
        }

        /// <summary>
        /// 判断卡牌是否引用亡语效果
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌引用亡语效果则返回true，否则返回false</returns>
        public static bool ReferencesDeathrattle(this Card @this)
        {
            return @this.GetEntity().ReferencesDeathrattle();
        }

        /// <summary>
        /// 判断卡牌是否被沉默
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌被沉默则返回true，否则返回false</returns>
        public static bool IsSilenced(this Card @this)
        {
            return @this.GetEntity().IsSilenced();
        }

        /// <summary>
        /// 获取卡牌的实体ID
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的实体ID</returns>
        public static int GetEntityId(this Card @this)
        {
            return @this.GetEntity().GetEntityId();
        }

        /// <summary>
        /// 判断卡牌是否是角色
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌是角色则返回true，否则返回false</returns>
        public static bool IsCharacter(this Card @this)
        {
            return @this.GetEntity().IsCharacter();
        }

        /// <summary>
        /// 判断卡牌是否是物品
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌是物品则返回true，否则返回false</returns>
        public static bool IsItem(this Card @this)
        {
            return @this.GetEntity().IsItem();
        }

        /// <summary>
        /// 判断卡牌是否是衍生物
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌是衍生物则返回true，否则返回false</returns>
        public static bool IsToken(this Card @this)
        {
            return @this.GetEntity().IsToken();
        }

        /// <summary>
        /// 判断卡牌是否可以被实时伤害
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌可以被实时伤害则返回true，否则返回false</returns>
        public static bool CanBeDamagedRealTime(this Card @this)
        {
            return @this.GetEntity().CanBeDamagedRealTime();
        }

        /// <summary>
        /// 获取卡牌的生命值
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的生命值</returns>
        public static int GetHealth(this Card @this)
        {
            return @this.GetEntity().GetHealth();
        }

        /// <summary>
        /// 获取卡牌的种族
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的种族</returns>
        public static TAG_RACE GetRace(this Card @this)
        {
            return @this.GetEntity().GetRace();
        }

        /// <summary>
        /// 获取卡牌的附件列表
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的附件实体列表</returns>
        public static List<Entity> GetAttachments(this Card @this)
        {
            return @this.GetEntity().GetAttachments();
        }

        /// <summary>
        /// 获取卡牌的名称
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的名称</returns>
        public static string GetName(this Card @this)
        {
            return @this.GetEntity().GetName();
        }

        /// <summary>
        /// 获取卡牌的稀有度
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>卡牌的稀有度</returns>
        public static TAG_RARITY GetRarity(this Card @this)
        {
            return @this.GetEntity().GetRarity();
        }

        /// <summary>
        /// 判断卡牌是否被增益
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌被增益则返回true，否则返回false</returns>
        public static bool IsEnchanted(this Card @this)
        {
            return @this.GetEntity().IsEnchanted();
        }

        /// <summary>
        /// 判断卡牌是否可以被指定为目标
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌可以被指定为目标则返回true，否则返回false</returns>
        public static bool CanBeTargeted(this Card @this)
        {
            Actor actor = @this.GetActor();
            if (actor == null)
            {
                return false;
            }
            if (actor.GetActorStateType() != ActorStateType.CARD_VALID_TARGET)
            {
                return actor.GetActorStateType() == ActorStateType.CARD_VALID_TARGET_MOUSE_OVER;
            }
            return true;
        }

        /// <summary>
        /// 判断卡牌是否可以使用
        /// </summary>
        /// <param name="this">当前卡牌对象</param>
        /// <returns>如果卡牌可以使用则返回true，否则返回false</returns>
        public static bool CanBeUsed(this Card @this)
        {
            Actor actor = @this.GetActor();
            if (actor == null)
            {
                return false;
            }
            if (actor.GetActorStateType() != ActorStateType.CARD_PLAYABLE && actor.GetActorStateType() != ActorStateType.CARD_COMBO && actor.GetActorStateType() != ActorStateType.CARD_PLAYABLE_MOUSE_OVER)
            {
                return actor.GetActorStateType() == ActorStateType.CARD_COMBO_MOUSE_OVER;
            }
            return true;
        }
    }
}
