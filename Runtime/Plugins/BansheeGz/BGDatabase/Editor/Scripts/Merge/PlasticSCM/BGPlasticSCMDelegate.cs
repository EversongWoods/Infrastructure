/*
<copyright file="BGPlasticSCMDelegate.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGPlasticSCMDelegate : BGPlasticSCMDelegateA
    {
        
        private readonly BGMerge3Wizard wizard;

        public BGPlasticSCMDelegate()
        {
            wizard = new BGMerge3Wizard(BGRepoWindow.Instance);
            wizard.ReplacePage(BGMerge3PageA.StateEnum.StartPage, new BGPlasticSCMPageStart(wizard));
            // wizard.ReplacePage(BGMerge3PageA.StateEnum.ResultPage, new BGPlasticSCMPageResult(wizard));
        }

        public override void Gui()
        {
            wizard.Gui();
        }

        public override void ResetWizard(bool showAnimation)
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

        private void ResetWizard()
        {
            wizard.IsReloading = false;
        }
    }
}