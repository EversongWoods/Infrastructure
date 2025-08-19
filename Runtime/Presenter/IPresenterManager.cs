using System;
using System.Collections.Generic;

namespace Origine
{
    public interface IPresenterManager
    {
        void Initialize();

        T Get<T>() where T : PresenterBase;

        PresenterBase Get(Type type);
        PresenterBase Get(string typeNameOrAlias);

        /// <summary>
        /// 遍历所有继承自指定接口的Presenter，并且执行调用
        /// </summary>
        /// <typeparam name="T">相应的接口</typeparam>
        /// <param name="action">指定的调用</param>
        /// <param name="comparison">通过接口进行排序</param>
        void ForEach<T>(Action<T> action, Comparison<T> comparison = null) where T : class;

        void Reset();
    }
}
