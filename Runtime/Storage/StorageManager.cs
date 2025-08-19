using Newtonsoft.Json;

using Origine.LiteDB;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using R3;

#if UNITY_EDITOR
using UnityEditor;
#endif

using UnityEngine;

namespace Origine
{
    [Serializable]
    public class DataVersion
    {
        public int Number { get; set; }
        public string Hash { get; set; }
    }

    /// <summary>
    /// 数据存储管理器。
    /// </summary>
    public sealed class StorageManager : GameModule, IStorageManager
    {
        public const string DatabaseName = "GameData";
        public const string ArchivesDir = "Archives";
        public const string DataVersionFile = "DataVersion";
        private const string Password = "efcf8794-8c30-4d1b-940a-df1475c7b26d";

        public static DataVersion Version { get; private set; } = new DataVersion { Number = 1 };
        public static string StoragePath => Path.Combine(dataPath, ArchivesDir, $"{Version.Number}");
        private static readonly string dataPath = Application.isEditor
             ? Directory.GetParent(Application.dataPath).FullName
             : Application.persistentDataPath;

        public UltraLiteDatabase GlobalDatabase { get; private set; }
        public string CurrentArchive { get; private set; }
        public override int Priority => 90;

        private readonly Dictionary<string, object> globalDataTables = new();
        private readonly Dictionary<string, object> globalDateItems = new();

        private readonly Dictionary<string, UltraLiteDatabase> archiveDatabases = new();
        private readonly Dictionary<string, Dictionary<string, object>> archiveDataTables = new();
        private readonly Dictionary<string, Dictionary<string, object>> archiveDataItems = new();

        [Inject] private IPresenterManager presenterManager;

        public StorageManager()
        {
            var versionText = Resources.Load<TextAsset>(nameof(DataVersion));
            if (versionText != null)
                Version = JsonConvert.DeserializeObject<DataVersion>(versionText.text);
            else
                Version = new DataVersion { Number = 1 };

            if (!Directory.Exists(StoragePath))
                Directory.CreateDirectory(StoragePath);

            Initialize();
        }

        public void Initialize()
        {
            GlobalDatabase = GetOrCreateDb(StoragePath, DatabaseName, Password);
            var docs = GlobalDatabase.GetCollection<ArchiveInfomation>("dbs");
            var dbs = new LiteDBStorageTable<ArchiveInfomation>(docs);
            if (dbs.IsEmpty)
            {
                var id = Guid.NewGuid().ToString();
                dbs.AddOrUpdate(new ArchiveInfomation
                {
                    Id = id,
                    Password = Guid.NewGuid().ToString(),
                    IsDefault = true,
                    Index = 0,
                    DateTime = DateTime.Now,
                });
            }

            var sorted = dbs.FindAll()
                .OrderByDescending(x => x.DateTime)
                .ToList();

            foreach (var info in sorted)
            {
                var db = GetOrCreateDb(StoragePath, info.Id, info.Password);
                archiveDatabases[info.Id] = db;
            }

            CurrentArchive = sorted.Find(x => x.IsDefault)?.Id ?? sorted.FirstOrDefault().Id;
        }

        private UltraLiteDatabase GetOrCreateDb(string path,
            string name,
            string password)
        {
            var conn = new ConnectionString($"Filename={path}/{name}.db;Password={password};Journal=false");
            var logger = new LiteDB.Logger(LiteDB.Logger.ERROR);
            var database = new UltraLiteDatabase(conn, log: logger);
            logger.Logging += OnDBLogging;
            return database;
        }

        /// <summary>
        /// 创建新的存档
        /// </summary>
        /// <param name="password"></param>
        public void CreateArchive(string password = null)
        {
            var id = Guid.NewGuid().ToString();
            CreateArchive(id, password);
            RefreshArchive(id);
            SaveArchive(id);
            ResetArchive(CurrentArchive);
        }

        /// <summary>
        /// 按照指定ID创建新的存档
        /// </summary>
        /// <param name="id"></param>
        /// <param name="password"></param>
        public void CreateArchive(string id, string password = null)
        {
            var dbs = GetOrCreateGlobalSets<ArchiveInfomation>("dbs");
            var info = new ArchiveInfomation
            {
                Id = id,
                Password = password ?? Guid.NewGuid().ToString(),
                DateTime = DateTime.Now,
                Index = dbs.Count(),
            };

            dbs.AddOrUpdate(info);
            archiveDatabases[id] = GetOrCreateDb(StoragePath, id, info.Password);
        }

        public void InitializeArchiveData()
        {
            presenterManager.ForEach<IStorageDataInitializer>(x => x.InitializeStorageData());
        }

