/*
<copyright file="BGMergePageStart.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMergePageStart : BGMergePageA
    {
        private readonly BGMergeDbProvider repoProvider1;
        private readonly BGMergeDbProvider repoProvider2;
        public override StateEnum Page =>StateEnum.StartPage;

        public BGMergePageStart(BGMergeWizard2Way wizard) : base(wizard)
        {
            repoProvider1 = new BGMergeDbProvider("#1", BGMergeDbProvider.RoleEnum.Default, true);
            repoProvider2 = new BGMergeDbProvider("#2", BGMergeDbProvider.RoleEnum.Merge2Db2, true);
        }

        protected override WizardButton[] MyButtons() => new []{new WizardButton("MERGE >>", StartPage2ResultPage)};

        protected override void MyGui()
        {
            repoProvider1.Gui();
            repoProvider2.Gui();
            BGEditorUtility.HelpBox("Setup 2nd database and press on 'Merge' button below to start merging", MessageType.Info);
        }
        
        private void StartPage2ResultPage()
        {
            BGEditorUtility.CatchException(() =>
            {
                BGEditorUtility.Throw(Application.isPlaying, "Exit playmode before merging");
                BGEditorUtility.Throw(BGRepoWindow.Instance.RepoChanged, "Please save or revert database changes before merging");
                repoProvider1.EnsureRepo();
                repoProvider2.EnsureRepo();
                CheckError(repoProvider1.Repo, repoProvider2.Repo);

                wizard.PageResult.table = new BGMergeTable(() => repoProvider1.Repo, () => repoProvider2.Repo);
                wizard.PageResult.table.RequestUpdate();
                wizard.MoveTo(StateEnum.ResultPage);
            }, null, null, false);
        }
        
        public static void CheckError(BGRepo repo1, BGRepo repo2)
        {
            try
            {
                foreach (var customMerger in BGMerger.CustomMergers)
                {
                    customMerger.Check(new BGCustomMergerProcessContext { repo1 = repo1, repo2 = repo2 });
                }
            }
            catch (Exception e)
            {
                throw new Exception("Unresolvable conflict: " + e.Message);
            }

        }

    }
}