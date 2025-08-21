/*
<copyright file="BGMerge3PageA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMerge3PageA : BGMergeWizardPage
    {
        public enum StateEnum
        {
            StartPage,
            PriorityConflictsPage,
            AutoChangesPage,
            ConflictsPage,
            ResultPage,
        }

        protected readonly BGMerge3Wizard wizard;
        public BGMerge3PageA(BGMerge3Wizard wizard) : base(null, null)
        {
            this.wizard = wizard;
            wizard.AddPage(Page, this);
            Gui = MyGui;
            Buttons = MyButtons();
        }

        public abstract StateEnum Page { get; }
        protected abstract WizardButton[] MyButtons();

        protected abstract void MyGui();
    }
}