/*
<copyright file="BGMerge3PageAutoChanges.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMerge3PageAutoChanges : BGMerge3PageA
    {
        public override StateEnum Page => StateEnum.AutoChangesPage;

        public BGMergeResult Result
        {
            set
            {
                autoChangesTable = new BGMerge3AutoChangesTable(value.changes);
                localChangesTable = new BGMerge3LocalChangesTable(value.localChanges);
            }
        }

        private BGMerge3AutoChangesTable autoChangesTable;
        private BGMerge3LocalChangesTable localChangesTable;

        private readonly BGTabbedViewCompact tabbedView;

        public BGMerge3PageAutoChanges(BGMerge3Wizard wizard) : base(wizard)
        {
            tabbedView = new BGTabbedViewCompact(new[] { "Auto changes (DB #2 -> DB #1)", "Local changes (DB #1 -> DB #2)" },
                new BGView[]
                {
                    new BGView.DefaultView(() => autoChangesTable.Gui()),
                    new BGView.DefaultView(() => localChangesTable.Gui())
                }) { ExpandHeight = true };
        }

        protected override WizardButton[] MyButtons()
        {
            return new[]
            {
                new WizardButton("<< EXIT", () => wizard.MoveTo(StateEnum.StartPage)),
                new WizardButton("APPLY CHANGES >>", () =>
                {
                    BGEditorUtility.CatchException(() =>
                    {
                        //run for 3 times max
                        var changes = autoChangesTable.Changes;
                        BGMergeResult result = null;
                        for (var i = 0; i < 3 && changes.Count > 0; i++)
                        {
                            foreach (var model in changes) model.Apply();
                            result = new BGMerger3(wizard.PageStart.Repo0, wizard.PageStart.Repo1, wizard.PageStart.Repo2).Merge();
                            changes = result.changes;
                        }

                        if (BGEditorUtility.ShowInfo(changes.Count > 0, "Unexpected error occured: can not apply all the changes automatically! " +
                                                                        "Remaining changes are shown in the table"))
                        {
                            autoChangesTable.Changes = changes;
                            return;
                        }

                        BGEditorUtility.FireAnyChangeAndMarkDirtyKeysAndIndexes(BGRepo.I);

                        var conflicts = result?.conflicts;
                        if (conflicts == null || conflicts.Count == 0) wizard.MoveTo(StateEnum.ResultPage);
                        else
                        {
                            wizard.PageConflicts.Conflicts = result.conflicts;
                            wizard.MoveTo(StateEnum.ConflictsPage);
                        }
                    });
                })
            };
        }

        protected override void MyGui()
        {
            if (wizard.ShowReloading()) return;
            if (autoChangesTable == null) wizard.MoveTo(StateEnum.StartPage, null, true);
            else tabbedView.Gui();
        }

        public override void ResetPage()
        {
            autoChangesTable = null;
            localChangesTable = null;
        }
    }
}