        public bool DeleteArchive(string archiveId)
        {
            archiveId ??= CurrentArchive;
            var collection = GlobalDatabase.GetCollection<ArchiveInfomation>("dbs");
            var dbPath = Path.Combine(StoragePath, $"{archiveId}.db");
            try
            {
                if (archiveDatabases.ContainsKey(archiveId))
                    archiveDatabases[archiveId].Dispose();
                File.Delete(dbPath);
                collection.Delete(BsonValue.FromObject(archiveId));
                return true;
            }
            catch (Exception exc)
            {
                Debug.LogError(exc);
                return false;
            }
        }

        public bool UpdateArchive(string archive, bool setDefault = true)
        {
            if (CurrentArchive == archive)
                return false;

            var sets = GetOrCreateGlobalSets<ArchiveInfomation>("dbs");
            if (!sets.TryFind(archive, out var info))
                return false;

            RefreshArchive(archive);

            info.IsDefault = setDefault;
            info.DateTime = DateTime.Now;
            sets.AddOrUpdate(info);

            return true;
        }

        public void SaveArchive(string archive)
        {
            if (CurrentArchive == archive)
                return;

            var sets = GetOrCreateGlobalSets<ArchiveInfomation>("dbs");
            if (!sets.TryFind(archive, out var info)
                || !archiveDatabases.ContainsKey(archive))
                return;

            CopyDb(CurrentArchive, archive);
            RefreshArchive(archive);
            info.DateTime = DateTime.Now;
            sets.AddOrUpdate(info);
        }

        public void LoadArchive(string archive)
        {
            if (CurrentArchive == archive)
                return;

            var sets = GetOrCreateGlobalSets<ArchiveInfomation>("dbs");
            if (!sets.TryFind(archive, out var info)
                || !archiveDatabases.ContainsKey(archive))
                return;

            CopyDb(archive, CurrentArchive);
            RefreshArchive(CurrentArchive);
        }

        public void RefreshArchive(string archive)
        {
            var storages = new List<ILiteDbStorage>();
            if (archiveDataTables.ContainsKey(archive))
            {
                var tables = archiveDataTables[archive].Values.OfType<ILiteDbStorage>();
                storages.AddRange(tables);
            }
            if (archiveDataItems.ContainsKey(archive))
            {
                var items = archiveDataItems[archive].Values.OfType<ILiteDbStorage>();
                storages.AddRange(items);
            }

            var db = archiveDatabases[archive];
            foreach (var table in storages)
                table.UpdateDatabase(db);

            InitializeArchiveData();
        }

        private void CopyDb(string src, string dest)
        {
            var srcDb = archiveDatabases[src];
            var destDb = archiveDatabases[dest];
            var destNames = destDb.Engine.GetCollectionNames().ToList();
            foreach (var name in destNames)
                destDb.DropCollection(name);

            var srcNames = srcDb.GetCollectionNames().ToList();
            foreach (var name in srcNames)
            {
                var collection = srcDb.GetCollection(name).FindAll();
                destDb.GetCollection(name).UpsertBulk(collection);
            }
        }

        public IReadOnlyList<ArchiveInfomation> GetArchives()
        {
            var dbsSets = GetOrCreateGlobalSets<ArchiveInfomation>("dbs");

            var dbs = dbsSets.FindAll()
                .OrderByDescending(d => d.DateTime)
                .ToList();

            return dbs;
        }

        public void ResetArchive(string archive = default)
        {
            archive ??= CurrentArchive;
            if (!archiveDatabases.ContainsKey(archive))
                return;

            var db = archiveDatabases[archive];
            foreach (var name in db.GetCollectionNames().ToList())
                db.DropCollection(name);

            RefreshArchive(archive);
        }

        public void ClearArchives()
        {
            foreach (var archive in GetArchives())
                DeleteArchive(archive.Id);

            GlobalDatabase.Dispose();
            Initialize();
            InitializeArchiveData();
        }

        private void OnDBLogging(string message) => Debug.LogError(message);

        public IStorageSets<T> GetOrCreateGlobalSets<T>(string name = default) where T : new()
        {
            var tableName = name ?? typeof(T).Name;
            if (!globalDataTables.ContainsKey(tableName))
            {
                var collection = GlobalDatabase.GetCollection<T>(tableName);
                globalDataTables[tableName] = new LiteDBStorageTable<T>(collection);
            }
            return (IStorageSets<T>)globalDataTables[tableName];
        }

        public IStorageItem<T> GetOrCreateGlobalItem<T>(string name = default) where T : new()
        {
            if (string.IsNullOrWhiteSpace(name))
                name = typeof(T).Name;
            if (!globalDateItems.ContainsKey(name))
            {
                var item = new LiteDBStorageItem<T>(GlobalDatabase, name);
                globalDateItems[name] = item;
            }
            return (IStorageItem<T>)globalDateItems[name];
        }

