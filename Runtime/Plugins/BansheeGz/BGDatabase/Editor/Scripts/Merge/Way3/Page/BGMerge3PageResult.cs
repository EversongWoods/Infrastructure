/*
<copyright file="BGMerge3PageResult.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMerge3PageResult : BGMerge3PageA
    {
        public override StateEnum Page => StateEnum.ResultPage;

        public BGMerge3PageResult(BGMerge3Wizard wizard) : base(wizard)
        {
        }

        protected override WizardButton[] MyButtons()
        {
            return new[]
            {
                new WizardButton("<< TO START", () => wizard.MoveTo(StateEnum.StartPage))
            };
        }

        protected override void MyGui()
        {
            BGEditorUtility.HelpBox("Finished ok! Review the changes under 'Database' tab, press on 'Save Repo' to confirm or 'Reload' to revert", MessageType.Info);
            GUILayout.FlexibleSpace();
        }
    }
}