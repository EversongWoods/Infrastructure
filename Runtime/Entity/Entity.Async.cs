using R3;

using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;

namespace Origine
{
    public partial class Entity
    {
        /// <summary>
        /// 所有订阅引用的集成对象，用于在适当时机统一释放
        /// </summary>
        protected readonly CompositeDisposable disposables = new CompositeDisposable();

        public IDisposable RegisterTimer(float period, Action action) => RegisterTimer(0, period, action);

        public IDisposable RegisterTimer(float durTime, float period, Action action)
        {
            var disposable = Observable
                .Timer(TimeSpan.FromSeconds(durTime), TimeSpan.FromSeconds(period))
                .SubscribeOnMainThread()
                .Subscribe(_ => action?.Invoke());
            disposable.AddTo(disposables);
            return disposable;
        }

        public IDisposable RegisterDelay(float seconds, Action action)
        {
            IDisposable disposable = null;
            disposable = Observable
                .Timer(TimeSpan.FromSeconds(seconds))
                .SubscribeOnMainThread()
                .Subscribe(l =>
                {
                    action?.Invoke();
                    disposable?.Dispose();
                    disposables.Remove(disposable);
                });

            disposable.AddTo(disposables);
            return disposable;
        }
    }
}