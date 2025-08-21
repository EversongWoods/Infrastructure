/*
<copyright file="BGBackups.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGBackups
    {
        private enum BackupsFilterEnum
        {
            All,
            DailyOnly,
            InstantOnly
        }

        public const int MinInstantBackups = 0;
        public const int MaxInstantBackups = 10;
        public const int DefaultInstantBackups = 3;

        public const int MinDailyBackups = 0;
        public const int MaxDailyBackups = 180;
        public const int DefaultDailyBackups = 60;

        private const string InstantFolder = "Instant";

        public static string BackUpFolder
        {
            get
            {
                var customFolder = BGEditorPrefs.CustomBackupFolder;
                if (!string.IsNullOrEmpty(customFolder)) return customFolder;  
                var myDocuments = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                var backUpFolder = Path.Combine(myDocuments, "BGDatabaseAutoBackups");
                return backUpFolder;
            }
        }

        public static string BackUpFolderForProject
        {
            get
            {
                var result = Path.Combine(BackUpFolder, DataPathFolder + '_' + Hash);
                return result;
            }
        }

        public static List<BackUpModel> Backups => GetBackUpModels(BackupsFilterEnum.All);

        private static List<BackUpModel> GetBackUpModels(BackupsFilterEnum filter)
        {
            var result = new List<BackUpModel>();
            var backUpFolder = BackUpFolderForProject;
            if (!Directory.Exists(backUpFolder)) return result;

            var directory = new DirectoryInfo(backUpFolder);
            var directories = directory.GetDirectories();


            foreach (var folder in directories)
            {
                var folderName = folder.Name;

                var instantFolderIndex = -1;
                var date = DateTime.Now;
                if (folderName.StartsWith(InstantFolder, StringComparison.Ordinal))
                {
                    if (filter == BackupsFilterEnum.DailyOnly) continue;
                    var instantFolderLength = InstantFolder.Length;
                    if (folderName.Length <= instantFolderLength) continue;
                    if (!int.TryParse(folderName.Substring(instantFolderLength), out instantFolderIndex)) continue;
                    if (instantFolderIndex < 0) continue;
                }
                else
                {
                    if (filter == BackupsFilterEnum.InstantOnly) continue;

                    var tokens = folderName.Split('_');
                    if (tokens.Length != 3) continue;

                    if (!int.TryParse(tokens[0], out var year)) continue;

                    if (!int.TryParse(tokens[1], out var month)) continue;

                    if (!int.TryParse(tokens[2], out var day)) continue;

                    if (month < 1 || month > 12) continue;
                    if (year <= 0) continue;
                    if (day < 1 || day > 31) continue;


                    try
                    {
                        date = new DateTime(year, month, day);
                    }
                    catch
                    {
                        continue;
                    }
                }


                var databaseFiles = GetDatabaseFiles(folder, "");
                if (databaseFiles.Length == 0) continue;

                var mainFile = FindMain(databaseFiles);
                if (instantFolderIndex >= 0) date = mainFile.CreationTime;
                result.Add(new BackUpModel(date.Date, instantFolderIndex, databaseFiles.Length, mainFile.CreationTime, mainFile.Length, mainFile.FullName));
            }

            if (result.Count > 0)
                result.Sort((m1, m2) =>
                {
                    if (m1.Id == m2.Id) return 0;
                    return m2.MainFileCreated.CompareTo(m1.MainFileCreated);
                });

            return result;
        }

        private static FileInfo FindMain(FileInfo[] databaseFiles)
        {
            if (databaseFiles.Length == 1) return databaseFiles[0];
            var min = databaseFiles[0];
            for (var i = 1; i < databaseFiles.Length; i++)
            {
                var file = databaseFiles[i];
                if (file.Name.Length < min.Name.Length) min = file;
            }
            return min;
        }

        /*
        private static bool IsMain(string databaseFileName)
        {
            return databaseFileName.IndexOf("_") == -1;
            var filePathNoExt = Path.ChangeExtension(databaseFileName, null);
            var names = BGLoaderForRepoResources.Pathes;
            for (var i = 0; i < names.Length; i++)
            {
                var name = names[i];
                if (string.Equals(name, filePathNoExt)) return true;
            }
            
            return false;
        }
        */

        private static uint Hash
        {
            get
            {
                var bytes = Encoding.UTF8.GetBytes(Application.dataPath);
                return Murmur3.MurmurHash3_x86_32(bytes, (uint)bytes.Length, 0);
            }
        }

        private static string DataPathFolder
        {
            get
            {
                var folder = new DirectoryInfo(Application.dataPath);
                var parent = folder.Parent;
                return parent != null ? parent.Name : "Root";
            }
        }

        public static string BackUpFolderForToday => Path.Combine(BackUpFolderForProject, DateTimeToFolder(DateTime.Now.Date));

        public static void BackUpIfNeeded(string databaseAssetPath)
        {
            if (!File.Exists(databaseAssetPath)) return;
            try
            {
                var instantCount = DefaultInstantBackups;
                var dailyCount = DefaultDailyBackups;
                if (BGSettingsEditor.Ok)
                {
                    instantCount = Mathf.Clamp(BGSettingsEditor.Model.BackUpInstant, MinInstantBackups, MaxInstantBackups);
                    dailyCount = Mathf.Clamp(BGSettingsEditor.Model.BackUpDaily, MinDailyBackups, MaxDailyBackups);
                }

                if (instantCount == 0 && dailyCount == 0) return;

                //Instant
                if (instantCount > 0) BackUpInstant(databaseAssetPath, instantCount);

                //By days
                if (dailyCount > 0) BackUpByDays(databaseAssetPath, dailyCount);
            }
            catch (Exception e)
            {
                Debug.LogError("Local database backup failed! See an error below!");
                Debug.LogException(e);
            }
        }

        private static void BackUpInstant(string databaseAssetPath, int instantCount)
        {
            var projectFolder = EnsureProjectFolder();

            var folders = new string[instantCount];
            for (var i = 0; i < instantCount; i++) folders[i] = Path.Combine(projectFolder, InstantFolder + i);

            //rotate
            var lastFolder = folders[instantCount - 1];
            if (Directory.Exists(lastFolder)) Directory.Delete(lastFolder, true);
            for (var i = folders.Length - 2; i >= 0; i--)
            {
                var folder = folders[i];
                if (Directory.Exists(folder)) Directory.Move(folder, folders[i + 1]);
            }

            var firstFolder = folders[0];
            if (!Directory.Exists(firstFolder)) Directory.CreateDirectory(firstFolder);

            Copy(databaseAssetPath, firstFolder);

            //delete unused
            var instantBackups = GetBackUpModels(BackupsFilterEnum.InstantOnly);
            for (var i = 0; i < instantBackups.Count; i++)
            {
                var instantBackup = instantBackups[i];
                if (instantBackup.InstantIndex >= instantCount) Directory.Delete(instantBackup.Folder, true);
            }
        }

        private static void BackUpByDays(string databaseAssetPath, int dailyCount)
        {
            var backUpFolderForToday = BackUpFolderForToday;
            //already created
            if (Directory.Exists(backUpFolderForToday)) return;

            EnsureProjectFolder();

            //create daily folder
            Directory.CreateDirectory(backUpFolderForToday);

            Copy(databaseAssetPath, backUpFolderForToday);

            //rotate
            var dailyBackups = GetBackUpModels(BackupsFilterEnum.DailyOnly);
            if (dailyBackups.Count > dailyCount)
                for (var i = dailyBackups.Count - 1; i >= dailyCount; i--)
                {
                    var dailyBackup = dailyBackups[i];
                    Directory.Delete(dailyBackup.Folder, true);
                }
        }

        private static void Copy(string databaseAssetPath, string targetFolder)
        {
            //database
            var folder = new FileInfo(databaseAssetPath).Directory;
            var databaseFiles = GetDatabaseFiles(folder, Path.ChangeExtension(Path.GetFileName(databaseAssetPath), null));
            if (databaseFiles.Length != 0)
            {
                foreach (var databaseFile in databaseFiles) databaseFile.CopyTo(Path.Combine(targetFolder, databaseFile.Name), true);
            }
            //settings
            if (BGSettingsEditor.Ok && !BGSettingsEditor.Model.DoNotIncludeSettings && !string.IsNullOrEmpty(BGSettingsEditor.Path) && File.Exists(BGSettingsEditor.Path))
            {
                try
                {
                    var fileInfo = new FileInfo(BGSettingsEditor.Path);
                    fileInfo.CopyTo(Path.Combine(targetFolder, fileInfo.Name), true);
                }
                catch (Exception e)
                {
                    //not critical
                    Debug.LogException(e);
                }
            }
        }

        private static string EnsureProjectFolder()
        {
            var projectFolder = BackUpFolderForProject;
            if (Directory.Exists(projectFolder)) return projectFolder;

            var directory = Directory.CreateDirectory(projectFolder);
            File.WriteAllText(Path.Combine(projectFolder, "readme.txt"), Application.dataPath);
            return projectFolder;
        }

        // private static FileInfo[] GetDatabaseFiles(DirectoryInfo folder) => folder.GetFiles("Origine_database*.bytes");
        private static FileInfo[] GetDatabaseFiles(DirectoryInfo folder, string basePath) => folder.GetFiles(basePath + "*.bytes");

        private static string DateTimeToFolder(DateTime date) => "" + date.Year + '_' + date.Month + '_' + date.Day;

        public class BackUpModel : BGObjectI
        {
            private readonly DateTime date;
            private readonly long mainFileSize;
            private readonly DateTime mainFileCreated;
            private readonly int filesCount;
            private readonly string mainFilePath;
            private readonly int instantIndex;

            public DateTime Date => date;

            public long MainFileSize => mainFileSize;

            public int FilesCount => filesCount;

            public DateTime MainFileCreated => mainFileCreated;

            public string MainFilePath => mainFilePath;

            public int InstantIndex => instantIndex;

            public BGId Id { get; private set; }

            public string Folder => Path.Combine(BackUpFolderForProject, instantIndex < 0 ? DateTimeToFolder(date) : InstantFolder + instantIndex);

            public BackUpModel(DateTime date, int instantIndex, int filesCount, DateTime mainFileCreated, long mainFileSize, string mainFilePath)
            {
                this.date = date;
                this.instantIndex = instantIndex;
                this.mainFileSize = mainFileSize;
                this.filesCount = filesCount;
                this.mainFileCreated = mainFileCreated;
                this.mainFilePath = mainFilePath;
                Id = BGId.NewId;
            }
        }

        //original from https://github.com/sebas77/Murmur3.net/blob/master/Murmur3hash.cs (MIT license)
        private class Murmur3
        {
            public static uint MurmurHash3_x86_32(byte[] data, uint length, uint seed)
            {
                var nblocks = length >> 2;

                var h1 = seed;

                const uint c1 = 0xcc9e2d51;
                const uint c2 = 0x1b873593;

                //----------
                // body

                var i = 0;

                for (var j = nblocks; j > 0; --j)
                {
                    var k1l = BitConverter.ToUInt32(data, i);

                    k1l *= c1;
                    k1l = rotl32(k1l, 15);
                    k1l *= c2;

                    h1 ^= k1l;
                    h1 = rotl32(h1, 13);
                    h1 = h1 * 5 + 0xe6546b64;

                    i += 4;
                }

                //----------
                // tail

                nblocks <<= 2;

                uint k1 = 0;

                var tailLength = length & 3;

                if (tailLength == 3) k1 ^= (uint)data[2 + nblocks] << 16;
                if (tailLength >= 2) k1 ^= (uint)data[1 + nblocks] << 8;
                if (tailLength >= 1)
                {
                    k1 ^= data[nblocks];
                    k1 *= c1;
                    k1 = rotl32(k1, 15);
                    k1 *= c2;
                    h1 ^= k1;
                }

                //----------
                // finalization

                h1 ^= length;

                h1 = fmix32(h1);

                return h1;
            }

            private static uint fmix32(uint h)
            {
                h ^= h >> 16;
                h *= 0x85ebca6b;
                h ^= h >> 13;
                h *= 0xc2b2ae35;
                h ^= h >> 16;

                return h;
            }

            private static uint rotl32(uint x, byte r)
            {
                return (x << r) | (x >> (32 - r));
            }

/*            static public bool VerificationTest()
            {
                byte[] key = new byte[256];
                byte[] hashes = new byte[1024];

                for (uint i = 0; i < 256; i++)
                {
                    key[i] = (byte) i;

                    uint result = MurmurHash3_x86_32(key, i, 256 - i);

                    Buffer.BlockCopy(BitConverter.GetBytes(result), 0, hashes, (int) i * 4, 4);
                }

                // Then hash the result array

                uint finalr = MurmurHash3_x86_32(hashes, 1024, 0);

                uint verification = 0xB0F57EE3;

                //----------

                if (verification != finalr)
                {
                    return false;
                }
                else
                {
                    System.Console.WriteLine("works");

                    return true;
                }
            }*/
        }
    }
}