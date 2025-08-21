/*
<copyright file="BGMerge3Pane.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMerge3Pane : BGView
    {
        public readonly BGMerge3Wizard wizard;

        public BGMerge3Pane() => wizard = new BGMerge3Wizard(BGRepoWindow.Instance);

        public override void Gui()
        {
            wizard.Gui();
        }

        public void ResetWizard(bool showAnimation)
        {
            if (showAnimation)
            {
                wizard.IsReloading = true;
                wizard.MoveTo(BGMerge3PageA.StateEnum.StartPage, ResetWizard);
            }
            else ResetWizard();
        }

        private void ResetWizard()
        {
            wizard.IsReloading = false;
            wizard.ResetWizard();
        }
    }
}