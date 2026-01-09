using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security;
using System.Threading;
using System.Threading.Tasks;
using Buddy.Coroutines;
using log4net;
using Triton.Common.LogUtilities;
using Triton.Common.Math;
using Triton.Game.Mapping;
using MappingVector3 = Triton.Game.Mapping.Vector3;
using MathVector3 = Triton.Common.Math.Vector3;

namespace Triton.Game
{
    /// <summary>
    /// 表示炉石传说游戏中的卡牌对象，封装了卡牌的各种属性和操作方法
    /// </summary>
    public class HSCard
    {
        [Serializable]
        [CompilerGenerated]
        private sealed class Class241
        {
            public static Class241 abc;

            public static Func<Entity, int> abc__106_0;

            public static Func<Entity, string> abc__108_0;

            public static Func<Entity, bool> abc__110_0;

            public static Func<Entity, HSCard> abc__110_1;

            static Class241()
            {
                abc = new Class241();
            }

            internal int method_0(Entity entity_0)
            {
                return entity_0.GetEntityId();
            }

            internal string method_1(Entity entity_0)
            {
                return entity_0.GetCardId();
            }

            internal bool method_2(Entity entity_0)
            {
                return entity_0 != null;
            }

            internal HSCard method_3(Entity entity_0)
            {
                return new HSCard(entity_0);
            }
        }


        private static ILog ilog_0;

        [CompilerGenerated]
        private Entity entity_0;

        internal Entity Entity_0 { get; private set; }

        /// <summary>
        /// 获取卡牌的Card对象
        /// </summary>
        public Card Card => Entity_0.GetCard();

        /// <summary>
        /// 获取卡牌当前生命值
        /// </summary>
        public int Health => Entity_0.GetRealTimeRemainingHP();

        /// <summary>
        /// 获取卡牌当前攻击力
        /// </summary>
        public int Attack => Entity_0.GetRealTimeAttack();

        /// <summary>
        /// 获取卡牌当前消耗
        /// </summary>
        public int Cost => Entity_0.GetRealTimeCost();

        /// <summary>
        /// 获取卡牌ID
        /// </summary>
        public string Id => Entity_0.GetCardId();

        /// <summary>
        /// 获取卡牌种族
        /// </summary>
        public TAG_RACE Race => Entity_0.GetRace();

        /// <summary>
        /// 获取卡牌名称
        /// </summary>
        public string Name => Entity_0.GetName();

        /// <summary>
        /// 获取卡牌稀有度
        /// </summary>
        public TAG_RARITY Rarity => Entity_0.GetRarity();

        /// <summary>
        /// 获取卡牌耐久度
        /// </summary>
        public int Durability => Entity_0.GetDurability();

        /// <summary>
        /// 获取卡牌职业
        /// </summary>
        public TAG_CLASS Class => Entity_0.GetClass();