        public IStorageSets<T> GetOrCreateSetsFromArchive<T>(string archive, string name = default) where T : new()
        {
            if (!archiveDatabases.ContainsKey(archive))
                throw new Exception($"找不到存档 {archive}");

            if (string.IsNullOrWhiteSpace(name))
                name = typeof(T).Name;

            var db = archiveDatabases[archive];

            if (!archiveDataTables.ContainsKey(archive))
                archiveDataTables[archive] = new Dictionary<string, object>();
            if (!archiveDataTables[archive].ContainsKey(name))
            {
                var collection = db.GetCollection<T>(name);
                archiveDataTables[archive][name] = new LiteDBStorageTable<T>(collection);
            }
            return (IStorageSets<T>)archiveDataTables[archive][name];
        }

        public IStorageItem<T> GetOrCreateItemFromArchive<T>(string archive, string name = default) where T : new()
        {
            if (!archiveDatabases.ContainsKey(archive))
                throw new Exception($"找不到存档 {archive}");

            if (string.IsNullOrWhiteSpace(name))
                name = typeof(T).Name;

            if (!archiveDataItems.ContainsKey(archive))
                archiveDataItems[archive] = new Dictionary<string, object>();
            if (!archiveDataItems[archive].ContainsKey(name))
            {
                var db = archiveDatabases[archive];
                archiveDataItems[archive][name] = new LiteDBStorageItem<T>(db, name);
            }
            return (IStorageItem<T>)archiveDataItems[archive][name];
        }

        public IStorageSets<T> GetOrCreateSets<T>(string name = default) where T : new()
            => GetOrCreateSetsFromArchive<T>(CurrentArchive, name);

        public IStorageItem<T> GetOrCreateItem<T>(string name = default) where T : new()
            => GetOrCreateItemFromArchive<T>(CurrentArchive, name);

        public override void OnDispose()
        {
            base.OnDispose();

            foreach (var db in archiveDatabases.Values.Append(GlobalDatabase))
            {
                db.Log.Logging -= OnDBLogging;
                db.Dispose();
            }
        }

#if UNITY_EDITOR
        public static string VersionPath => Path.Combine(Application.dataPath, "Resources", $"{DataVersionFile}.json");

        public static DataVersion ReadVersion()
        {
            var json = File.ReadAllText(VersionPath);
            return JsonConvert.DeserializeObject<DataVersion>(json);
        }

        public static void WriteVersion(DataVersion version = null)
        {
            version ??= new DataVersion { Number = 1 };
            File.WriteAllText(VersionPath, JsonConvert.SerializeObject(version));
        }

        [InitializeOnLoadMethod]
        public static void InitializeWriteVersion()
        {
            if (File.Exists(VersionPath))
                return;
            WriteVersion();
        }

        [MenuItem("Tools/Storage/NewVersion", priority = 200)]
        public static void NewVersion()
        {
            if (!EditorUtility.DisplayDialog("警告", "这是一个危险操作, 升级数据版本将会导致用户存档数据失效，确定执行吗?", "√", "×"))
                return;

            var version = ReadVersion();
            var prev = version.Number;
            version.Number++;
            WriteVersion(version);

            AssetDatabase.Refresh();
            Debug.Log($"数据版本号从:{prev} 升级到 {version.Number}");
        }

        [MenuItem("Tools/Storage/Print", priority = 10)]
        public static void Print() => Debug.Log(GetDbString());

        [MenuItem("Tools/Storage/Dump", priority = 11)]
        public static void Dump()
        {
            var parent = new DirectoryInfo(Application.dataPath).Parent;
            var file = EditorUtility.SaveFilePanel($"保存数据",
                Path.Combine(parent.FullName, "Logs"),
                $"Db-{DateTime.Now.ToString("yyyyMMdd-hhmmss")}", "json");
            File.WriteAllText(file, GetDbString());
        }

        private static string GetDbString()
        {
            var mgr = new StorageManager();
            var db = mgr.archiveDatabases[mgr.CurrentArchive];

            var sb = new StringBuilder();
            foreach (var t in db.GetCollectionNames())
            {
                var doc = db.GetCollection(t);
                sb.AppendLine($"/*-----{t}:{doc.Count()}------*/");
                foreach (var col in doc.FindAll())
                    sb.AppendLine(col.ToString());
                sb.AppendLine();
            }
            return sb.ToString();
        }

        [MenuItem("Tools/Storage/Clear", priority = 9)]
        public static void ClearGameData()
        {
            var root = Directory.GetParent(Application.dataPath).FullName;
            var dbPath = Path.Combine(root, $"{DatabaseName}.db");
            Debug.Log($"Clear DB file: {dbPath}");
            try
            {
                File.Delete(dbPath);
            }
            catch (IOException exc)
            {
                Debug.Log($"数据库文件正在被进程占用,无法删除, Detail={exc}");
                return;
            }
            var archivePath = Path.Combine(root, ArchivesDir);
            Directory.Delete(archivePath, true);
            Debug.Log($"Clear archives: {archivePath}");
        }
#endif
    }
}
