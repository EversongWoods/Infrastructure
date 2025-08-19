using System;
using System.Collections.Generic;

using R3;
using Cysharp.Threading.Tasks;

using UnityEngine;

namespace Origine
{
    public interface IUIManager
    {
        GameObject Root { get; }
        IReadOnlyDictionary<Type, GameObject> Prefabs { get; }
        IReadOnlyList<BaseUI> Windows { get; }

        ReactiveCommand<(BaseUI, bool)> UIChangeCommand { get; }

        UniTask InitializeAsync(string rootPath, IList<string> labels = default);

        TChild CreateChild<TParent, TChild>(GameObject parentGo = null)
           where TParent : BaseUI
           where TChild : BaseUI;

        BaseUI Show(string name, bool exclude = false);

        void SetResolution(float? x = null, float? y = null);

        T Show<T>(bool exclude = false) where T : BaseUI;

        void Toggle<T>(bool exclude = false) where T : BaseUI;

        T GetOrCreate<T>() where T : BaseUI;

        BaseUI GetOrCreate(Type type);

        BaseUI GetOrCreate(string typeName);

        BaseUI Show(Type windowType, bool exclude = false);

        /// <summary>
        /// 显示UI, 并且在显示之前根据指定的参数初始化
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="A"></typeparam>
        /// <param name="a"></param>
        /// <param name="exclude"></param>
        /// <returns></returns>
        T Show<T, A>(A a, bool exclude = false) where T : BaseUI;

        T Show<T, A, B>(A a, B b, bool exclude = false) where T : BaseUI;

        T Show<T, A, B, C>(A a, B b, C c, bool exclude = false) where T : BaseUI;

        T Show<T, A, B, C, D>(A a, B b, C c, D d, bool exclude = false) where T : BaseUI;

        /// <summary>
        /// 关闭UI
        /// </summary>
        /// <typeparam name="T"></typeparam>
        void Close<T>() where T : BaseUI;

        void Close(BaseUI ui);

        void Close(Type type);

        void Close(string name);

        /// <summary>
        /// 除指定的UI之外，关闭所有其他UI
        /// </summary>
        /// <param name="exceptWindows"></param>
        void CloseExcept(params BaseUI[] exceptWindows);

        void Destroy<T>() where T : BaseUI;
    }
}
