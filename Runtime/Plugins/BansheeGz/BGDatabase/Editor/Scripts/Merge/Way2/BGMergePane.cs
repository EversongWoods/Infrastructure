/*
<copyright file="BGMergePane.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMergePane : BGView
    {
        private readonly BGMergeWizard2Way wizard;


        public BGMergePane() => wizard = new BGMergeWizard2Way(BGRepoWindow.Instance);

        public override void Gui() => wizard.Gui();
        public override void Reset()
        {
        }

        public void ResetWizard(bool showAnimation)
        {
            if (showAnimation)
            {
                wizard.IsReloading = true;
                wizard.MoveTo(BGMergePageA.StateEnum.StartPage, ResetWizard);
            }
            else ResetWizard();
        }

        private void ResetWizard()
        {
            wizard.IsReloading = false;
            wizard.PageResult.table = null;
        }

    }
}