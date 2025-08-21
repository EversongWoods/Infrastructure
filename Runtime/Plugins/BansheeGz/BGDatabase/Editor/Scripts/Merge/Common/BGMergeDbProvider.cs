/*
<copyright file="BGMergeDbProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeDbProvider
    {
        public enum RoleEnum
        {
            Default,
            Merge2Db2,
            Merge3Db2,
            Merge3Db0,
        }

        private readonly string dbName;
        private readonly RoleEnum role;
        private bool useSettings;
        private string repoPath;
        private BGRepo repo;

        public string DBName => dbName;

        public BGRepo Repo
        {
            get
            {
                if (repo != null) return repo;
                LoadRepo();
                return repo;
            }
        }

        public bool UseSettings
        {
            get => useSettings;
            set => useSettings = value;
        }

        private bool LoadRepo()
        {
            var partitionError = false;
            if (role == RoleEnum.Default) repo = BGRepo.I;
            else if (!string.IsNullOrEmpty(repoPath) && File.Exists(repoPath))
                try
                {
                    repo = new BGLoaderForRepoFile(repoPath).Load();
                    var partition = repo.Addons.Get<BGAddonPartition>();
                    if (partition != null)
                        try
                        {
                            partition.LoadAll();
                        }
                        catch
                        {
                            //ignore
                            partitionError = true;
                        }

                    foreach (var processor in BGMerger.CustomMergers) processor.OnLoad(repo);
                }
                catch (Exception e)
                {
                    repo = null;
                    Debug.LogException(e);
                }

            return partitionError;
        }

        public BGMergeDbProvider(string dbName, RoleEnum role, bool useSettings)
        {
            this.dbName = dbName;
            this.role = role;
            this.useSettings = useSettings;

            if (useSettings)
            {
                switch (role)
                {
                    case RoleEnum.Merge2Db2:
                        repoPath = BGSettingsEditor.Model.Merge2Db2;
                        break;
                    case RoleEnum.Merge3Db2:
                        repoPath = BGSettingsEditor.Model.Merge3Db2;
                        break;
                    case RoleEnum.Merge3Db0:
                        repoPath = BGSettingsEditor.Model.Merge3Db0;
                        break;
                }
            }
        }

        public void Gui()
        {
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Database " + dbName, 84);
                switch (role)
                {
                    case RoleEnum.Default:
                    {
                        using (BGUsingEditor.DisableGUI(role == RoleEnum.Default))
                        {
                            BGEditorUtility.Toggle("Use default in-memory database", true, v =>
                            {
                            }, GUILayout.Width(220));
                        }

                        GUILayout.FlexibleSpace();
                        if (BGEditorUtility.Button(new GUIContent("Copy", $"Copy database ({dbName}) to a file"), 120)) Copy();
                        break;
                    }
                    default:
                    {
                        BGEditorUtility.Label("Database path:", 100);
                        TextFileName(() => repoPath, SetRepoPath);
                        if (BGEditorUtility.Button(new GUIContent("Select file", "Select database file you want to merge"), 120)) Open();
                        break;
                    }
                }
            });
        }

        private void TextFileName(Func<string> getter, Action<string> setter)
        {
            var oldValue = getter();
            var newRepoPath = GUILayout.TextField(oldValue ?? "", BGStyle.Editor_textField);
            if (string.Equals(newRepoPath, oldValue)) return;

            setter(newRepoPath);
        }

        private void Copy()
        {
            BGEditorUtility.ExitIf(Repo == null, $"Database {dbName} is not loaded");

            BGEditorUtility.SaveFile("Copy database", BGEditorPrefs.SettingsMergeFolder ?? Application.dataPath, "BGDatabaseCopy", "bytes", path =>
            {
                BGEditorUtility.CatchException(() =>
                {
                    ResetRepo();
                    BGEditorUtility.Throw(Repo == null, $"Repo {dbName} is not loaded");
                    File.WriteAllBytes(path, Repo.Save());
                    BGMerger.CustomMergers.ForEach(merger => merger.OnSave(path, Repo));

                    if (BGEditorUtility.PathUnderProject(path)) AssetDatabase.ImportAsset(BGEditorUtility.GetRelativePath(path));
                    BGEditorUtility.ExitOk("Copied successfully!");
                });
            });
        }

        private void ResetRepo() => repo = null;


        private void Open()
        {
            BGEditorUtility.OpenFile("Open database file", BGEditorPrefs.SettingsMergeFolder ?? Application.dataPath, "bytes", path =>
            {
                BGEditorUtility.ExitIf(!File.Exists(path), "Can not open file: file does not exist");
                var folder = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(folder)) BGEditorPrefs.SettingsMergeFolder = folder;
                SetRepoPath(path);
            });
        }

        public void SetRepoPath(string path)
        {
            repoPath = path;
            if (useSettings)
            {
                switch (role)
                {
                    case RoleEnum.Merge2Db2:
                        BGSettingsEditor.Model.Merge2Db2 = path;
                        BGSettingsEditor.FireChange();
                        break;
                    case RoleEnum.Merge3Db2:
                        BGSettingsEditor.Model.Merge3Db2 = path;
                        BGSettingsEditor.FireChange();
                        break;
                    case RoleEnum.Merge3Db0:
                        BGSettingsEditor.Model.Merge3Db0 = path;
                        BGSettingsEditor.FireChange();
                        break;
                }
            }
        }

        public bool ArePathsEqual(BGMergeDbProvider provider)
        {
            if (role == RoleEnum.Default || provider.role == RoleEnum.Default) return role == provider.role;
            var path1 = Path.GetFullPath(repoPath);
            var path2 = Path.GetFullPath(provider.repoPath);
            return string.Equals(path1, path2, StringComparison.OrdinalIgnoreCase);
        }

        public BGRepo EnsureRepo()
        {
            ResetRepo();
            var partitionError = LoadRepo();
            BGEditorUtility.Throw(repo == null, $"Database {dbName} can not be loaded.");
            if (partitionError && !ConfirmPartitionsOk) throw new Exception("Repo " + dbName + " loading is aborted");
            return repo;
        }

        public bool ConfirmPartitionsOk
        {
            get
            {
                var addon = repo.Addons.Get<BGAddonPartition>();
                if (addon == null) return true;
                var partitionMeta = addon.PartitionMeta;
                if (partitionMeta == null || partitionMeta.CountEntities == 0) return true;
                var count = partitionMeta.CountEntities;
                var partitionedCount = new int[count];
                repo.ForEachMeta(meta =>
                {
                    if (meta is BGMetaNestedContract _) return;
                    var model = BGMetaPartitionModelProvider.GetDefault(meta);
                    if (model == null) return;
                    for (var i = 0; i < meta.CountEntities; i++)
                    {
                        var partition = model.GetPartitionIndex(meta.GetEntity(i));
                        if (partition == null) continue;
                        var partitionIndex = partition.Value;
                        if (partitionIndex < 0 || partitionIndex >= partitionedCount.Length) continue;
                        partitionedCount[partitionIndex]++;
                    }
                });
                var builder = new StringBuilder("");
                var noRowsPartitions = 0;
                for (var i = 0; i < partitionedCount.Length; i++)
                {
                    if(partitionedCount[i] > 0) continue;
                    noRowsPartitions++;
                    if (noRowsPartitions == 5)
                    {
                        builder.Append($" and {partitionedCount.Length} more");
                        break;
                    }
                    if (noRowsPartitions != 1) builder.Append(", ");
                    builder.Append('[').Append(partitionMeta[i].Name).Append(']');
                }

                if (noRowsPartitions > 0) return BGEditorUtility.Confirm($"DB {dbName} warning! Partition addon is enabled and the following partitions {builder} do not have any data in the database. Are you sure you want to continue?");
                return true;
            }
        }
    }
}