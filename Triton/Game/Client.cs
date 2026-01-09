using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Buddy.Coroutines;
using log4net;
using Triton.Common.LogUtilities;
using Triton.Common.Math;
using Triton.Game.Mapping;

using System.Drawing; // 确保此命名空间存在

namespace Triton.Game
{
    /// <summary>
    /// 客户端交互类，提供鼠标点击、移动和游戏对象交互的各种方法
    /// </summary>
    public static class Client
    {
        /// <summary>
        /// 日志记录器实例
        /// </summary>
        private static readonly ILog ilog_0 = Triton.Common.LogUtilities.Logger.GetLoggerInstanceForType();

        /// <summary>
        /// 随机数生成器，基于环境信息初始化种子
        /// </summary>
        public static readonly Random Random = new Random(Environment.TickCount ^ (Environment.MachineName.GetHashCode() + Environment.CurrentManagedThreadId));

        /// <summary>
        /// 鼠标移动后延迟时间（毫秒）
        /// </summary>
        public static int DelayAfterMouseMove = 50;

        /// <summary>
        /// 鼠标点击后延迟时间（毫秒）
        /// </summary>
        public static int DelayAfterMouseClick = 150;

        /// <summary>
        /// 空指针句柄
        /// </summary>
        private static IntPtr intptr_0 = IntPtr.Zero;

        /// <summary>
        /// 执行左键单击操作
        /// </summary>
        public static void ClickLMB()
        {
            PegUI.Get()?.OnAppFocusChanged(focus: true, intptr_0);
            Input.PressLMB();
            PegUI.Get()?.OnAppFocusChanged(focus: true, intptr_0);
            Input.ReleaseLMB();
            using (TritonHs.Memory.ReleaseFrame(reacquireAsHardLock: true))
            {
                Thread.Sleep(DelayAfterMouseClick);
            }
        }

        /// <summary>
        /// 执行右键单击操作
        /// </summary>
        public static void ClickRMB()
        {
            PegUI.Get()?.OnAppFocusChanged(focus: true, intptr_0);
            Input.PressRMB();
            PegUI.Get()?.OnAppFocusChanged(focus: true, intptr_0);
            Input.ReleaseRMB();
            using (TritonHs.Memory.ReleaseFrame(reacquireAsHardLock: true))
            {
                Thread.Sleep(DelayAfterMouseClick);
            }
        }

        /// <summary>
        /// 私有辅助方法，设置鼠标位置并根据条件执行左键点击
        /// </summary>
        /// <param name="int_0">X坐标</param>
        /// <param name="int_1">Y坐标</param>
        /// <param name="bool_0">是否执行点击操作</param>
        private static void smethod_0(int int_0, int int_1, bool bool_0)
        {
            PegUI.Get()?.OnAppFocusChanged(focus: true, intptr_0);
            Input.SetMousePos(int_0, int_1);
            using (TritonHs.Memory.ReleaseFrame(reacquireAsHardLock: true))
            {
                Thread.Sleep(DelayAfterMouseMove);
            }
            if (bool_0)
            {
                ClickLMB();
                return;
            }
            using (TritonHs.Memory.ReleaseFrame(reacquireAsHardLock: true))
            {
                Thread.Sleep(DelayAfterMouseClick);
            }
        }

        /// <summary>
        /// 私有辅助方法，设置鼠标位置并根据条件执行右键点击
        /// </summary>
        /// <param name="int_0">X坐标</param>
        /// <param name="int_1">Y坐标</param>
        /// <param name="bool_0">是否执行点击操作</param>
        private static void smethod_1(int int_0, int int_1, bool bool_0)
        {
            PegUI.Get()?.OnAppFocusChanged(focus: true, intptr_0);
            Input.SetMousePos(int_0, int_1);
            using (TritonHs.Memory.ReleaseFrame(reacquireAsHardLock: true))
            {
                Thread.Sleep(DelayAfterMouseMove);
            }
            if (bool_0)
            {
                ClickRMB();
                return;
            }
            using (TritonHs.Memory.ReleaseFrame(reacquireAsHardLock: true))
            {
                Thread.Sleep(DelayAfterMouseClick);
            }
        }

