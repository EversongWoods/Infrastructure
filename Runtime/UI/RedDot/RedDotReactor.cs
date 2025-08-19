using TCG;

namespace Origine
{
    public struct RedDotEvent
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 红点被点击后立即清除
        /// </summary>
        public bool ClickClear { get; set; }
    }


    /// <summary>
    /// 红点事件参数 
    /// </summary>
    public class RedDotReactor : Reactor<RedDotReactor, RedDotEvent>
    {

    }
}
