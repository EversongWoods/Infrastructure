/*
<copyright file="BGMergePageA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMergePageA : BGMergeWizardPage
    {
        public enum StateEnum
        {
            StartPage,
            ResultPage,
        }
        protected readonly BGMergeWizard2Way wizard;
        public BGMergePageA(BGMergeWizard2Way wizard) : base(null, null)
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