        /// <summary>
        /// 在指定相机坐标系中执行左键点击操作
        /// </summary>
        /// <param name="camera_0">目标相机</param>
        /// <param name="vector3_0">世界坐标</param>
        /// <param name="bool_0">是否执行点击操作</param>
        private static void smethod_2(Camera camera_0, Triton.Game.Mapping.Vector3 vector3_0, bool bool_0)
        {
            if (camera_0 != null)
            {
                Triton.Game.Mapping.Vector3 vector = camera_0.WorldToScreenPoint(vector3_0);
                //ilog_0.InfoFormat("[ClickPositionInfo] Position :{0},{1},{2}", (int)vector.X, Screen.Height - (int)vector.Y, bool_0);
                smethod_0((int)vector.X, Screen.Height - (int)vector.Y, bool_0);
            }
        }

        /// <summary>
        /// 在指定相机坐标系中执行右键点击操作
        /// </summary>
        /// <param name="camera_0">目标相机</param>
        /// <param name="vector3_0">世界坐标</param>
        /// <param name="bool_0">是否执行点击操作</param>
        private static void smethod_3(Camera camera_0, Triton.Game.Mapping.Vector3 vector3_0, bool bool_0)
        {
            if (camera_0 != null)
            {
                Triton.Game.Mapping.Vector3 vector = camera_0.WorldToScreenPoint(vector3_0);
                smethod_1((int)vector.X, Screen.Height - (int)vector.Y, bool_0);
            }
        }

        /// <summary>
        /// 在指定屏幕坐标处执行左键点击
        /// </summary>
        /// <param name="cx">X坐标</param>
        /// <param name="cy">Y坐标</param>
        public static void LeftClickAt(int cx, int cy)
        {
            smethod_0(cx, cy, bool_0: true);
        }

        /// <summary>
        /// 在主相机坐标系中执行左键点击
        /// </summary>
        /// <param name="center">世界坐标</param>
        public static void LeftClickAt(Triton.Game.Mapping.Vector3 center)
        {
            smethod_2(Camera.Main, center, bool_0: true);
        }

        /// <summary>
        /// 在对话框相机坐标系中执行左键点击
        /// </summary>
        /// <param name="center">世界坐标</param>
        public static void LeftClickAtDialog(Triton.Game.Mapping.Vector3 center)
        {
            smethod_2(BaseUI.Get().GetBnetCamera(), center, bool_0: true);
        }

        /// <summary>
        /// 在指定屏幕坐标处执行右键点击
        /// </summary>
        /// <param name="cx">X坐标</param>
        /// <param name="cy">Y坐标</param>
        public static void RightClickAt(int cx, int cy)
        {
            smethod_1(cx, cy, bool_0: true);
        }

        /// <summary>
        /// 在主相机坐标系中执行右键点击
        /// </summary>
        /// <param name="center">世界坐标</param>
        public static void RightClickAt(Triton.Game.Mapping.Vector3 center)
        {
            smethod_3(Camera.Main, center, bool_0: true);
        }

        /// <summary>
        /// 在对话框相机坐标系中执行右键点击
        /// </summary>
        /// <param name="center">世界坐标</param>
        public static void RightClickAtDialog(Triton.Game.Mapping.Vector3 center)
        {
            smethod_3(BaseUI.Get().GetBnetCamera(), center, bool_0: true);
        }

        /// <summary>
        /// 将鼠标悬停在指定屏幕坐标上
        /// </summary>
        /// <param name="cx">X坐标</param>
        /// <param name="cy">Y坐标</param>
        public static void MouseOver(int cx, int cy)
        {
            smethod_0(cx, cy, bool_0: false);
        }

        /// <summary>
        /// 将鼠标悬停在主相机坐标系中的指定位置
        /// </summary>
        /// <param name="center">世界坐标</param>
        public static void MouseOver(Triton.Game.Mapping.Vector3 center)
        {
            smethod_2(Camera.Main, center, bool_0: false);
        }

        /// <summary>
        /// 将鼠标悬停在对话框相机坐标系中的指定位置
        /// </summary>
        /// <param name="center">世界坐标</param>
        public static void MouseOverDialog(Triton.Game.Mapping.Vector3 center)
        {
            smethod_2(BaseUI.Get().GetBnetCamera(), center, bool_0: false);
        }

        /// <summary>
        /// 获取卡牌的交互点坐标
        /// </summary>
        /// <param name="card">目标卡牌</param>
        /// <returns>交互点的世界坐标</returns>
        public static Triton.Game.Mapping.Vector3 CardInteractPoint(Card card)
        {
            Actor actor = card.GetActor();
            if (actor == null)
            {
                return new Triton.Game.Mapping.Vector3(0f, 0f, 0f);
            }
            return actor.m_costTextMesh?.m_TextMeshGameObject?.Renderer?.Bounds.m_Center ?? actor.Transform.Position;
        }

