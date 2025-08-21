/*
<copyright file="BGMergePageResult.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMergePageResult : BGMergePageA
    {
        public BGMergeTable table;

        public override StateEnum Page =>StateEnum.ResultPage;
        public BGMergePageResult(BGMergeWizard2Way wizard) : base(wizard)
        {
        }

        protected override WizardButton[] MyButtons()
        {
            return new WizardButton[]{new WizardButton("<< EXIT", GoBack)}; 
        }

        protected override void MyGui()
        {
            if (wizard.ShowReloading()) return;
            if (table != null)
            {
                table.Gui();
                if (table.Count == 0 && !table.Rebuilding)
                {
                    BGEditorUtility.HelpBox("No changes found", MessageType.Info);
                    GUILayout.FlexibleSpace();
                }
            }
        }

        private void GoBack()
        {
            if (!BGEditorUtility.Confirm("Do you want to go back?")) return;
            wizard.MoveTo(StateEnum.StartPage, () =>
            {
                wizard.IsReloading = false;
                table = null;
            });
        }
    }
}