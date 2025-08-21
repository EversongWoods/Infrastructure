/*
<copyright file="BGMerge3PagePriorityConflicts.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMerge3PagePriorityConflicts : BGMerge3PageA
    {
        public override StateEnum Page => StateEnum.PriorityConflictsPage;

        private BGMerge3ConflictsTable conflictsTable;

        public BGMergeResult Result
        {
            set
            {
                conflictsTable = BGMerge3PageConflicts.GetConflictTable(value.priorityConflicts);
                conflictsTable.name = "Priority conflicts";
            }
        }

        public BGMerge3PagePriorityConflicts(BGMerge3Wizard wizard) : base(wizard)
        {
        }

        protected override WizardButton[] MyButtons()
        {
            return new[]
            {
                new WizardButton("<< EXIT", () => wizard.MoveTo(StateEnum.StartPage)),
                new WizardButton("APPLY >>", () =>
                {
                    if (BGEditorUtility.ShowInfo(!conflictsTable.AllResolved, "Resolve all conflicts to proceed")) return;

                    if (BGEditorUtility.CatchException(() =>
                    {
                        BGEditorUtility.FireAnyChangeAndMarkDirtyKeysAndIndexes(BGRepo.I);

                        foreach (var model in conflictsTable.Models) model.Apply();
                    })) return;
                    wizard.PageStart.Move(new BGMerger3(wizard.PageStart.Repo0, wizard.PageStart.Repo1, wizard.PageStart.Repo2).Merge());
                })
            };
        }

        protected override void MyGui()
        {
            if (wizard.ShowReloading()) return;
            if (conflictsTable == null) wizard.MoveTo(StateEnum.StartPage, null, true);
            else conflictsTable.Gui();
        }
    }
}