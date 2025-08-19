using Origine.LiteDB;

using System;
using System.Collections.Generic;

namespace Origine
{
    public class ArchiveInfomation
    {
        [BsonId]
        public string Id { get; set; }
        public bool IsDefault { get; set; }
        public string Password { get; set; }
        public DateTime DateTime { get; set; }
        public int Index { get; set; }
    }

    /// <summary>
    /// 游戏存储管理器接口。
    /// </summary>
    public interface IStorageManager
    {
        /// <summary>
        /// 当前存档
        /// </summary>
        string CurrentArchive { get; }

        /// <summary>
        /// 初始化
        /// </summary>
        void Initialize();

        /// <summary>
        /// 创建一个存档
        /// </summary>
        /// <param name="databaseName"></param>
        void CreateArchive(string password = null);

        /// <summary>
        /// 根据ID创建一个存档
        /// </summary>
        /// <param name="id"></param>
        /// <param name="createTime"></param>
        /// <param name="password"></param>
        void CreateArchive(string id, string password = null);

        /// <summary>
        /// 设置默认存档
        /// </summary>
        /// <param name="archive"></param>
        void InitializeArchiveData();

        /// <summary>
        /// 更新指定存档
        /// </summary>
        /// <param name="archive"></param>
        /// <returns></returns>
        bool UpdateArchive(string archive, bool setDefault = true);

        /// <summary>
        /// 保存到已有存档
        /// </summary>
        /// <param name="archive"></param>
        /// <returns></returns>
        void SaveArchive(string archive);

        /// <summary>
        /// 覆盖存档
        /// </summary>
        /// <param name="archive"></param>
        void LoadArchive(string archive);

        /// <summary>
        /// 刷新存档
        /// </summary>
        /// <param name="archive"></param>
        void RefreshArchive(string archive);

        /// <summary>
        /// 删除存档
        /// </summary>
        /// <param name="archiveId"></param>
        /// <returns></returns>
        bool DeleteArchive(string archiveId = default);

        /// <summary>
        /// 重置存档
        /// </summary>
        /// <param name="archive"></param>
        void ResetArchive(string archive = default);

        /// <summary>
        /// 清空存档
        /// </summary>
        void ClearArchives();

        /// <summary>
        /// 获取所有存档
        /// </summary>
        /// <returns></returns>
        IReadOnlyList<ArchiveInfomation> GetArchives();

        /// <summary>
        /// 获取全局数据表, 不存储在存档中， 使用单独的数据库存储
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        IStorageSets<T> GetOrCreateGlobalSets<T>(string name = default) where T : new();

        /// <summary>
        /// 获取全局数据集, 不存储在存档中， 使用单独的数据库存储
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        IStorageItem<T> GetOrCreateGlobalItem<T>(string name = default) where T : new();

        /// <summary>
        /// 从指定存档中获取或者创建数据集
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        IStorageItem<T> GetOrCreateItemFromArchive<T>(string archive, string name = default) where T : new();

        /// <summary>
        /// 从指定存档中获取或者创建数据表
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        IStorageSets<T> GetOrCreateSetsFromArchive<T>(string archive, string name = default) where T : new();

        /// <summary>
        /// 从当前存档中获取或者创建数据集
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        IStorageItem<T> GetOrCreateItem<T>(string name = default) where T : new();

        /// <summary>
        /// 从当前存档中获取或者创建数据表
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        IStorageSets<T> GetOrCreateSets<T>(string name = default) where T : new();

        /// <summary>
        /// 释放数据库
        /// </summary>
        void OnDispose();
    }
}
