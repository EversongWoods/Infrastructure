using System;
using System.Collections;
using System.Collections.Generic;

using Cysharp.Threading.Tasks;

namespace Origine
{
    /// <summary>
    /// 配置管理器
    /// </summary>
    public interface IConfigManager
    {
        UniTask InitializeAsync(string path);

        IReadOnlyList<Type> ConfigTypes { get; }

        TData GetData<TData>(string id);

        bool TryGetData<TData>(string id, out TData data);

        TData GetData<TData>(int id);

        bool TryGetData<TData>(int id, out TData data);

        TConfig Get<TConfig>() where TConfig : class;

        object Get(Type configType);
    }
}