        /// <summary>
        /// 判断卡牌是否具有嘲讽效果
        /// </summary>
        public bool HasTaunt
        {
            get
            {
                if (!Entity_0.IsMinion())
                {
                    return false;
                }
                if (Card.GetZone() == GameState.Get().GetFriendlySidePlayer().GetHandZone())
                {
                    return Entity_0.HasTaunt();
                }
                if (Card.GetActor() != null)
                {
                    if (!Card.GetActor().IsSpellActive(SpellType.TAUNT))
                    {
                        return Card.GetActor().IsSpellActive(SpellType.TAUNT_PREMIUM);
                    }
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// 判断卡牌是否具有冲锋效果
        /// </summary>
        public bool HasCharge => Entity_0.HasCharge();

        /// <summary>
        /// 判断卡牌是否具有战吼效果
        /// </summary>
        public bool HasBattlecry => Entity_0.HasBattlecry();

        /// <summary>
        /// 判断卡牌是否可以被法术指定为目标
        /// </summary>
        public bool CanBeTargetedBySpells => Entity_0.CanBeTargetedBySpells();

        /// <summary>
        /// 判断卡牌是否可以被英雄技能指定为目标
        /// </summary>
        public bool CanBeTargetedByHeroPowers => Entity_0.CanBeTargetedByHeroPowers();

        /// <summary>
        /// 判断卡牌是否免疫
        /// </summary>
        public bool IsImmune => Entity_0.IsImmune();

        /// <summary>
        /// 判断卡牌是否具有剧毒效果
        /// </summary>
        public bool IsPoisonous => Entity_0.IsPoisonous();

        /// <summary>
        /// 判断卡牌是否处于激怒状态
        /// </summary>
        public bool IsEnraged => Entity_0.IsEnraged();

        /// <summary>
        /// 判断卡牌是否具有冻结效果
        /// </summary>
        public bool IsFreeze => Entity_0.IsFreeze();

        /// <summary>
        /// 判断卡牌是否被冻结
        /// </summary>
        public bool IsFrozen => Entity_0.IsFrozen();

        /// <summary>
        /// 判断卡牌是否具有潜行效果
        /// </summary>
        public bool IsStealthed => Entity_0.IsStealthed();

        /// <summary>
        /// 判断卡牌是否具有圣盾效果
        /// </summary>
        public bool HasDivineShield => Entity_0.HasDivineShield();

        /// <summary>
        /// 判断卡牌是否为英雄
        /// </summary>
        public bool IsHero => Entity_0.IsHero();

        /// <summary>
        /// 判断卡牌是否为英雄技能
        /// </summary>
        public bool IsHeroPower => Entity_0.IsHeroPower();

        /// <summary>
        /// 判断卡牌是否为随从
        /// </summary>
        public bool IsMinion => Entity_0.IsMinion();

        /// <summary>
        /// 判断卡牌是否为法术
        /// </summary>
        public bool IsSpell => Entity_0.IsSpell();

        /// <summary>
        /// 判断卡牌是否为武器
        /// </summary>
        public bool IsWeapon => Entity_0.IsWeapon();

        /// <summary>
        /// 判断卡牌是否为精英
        /// </summary>
        public bool IsElite => Entity_0.IsElite();

        /// <summary>
        /// 判断卡牌是否为增益效果
        /// </summary>
        public bool IsEnchantment => Entity_0.IsEnchantment();

        /// <summary>
        /// 判断卡牌是否已疲劳
        /// </summary>
        public bool IsExhausted => Entity_0.IsExhausted();

        /// <summary>
        /// 判断卡牌是否已附加
        /// </summary>
        public bool IsAttached => Entity_0.IsAttached();

        /// <summary>
        /// 判断卡牌是否最近到达
        /// </summary>
        public bool IsRecentlyArrived => Entity_0.IsRecentlyArrived();

        /// <summary>
        /// 判断卡牌是否为奥秘
        /// </summary>
        public bool IsSecret => Entity_0.IsSecret();

        /// <summary>
        /// 判断卡牌是否可以攻击
        /// </summary>
        public bool CanAttack => Entity_0.CanAttack();

        /// <summary>
        /// 判断卡牌是否可以被攻击
        /// </summary>
        public bool CanBeAttacked => Entity_0.CanBeAttacked();

        /// <summary>
        /// 获取卡牌默认攻击力
        /// </summary>
        public int DefATK => Entity_0.GetDefATK();

        /// <summary>
        /// 获取卡牌默认消耗
        /// </summary>
        public int DefCost => Entity_0.GetDefCost();

        /// <summary>
        /// 获取卡牌默认耐久度
        /// </summary>
        public int DefDurability => Entity_0.GetDefDurability();

        /// <summary>
        /// 获取卡牌默认生命值
        /// </summary>
        public int DefHealth => Entity_0.GetDefHealth();

        /// <summary>
        /// 获取卡牌调试名称
        /// </summary>
        public string DebugName => Entity_0.GetDebugName();

        /// <summary>
        /// 获取卡牌实体ID
        /// </summary>
        public int EntityId => Entity_0.GetEntityId();

        /// <summary>
        /// 获取卡牌控制器ID
        /// </summary>
        public int ControllerId => Entity_0.GetControllerId();

        /// <summary>
        /// 获取卡牌创建者ID
        /// </summary>
        public int CreatorId => Entity_0.GetCreatorId();

        /// <summary>
        /// 获取卡牌本回合攻击次数
        /// </summary>
        public int NumAttackThisTurn => Entity_0.GetNumAttacksThisTurn();

        /// <summary>
        /// 获取卡牌在区域中的位置
        /// </summary>
        public int ZonePosition => Entity_0.GetZonePosition();

        /// <summary>
        /// 获取卡牌当前活力值
        /// </summary>
        public int CurrentVitality => Entity_0.GetCurrentVitality();

        /// <summary>
        /// 获取卡牌当前耐久度
        /// </summary>
        public int CurrentDurability => Entity_0.GetCurrentDurability();

        /// <summary>
        /// 判断卡牌是否有子卡牌
        /// </summary>
        public bool HasSubCards => Entity_0.HasSubCards();

        /// <summary>
        /// 获取附加实体ID列表
        /// </summary>
        public List<int> AttachedEntitiesIds => (from entity_0 in Entity_0.GetAttachments()
                                                 select entity_0.GetEntityId()).ToList();

        /// <summary>
        /// 获取附加卡牌ID列表
        /// </summary>
        public List<string> AttachedCardIds => (from entity_0 in Entity_0.GetAttachments()
                                                select entity_0.GetCardId()).ToList();

        /// <summary>
        /// 获取附加卡牌列表
        /// </summary>
        public List<HSCard> AttachedCards => (from entity_0 in Entity_0.GetAttachments()
                                              where entity_0 != null
                                              select new HSCard(entity_0)).ToList();

        /// <summary>
        /// 判断卡牌是否可以被指定为目标
        /// </summary>
        public bool CanBeTargeted
        {
            get
            {
                Actor actor = Card.GetActor();
                if (actor != null)
                {
                    if (actor.GetActorStateType() != ActorStateType.CARD_VALID_TARGET)
                    {
                        return actor.GetActorStateType() == ActorStateType.CARD_VALID_TARGET_MOUSE_OVER;
                    }
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// 判断卡牌是否可以被使用
        /// </summary>
        public bool CanBeUsed
        {
            get
            {
                Actor actor = Card.GetActor();
                if (actor != null)
                {
                    if (actor.GetActorStateType() != ActorStateType.CARD_PLAYABLE && actor.GetActorStateType() != ActorStateType.CARD_COMBO && actor.GetActorStateType() != ActorStateType.CARD_PLAYABLE_MOUSE_OVER)
                    {
                        return actor.GetActorStateType() == ActorStateType.CARD_COMBO_MOUSE_OVER;
                    }
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// 判断卡牌是否可以被对手指定为目标
        /// </summary>
        public bool CanBeTargetedByOpponents => Entity_0.CanBeTargetedByOpponents();

        /// <summary>
        /// 判断卡牌是否为磁力
        /// </summary>
        public bool IsMagnet => Entity_0.IsMagnet();

        /// <summary>
        /// 判断卡牌是否具有法术伤害
        /// </summary>
        public bool HasSpellPower => Entity_0.HasSpellPower();

        /// <summary>
        /// 判断卡牌是否受法术伤害影响
        /// </summary>
        public bool IsAffectedBySpellPower => Entity_0.IsAffectedBySpellPower();

        /// <summary>
        /// 获取卡牌本回合额外攻击次数
        /// </summary>
        public int GetExtraAttacksThisTurn => Entity_0.GetExtraAttacksThisTurn();

        /// <summary>
        /// 判断卡牌是否具有风怒效果
        /// </summary>
        public bool HasWindfury => Entity_0.HasWindfury();

        /// <summary>
        /// 判断卡牌是否具有连击效果
        /// </summary>
        public bool HasCombo => Entity_0.HasCombo();

        /// <summary>
        /// 判断卡牌是否具有过载效果
        /// </summary>
        public bool HasOverload => Entity_0.HasOverload();

        /// <summary>
        /// 判断卡牌是否具有亡语效果
        /// </summary>
        public bool HasDeathrattle => Entity_0.HasDeathrattle();

        /// <summary>
        /// 判断卡牌是否被沉默
        /// </summary>
        public bool IsSilenced => Entity_0.IsSilenced();

        /// <summary>
        /// 判断卡牌是否可以实时受到伤害
        /// </summary>
        public bool CanBeDamagedRealTime => Entity_0.CanBeDamagedRealTime();

        /// <summary>
        /// 判断卡牌是否具有突袭效果
        /// </summary>
        public bool HasRush => Entity_0.HasRush();

        /// <summary>
        /// 使用Card对象初始化HSCard实例
        /// </summary>
        /// <param name="card">卡牌对象</param>
        internal HSCard(Card card)
        {
            Entity_0 = card.GetEntity();
        }

        /// <summary>
        /// 使用Entity对象初始化HSCard实例
        /// </summary>
        /// <param name="entity">实体对象</param>
        internal HSCard(Entity entity)
        {
            Entity_0 = entity;
        }

        /// <summary>
        /// 判断卡牌是否为空
        /// </summary>
        /// <returns>如果卡牌为空则返回true，否则返回false</returns>
        public bool IsNull()
        {
            return Entity_0 == null;
        }

        /// <summary>
        /// 获取卡牌所在区域
        /// </summary>
        /// <returns>卡牌所在区域枚举值</returns>
        public TAG_ZONE GetZone()
        {
            return Entity_0.GetZone();
        }

        private static readonly SemaphoreSlim _pickupSemaphore = new SemaphoreSlim(1, 1);

        /// <summary>
        /// 异步拾取卡牌
        /// </summary>
        /// <param name="timeout">超时时间，默认300毫秒</param>
        /// <returns>异步任务</returns>
        public async Task Pickup(int timeout = 300)
        {
            await _pickupSemaphore.WaitAsync().ConfigureAwait(false);
            try
            {
                await Card.DoGrab().ConfigureAwait(false);
                await CheckHeldCardAsync(timeout).ConfigureAwait(false);
            }
            finally
            {
                _pickupSemaphore.Release();
            }
        }

        /// <summary>
        /// 异步检查手持卡牌状态
        /// </summary>
        /// <param name="timeout">超时时间</param>
        /// <returns>异步任务</returns>
        private async Task CheckHeldCardAsync(int timeout)
        {
            var sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < timeout)
            {
                await Coroutine.Sleep(20).ConfigureAwait(false);
                if (InputManager.Get().GetHeldCard() != null)
                {
                    ilog_0.Info($"[闪电抓取] 抓取成功 {sw.ElapsedMilliseconds}ms");
                    return;
                }
            }
            ilog_0.Warn($"[闪电抓取] 超时未抓取 {timeout}ms");
        }





        /// <summary>
        /// 获取卡牌标签值
        /// </summary>
        /// <param name="tag">游戏标签枚举</param>
        /// <returns>标签对应的整数值</returns>
        public int GetTag(GAME_TAG tag)
        {
            return Entity_0.GetTag(tag);
        }

        /// <summary>
        /// 异步使用卡牌，目标为友方英雄
        /// </summary>
        /// <returns>异步任务</returns>
        public async Task Use()
        {
            await UseOn(GameState.Get().GetFriendlySidePlayer().GetHeroCard());
        }

        /// <summary>
        /// 异步使用卡牌到指定目标
        /// </summary>
        /// <param name="target">目标卡牌</param>
        /// <returns>异步任务</returns>
        public async Task UseOn(Card target)
        {
            MappingVector3 center = Client.CardInteractPoint(target);
            await Client.MoveCursorHumanLike(center);
            Client.LeftClickAt(center);
        }

        /// <summary>
        /// 异步使用卡牌到指定战场位置
        /// </summary>
        /// <param name="slot">战场位置槽位</param>
        /// <returns>异步任务</returns>
        public async Task UseAt(int slot)
        {
            //ilog_0.InfoFormat("[UseAt] {0}", slot);
            ZonePlay battlefieldZone = GameState.Get().GetFriendlySidePlayer().GetBattlefieldZone();
            int count = battlefieldZone.m_cards.Count;
            MappingVector3 cardPosition;
            if (count == 0)
            {
                cardPosition = battlefieldZone.GetCardPosition(0);
                await Client.MoveCursorHumanLike(cardPosition);
                Client.LeftClickAt(cardPosition);
                cardPosition = default(MappingVector3);
                cardPosition = default(MappingVector3);
                cardPosition = default(MappingVector3);
            }
            else if (slot > count)
            {
                cardPosition = battlefieldZone.GetCardPosition(count - 1);
                cardPosition.X += battlefieldZone.m_slotWidth / 2f;
                await Client.MoveCursorHumanLike(cardPosition);
                await Coroutine.Sleep(250);
                Client.LeftClickAt(cardPosition);
                cardPosition = default(MappingVector3);
                cardPosition = default(MappingVector3);
                cardPosition = default(MappingVector3);
            }
            else
            {
                cardPosition = battlefieldZone.GetCardPosition(slot - 1);
                cardPosition.X -= battlefieldZone.m_slotWidth / 2f;
                await Client.MoveCursorHumanLike(cardPosition);
                await Coroutine.Sleep(250);
                Client.LeftClickAt(cardPosition);
                cardPosition = default(MappingVector3);
                cardPosition = default(MappingVector3);
                cardPosition = default(MappingVector3);
            }
        }

        /// <summary>
        /// 异步对目标进行指定操作
        /// </summary>
        /// <param name="target">目标卡牌</param>
        /// <returns>异步任务</returns>
        public async Task DoTarget(HSCard target)
        {
            await Card.DoTargeting(target.Card);
        }

        /// <summary>
        /// 取消目标选择
        /// </summary>
        public void CancelTarget()
        {
            Card.Cancel();
        }

        /// <summary>
        /// 异步执行攻击操作
        /// </summary>
        /// <param name="attackee">被攻击的卡牌</param>
        /// <returns>异步任务</returns>
        public async Task DoAttack(HSCard attackee)
        {
            await Card.DoAttack(attackee.Card);
        }

        /// <summary>
        /// 切换起手换牌状态
        /// </summary>
		public void ToggleMulliganState()
        {
            Client.LeftClickAt(Client.CardInteractPoint(Card));
        }

        static HSCard()
        {
            ilog_0 = Triton.Common.LogUtilities.Logger.GetLoggerInstanceForType();
        }

        /// <summary>
        /// 异步使用卡牌到屏幕坐标位置
        /// </summary>
        /// <param name="target">目标屏幕坐标</param>
        /// <returns>异步任务</returns>
        public async Task Use(Vector2i target)
        {
            Vector2i startPos = GetPosition();
            List<Vector2i> path = Client.GenerateBezierPoints(startPos, target);

            foreach (Vector2i point in path)
            {
                // 创建临时变量以支持 ref 传递
                Vector2i currentPoint = point;
                Vector2i currentTarget = target;

                // 计算距离（正确使用 ref）
                float remainingDistance = Vector2i.Distance(ref currentPoint, ref currentTarget);

                // 设置鼠标位置
                Input.SetMousePos(currentPoint.X, currentPoint.Y);

                // 末端急速释放
                if (remainingDistance < 20)
                {
                    ReleaseCardImmediately();
                    break;
                }

                // 动态延迟
                int delayMs = (int)(0.5 + remainingDistance / 1000);
                await Coroutine.Sleep(Math.Max(1, delayMs));
            }
        }



        /// <summary>
        /// 获取卡牌在屏幕上的位置
        /// </summary>
        /// <returns>屏幕坐标</returns>
        private Vector2i GetPosition()
        {
            MappingVector3 worldPos = Card.GetActor().Transform.Position;
            MappingVector3 screenPos = Camera.Main.WorldToScreenPoint(worldPos);
            return new Vector2i(
                (int)screenPos.X,
                Screen.Height - (int)screenPos.Y
            );
        }

        /// <summary>
        /// 立即释放卡牌
        /// </summary>
        private void ReleaseCardImmediately()
        {
            Input.ReleaseLMB(); // 触发鼠标左键释放
                                // Card.Release(); // 根据实际API补充
        }


    }
}