        /// <summary>
        /// 生成贝塞尔曲线点（极限瞬移版本）
        /// </summary>
        /// <param name="start">起始点</param>
        /// <param name="end">结束点</param>
        /// <returns>包含起始点和结束点的列表</returns>
        // Client.cs  极端瞬移版本
        public static List<Vector2i> GenerateBezierPoints(Vector2i start, Vector2i end)
        {
            // 极限模式：直线两点直达
            return new List<Vector2i> { start, end };
        }

        /// <summary>
        /// 以人类行为模拟的方式移动光标到指定位置（国服专用版本）
        /// </summary>
        /// <param name="center">目标世界坐标</param>
        /// <returns>异步任务</returns>
        // Client.cs 修改后的国服专用版本
        public static async Task MoveCursorHumanLike(Triton.Game.Mapping.Vector3 center)
        {
            // 精确坐标计算（保持原有逻辑）
            Triton.Game.Mapping.Vector3 vector = Camera.Main.WorldToScreenPoint(center);
            Vector2i end = new Vector2i((int)vector.X, Screen.Height - (int)vector.Y);

            // 阶段1：必要的基础延迟（复用现有参数）
            await Coroutine.Sleep(Client.DelayAfterMouseMove);

            // 阶段2：精确瞬移核心
            Input.SetMousePos(end.X, end.Y);

            // 阶段3：智能动画检测（基于现有PowerProcessor）
            var processor = GameState.Get()?.GetPowerProcessor();
            if (processor != null)
            {
                DateTime timeout = DateTime.Now.AddMilliseconds(2000);
                while (processor.HasTaskLists() && DateTime.Now < timeout)
                {
                    await Coroutine.Sleep(50);
                    processor = GameState.Get().GetPowerProcessor(); // 状态刷新
                }
            }

            // 阶段4：最终确认延迟（动态计算）
            int finalDelay = Math.Max(50, Client.DelayAfterMouseClick - 80);
            await Coroutine.Sleep(finalDelay);
        }

        /// <summary>
        /// 瞬时左键点击，绕过常规延迟
        /// </summary>
        /// <param name="pos">目标世界坐标</param>
        public static void InstantLeftClick(Triton.Game.Mapping.Vector3 pos)
        {
            // 复用现有坐标转换逻辑
            Triton.Game.Mapping.Vector3 screenPos = Camera.Main.WorldToScreenPoint(pos);
            int screenX = (int)screenPos.X;
            int screenY = Screen.Height - (int)screenPos.Y;

            // 绕过标准点击流程（直接调用底层输入）
            Input.SetMousePos(screenX, screenY);
            Input.PressLMB();
            Input.ReleaseLMB();

            // 禁用后续延迟（修改现有静态参数）
            DelayAfterMouseClick = 0;
        }
        /*
        // Client.cs  3点模拟正常人版本
        public static List<Vector2i> GenerateBezierPoints(Vector2i start, Vector2i end)
        {
            // 三点路径：起点、中点、终点
            Vector2i control = new Vector2i(
                (start.X + end.X) / 2,
                (start.Y + end.Y) / 2 + 50  // 中间点向上偏移50像素形成弧度
            );

            return new List<Vector2i>
    {
        start,
        control,
        end
    };
        }


        public static async Task MoveCursorHumanLike(Triton.Game.Mapping.Vector3 center)
        {
            Triton.Game.Mapping.Vector3 vector = Camera.Main.WorldToScreenPoint(center);
            Vector2i end = new Vector2i(
                (int)vector.X,
                Screen.Height - (int)vector.Y
            );

            // 通过 ProcessHookManager 获取当前鼠标位置
            ProcessHookManager.ReadScreenToClient(out int currentX, out int currentY, out int _);
            Vector2i startPos = new Vector2i(currentX, currentY);

            // 三点路径生成
            List<Vector2i> points = GenerateBezierPoints(startPos, end);

            foreach (Vector2i point in points)
            {
                // 强制创建临时变量用于 ref 传递
                Vector2i currentPoint = point;
                Vector2i tempEnd = end;

                // 设置鼠标位置
                Input.SetMousePos(currentPoint.X, currentPoint.Y);

                // 固定1ms延迟
                await Coroutine.Sleep(1);

                // 终点额外补帧（确保坐标精准）
                if (Vector2i.Distance(ref currentPoint, ref tempEnd) < 5)
                {
                    Input.SetMousePos(end.X, end.Y);
                }
            }
        }*/

    }
}