/*
<copyright file="BGPlasticSCMPane.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPlasticSCMPane : BGView
    {
        private readonly BGMerge3Wizard wizard;

        private bool WIP = false;

        public BGPlasticSCMPane()
        {
            wizard = new BGMerge3Wizard(BGRepoWindow.Instance);
            wizard.ReplacePage(BGMerge3PageA.StateEnum.StartPage, new BGPlasticSCMPageStart(wizard));
            // wizard.ReplacePage(BGMerge3PageA.StateEnum.ResultPage, new BGPlasticSCMPageResult(wizard));
        }

        public override void Gui()
        {
            if (WIP) BGEditorUtility.HelpBox("This is a WIP", MessageType.Info);
            else wizard.Gui();
        }

        public void ResetWizard(bool showAnimation)
        {
            if (showAnimation)
            {
                wizard.IsReloading = true;
                wizard.MoveTo(BGMerge3PageA.StateEnum.StartPage, ResetWizard);
            }
            else
            {
                ResetWizard();
            }
        }

        private void ResetWizard() => wizard.IsReloading = false;
    }
}