/*
<copyright file="BGMerge3PageStart.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMerge3PageStart : BGMerge3PageA
    {
        protected readonly BGMergeDbProvider repoProvider1;
        protected readonly BGMergeDbProvider repoProvider2;
        protected readonly BGMergeDbProvider repoProvider0;

        public override StateEnum Page => StateEnum.StartPage;

        public BGRepo Repo0 => repoProvider0.Repo;
        public BGRepo Repo1 => repoProvider1.Repo;
        public BGRepo Repo2 => repoProvider2.Repo;

        public BGMerge3PageStart(BGMerge3Wizard wizard) : base(wizard)
        {
            repoProvider1 = new BGMergeDbProvider("#1", BGMergeDbProvider.RoleEnum.Default, true);
            repoProvider2 = new BGMergeDbProvider("#2", BGMergeDbProvider.RoleEnum.Merge3Db2, true);
            repoProvider0 = new BGMergeDbProvider("#0", BGMergeDbProvider.RoleEnum.Merge3Db0, true);
        }

        protected override WizardButton[] MyButtons() => new[] { new WizardButton("START MERGING >>", StartMerging) };

        protected virtual void StartMerging()
        {
            BGEditorUtility.CatchException(() =>
            {
                wizard.PageAutoChanges.ResetPage();
                wizard.PageConflicts.ResetPage();
                BGEditorUtility.Throw(Application.isPlaying, "Exit playmode before merging");
                BGEditorUtility.Throw(BGRepoWindow.Instance.RepoChanged, "Please save or revert database changes before merging");
                var repo0 = GetRepo(repoProvider0);
                var repo1 = GetRepo(repoProvider1);
                var repo2 = GetRepo(repoProvider2);
                BGEditorUtility.Throw(repo0 == null, "Can not load repo #0");
                BGEditorUtility.Throw(repo1 == null, "Can not load repo #1");
                BGEditorUtility.Throw(repo2 == null, "Can not load repo #2");
                BGEditorUtility.Throw(repoProvider2.ArePathsEqual(repoProvider0), "Database #2 and #0 use the same path");
                if (repo0.CountMeta == 0 && !BGEditorUtility.Confirm("Database #0 is empty. Do you want to continue?")) return;
                if (repo1.CountMeta == 0 && !BGEditorUtility.Confirm("Database #1 is empty. Do you want to continue?")) return;
                if (repo2.CountMeta == 0 && !BGEditorUtility.Confirm("Database #2 is empty. Do you want to continue?")) return;
                if (repo0.CountMeta != 0 && repo1.CountMeta != 0 && CommonTablesCount(repo0, repo1) == 0 &&
                    !BGEditorUtility.Confirm("Database #0 and Database#1 have no common tables. Do you want to continue?")) return;
                if (repo0.CountMeta != 0 && repo2.CountMeta != 0 && CommonTablesCount(repo0, repo2) == 0 &&
                    !BGEditorUtility.Confirm("Database #0 and Database#2 have no common tables. Do you want to continue?")) return;
                if (repo1.CountMeta != 0 && repo2.CountMeta != 0 && CommonTablesCount(repo1, repo2) == 0 &&
                    !BGEditorUtility.Confirm("Database #1 and Database#2 have no common tables. Do you want to continue?")) return;

                BGMergePageStart.CheckError(repoProvider1.Repo, repoProvider2.Repo);

                var result = new BGMerger3(repo0, repo1, repo2).Merge();
                if (result.priorityConflicts.Count > 0)
                {
                    wizard.PagePriorityConflicts.Result = result;
                    wizard.MoveTo(StateEnum.PriorityConflictsPage);
                }
                else Move(result);
            });
        }

        public void Move(BGMergeResult result)
        {
            if (result.changes.Count > 0)
            {
                wizard.PageAutoChanges.Result = result;
                wizard.MoveTo(StateEnum.AutoChangesPage);
            }
            else if (result.conflicts.Count > 0)
            {
                wizard.PageConflicts.Conflicts = result.conflicts;
                wizard.MoveTo(StateEnum.ConflictsPage);
            }
            else wizard.MoveTo(StateEnum.ResultPage);
        }

        protected override void MyGui()
        {
            if (!BGRepo.Ok)
            {
                GUILayout.Label("Default database is not loaded!", BGStyle.Attention, GUILayout.Width(150));
                return;
            }


            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Vertical(() =>
                {
                    repoProvider1.Gui();
                    repoProvider2.Gui();
                    repoProvider0.Gui();
                });

                GUILayout.Space(4);
                if (GUILayout.Button(new GUIContent("Help", "Open help page in your browser"), BGStyle.Button, GUILayout.Width(60), GUILayout.Height(60))) 
                    Application.OpenURL("www.Origine.com/BGDatabase/MergeTool#3way");

                GUILayout.Space(4);
            });
            BGEditorUtility.HelpBox("Setup databases #0 and #2 and press 'START MERGING >>' button below to start merging process" + Environment.NewLine + "" +
                                    "Two requirements must be fulfilled:" + Environment.NewLine +
                                    "1) Database #1 and Database #2 both should originate from Database #0" + Environment.NewLine +
                                    "2) Database #1 should be a first level child of Database #0"
                , MessageType.Info
            );
        }

        private static BGRepo GetRepo(BGMergeDbProvider dbProvider) => dbProvider.EnsureRepo();

        private static int CommonTablesCount(BGRepo repo1, BGRepo repo2)
        {
            var result = 0;
            repo1.ForEachMeta(meta1 =>
            {
                if (repo2.HasMeta(meta1.Id)) result++;
            });
            return result;
        }
    }
}