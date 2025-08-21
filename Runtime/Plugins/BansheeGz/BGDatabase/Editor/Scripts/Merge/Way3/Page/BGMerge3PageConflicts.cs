/*
<copyright file="BGMerge3PageConflicts.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMerge3PageConflicts : BGMerge3PageA
    {
        private BGMerge3ConflictsTable conflictsTable;
        public override StateEnum Page =>StateEnum.ConflictsPage;

        public List<BGMergeConflictA> Conflicts
        {
            set => conflictsTable = GetConflictTable(value);
        }

        public BGMerge3PageConflicts(BGMerge3Wizard wizard) : base(wizard)
        {
        }

        protected override WizardButton[] MyButtons()
        {
            return new[]
            {
                new WizardButton("<< EXIT", () =>
                {
                    if (!BGEditorUtility.Confirm("Are you sure you want to exit wizard? Some changes may be applied already, reload database to revert them")) return;
                    wizard.MoveTo(StateEnum.StartPage);
                }),
                new WizardButton("APPLY >>", () =>
                {
                    if (BGEditorUtility.ShowInfo(!conflictsTable.AllResolved, "Resolve all conflicts to proceed")) return;

                    if (BGEditorUtility.CatchException(() =>
                    {
                        BGEditorUtility.FireAnyChangeAndMarkDirtyKeysAndIndexes(BGRepo.I);
                        
                        foreach (var model in conflictsTable.Models) model.Apply();
                        
                    })) return;
                    wizard.MoveTo(StateEnum.ResultPage);
                })
            };
        }

        protected override void MyGui()
        {
            if (wizard.ShowReloading()) return;
            if (conflictsTable == null) wizard.MoveTo(StateEnum.StartPage, null, true);
            else conflictsTable.Gui();
        }

        public static BGMerge3ConflictsTable GetConflictTable(List<BGMergeConflictA> models)
        {
            return new BGMerge3ConflictsTable(models, false)
            {
                HeightProvider = () => (int)(BGRepoWindow.Instance.position.height - BGImportStructureWizard.ButtonHeight * 2 - BGEditorUtility.MinRowHeight * 2)
            };
        }
        public override void ResetPage() => conflictsTable = null;

    }
}