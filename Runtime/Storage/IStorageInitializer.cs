using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using Origine.LiteDB;

namespace Origine
{
    /// <summary>
    /// 存储数据初始化器, 用于游戏存档数据初始化
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IStorageDataInitializer
    {
        void InitializeStorageData();
    }
}
