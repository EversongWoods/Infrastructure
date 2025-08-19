/*
<copyright file="BGMergePane.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMergePane : BGView
    {
        private readonly BGScrollView scrollView;
        private readonly BGMergeTable table;
        private string repoPath;
        private string repo2Path;
        private BGRepo repo;
        private BGRepo repo2;
        private bool useInMemoryAsRepo1 = true;
        private bool useFileAsRepo2 = true;

        public BGRepo Repo
        {
            get
            {
                if (repo != null) return repo;

                table.RequestUpdate();
                //========= Repo 1
                if (useInMemoryAsRepo1) repo = BGRepo.I;
                else if (!string.IsNullOrEmpty(repoPath) && File.Exists(repoPath))
                    try
                    {
                        repo = LoadFromFile(repoPath);
                    }
                    catch (Exception e)
                    {
                        repo = null;
                        Debug.LogException(e);
                    }

                return repo;
            }
        }

        public BGRepo Repo2
        {
            get
            {
                if (repo2 != null) return repo2;

                table.RequestUpdate();
                //========= Repo 2
                if (useFileAsRepo2)
                {
                    var path = BGRepoSaver.DatabaseAssetPath;
                    if (path != null && File.Exists(path))
                        try
                        {
                            if (!Path.IsPathRooted(path)) path = BGEditorUtility.GetAbsolutePath(path);
                            repo2 = LoadFromFile(path);
                        }
                        catch (Exception e)
                        {
                            repo2 = null;
                            Debug.LogException(e);
                        }
                }
                else if (!string.IsNullOrEmpty(repo2Path) && File.Exists(repo2Path))
                    try
                    {
                        repo2 = LoadFromFile(repo2Path);
                    }
                    catch (Exception e)
                    {
                        repo2 = null;
                        Debug.LogException(e);
                    }

                return repo2;
            }
        }

        public BGMergePane()
        {
            scrollView = new BGScrollView();
            table = new BGMergeTable(() => Repo, () => Repo2);
        }

        public override void Gui()
        {
            BGEditorUtility.UniformStyle(() =>
            {
                BGEditorUtility.Vertical(BGStyle.SplitterPaneRight, () =>
                {
                    scrollView.Gui(Show);
                });
            });
        }

        private void Show()
        {
//            BGEditorUtility.HelpBox("This is a feature under development, please, do not use it!", MessageType.Error);
            if (!BGRepo.Ok)
            {
                GUILayout.Label("Default database is not loaded!", BGStyle.Attention, GUILayout.Width(150));
                return;
            }

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Vertical(() =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Database #1", 80);
                        BGEditorUtility.Toggle("Use in-memory default database", useInMemoryAsRepo1, v =>
                        {
                            useInMemoryAsRepo1 = v;
                            Reset();
                        }, GUILayout.Width(220));
                        using (BGUsingEditor.DisableGUI(useInMemoryAsRepo1))
                        {
                            BGEditorUtility.Label("Custom path:", 80);
                            TextFileName(() => repoPath, s => repoPath = s);
                            if (BGEditorUtility.Button(new GUIContent("Save", "Save modified database to target path"), 100)) Save();
                            if (BGEditorUtility.Button(new GUIContent("Choose file", "Choose database file you want to merge"), 100)) Open(false);
                        }

                        if (BGEditorUtility.Button(new GUIContent("Copy", "Copy this database to a file"), 100)) Copy(false);
                    });
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Database #2", 80);
                        BGEditorUtility.Toggle("Use saved default database", useFileAsRepo2, v =>
                        {
                            useFileAsRepo2 = v;
                            Reset();
                        }, GUILayout.Width(220));
                        using (BGUsingEditor.DisableGUI(useFileAsRepo2))
                        {
                            BGEditorUtility.Label("Custom path:", 80);
                            TextFileName(() => repo2Path, s => repo2Path = s);
                            BGEditorUtility.Label("Readonly", 100);
                            if (BGEditorUtility.Button(new GUIContent("Choose file", "Choose database file you want to merge"), 100)) Open(true);
                        }

                        if (BGEditorUtility.Button(new GUIContent("Copy", "Copy this database to a file"), 100)) Copy(true);
                    });
                });

                GUILayout.Space(4);
                if (GUILayout.Button("Help", BGStyle.Button, GUILayout.Width(60), GUILayout.Height(37))) Application.OpenURL("www.Origine.com/BGDatabase/MergeTool");

                GUILayout.Space(8);
                if (GUILayout.Button("Refresh!", BGStyle.Button, GUILayout.Width(100), GUILayout.Height(37)))
                {
                    if (useInMemoryAsRepo1)
                    {
                        Reset();
                        GUIUtility.ExitGUI();
                    }
                    else
                        BGEditorUtility.Confirm("Refreshing will reload databases, so changes, you made to database #1 during merging, may be lost unless you saved it to a file. Continue?", Reset);
                }

                GUILayout.Space(4);
            });


            if (!table.Valid) BGEditorUtility.HelpBox("Please, choose both databases", MessageType.Error);
            else
            {
                table.Gui();
                if (table.Count == 0 && !table.Rebuilding)
                {
                    BGEditorUtility.HelpBox("No changes found", MessageType.Info);
                    GUILayout.FlexibleSpace();
                }
            }
        }

        private void TextFileName(Func<string> getter, Action<string> setter)
        {
            var oldValue = getter();
            var newRepoPath = GUILayout.TextField(oldValue, BGStyle.Editor_textField);
            if (string.Equals(newRepoPath, oldValue)) return;

            setter(newRepoPath);
            Reset();
        }

        private void Save()
        {
            BGEditorUtility.CatchException(() =>
            {
                BGEditorUtility.Throw(useInMemoryAsRepo1, "You can save the repo with custom path only");
                BGEditorUtility.Throw(string.IsNullOrEmpty(repoPath), "Please, choose file path first");
                BGEditorUtility.Throw(!File.Exists(repoPath), "File not found: $", repoPath);
                Save(repoPath, repo);
                BGEditorUtility.ExitOk("Saved successfully!");
            });
        }


        private void Copy(bool useSecond)
        {
            BGEditorUtility.ExitIf(!useSecond && repo == null, "Database #1 is not loaded");
            BGEditorUtility.ExitIf(useSecond && repo2 == null, "Database #2 is not loaded");

            BGEditorUtility.SaveFile("Copy database", BGEditorPrefs.SettingsMergeFolder ?? Application.dataPath, "BGDatabaseCopy", "bytes", path =>
            {
                BGEditorUtility.CatchException(() =>
                {
                    Save(path, useSecond ? repo2 : repo);
                    BGEditorUtility.ExitOk("Copied successfully!");
                });
            });
        }

        private void Save(string path, BGRepo repo)
        {
            File.WriteAllBytes(path, repo.Save());
            BGMerger.CustomMergers.ForEach(merger => merger.OnSave(path, repo));

            if (BGEditorUtility.PathUnderProject(path)) AssetDatabase.ImportAsset(BGEditorUtility.GetRelativePath(path));
        }


        private void Open(bool useSecond)
        {
            BGEditorUtility.OpenFile("Open database file", BGEditorPrefs.SettingsMergeFolder ?? Application.dataPath, "bytes", path =>
            {
                BGEditorUtility.ExitIf(!File.Exists(path), "Can not open file: file does not exist");
                var folder = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(folder)) BGEditorPrefs.SettingsMergeFolder = folder;

                if (useSecond) repo2Path = path;
                else repoPath = path;
                Reset();
            });
        }

        public override void Reset()
        {
            repo = null;
            repo2 = null;
            table.RequestUpdate();
        }

        private BGRepo LoadFromFile(string filePath)
        {
            var repoFromFile = new BGLoaderForRepoFile(filePath).Load();
            var partition = repoFromFile.Addons.Get<BGAddonPartition>();
            if (partition != null)
                try
                {
                    partition.LoadAll();
                }
                catch
                {
                    //ignore
                }

            foreach (var processor in BGMerger.CustomMergers) processor.OnLoad(repoFromFile);
            return repoFromFile;
        }
    }
}