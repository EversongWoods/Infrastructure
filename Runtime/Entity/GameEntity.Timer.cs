using System;

using R3;
using R3.Triggers;

namespace Origine
{
    public partial class GameEntity
    {
        public void RegisterTimerUntilDestroy(float durTime, float period, Action<Unit> action)
        {
            Observable
               .Timer(TimeSpan.FromSeconds(durTime), TimeSpan.FromSeconds(period))
               .SubscribeOnMainThread()
               .Subscribe(action).AddTo(Self);
        }

        /// <summary>
        /// 注册更新
        /// </summary>
        /// <param name="action"></param>
        public void RegisterUpdate(Action<Unit> action)
        {
            Observable.EveryUpdate()
                .Subscribe(action)
                .AddTo(Self);
        }

        public void RegisterDelayUntilDestroy(float tick, Action<Unit> action)
        {
            Observable
               .Timer(TimeSpan.FromSeconds(tick))
               .SubscribeOnMainThread()
               .Subscribe(action).AddTo(Self);
        }
    }
}