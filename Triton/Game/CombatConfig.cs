namespace Triton.Game
{
    public class CombatConfig
    {
        public int PollingInterval = 20;   // 动画检测间隔(ms)
        public int MaxWaitTime = 2000;     // 最大等待时间(ms)
        public bool BypassAnimation = false; // 是否跳过动画
    }
}