/*
<copyright file="BGMergeWizardPage.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeWizardPage
    {
        public Action Gui { protected set; get; }
        public WizardButton[] Buttons{ protected set; get; }
        public string Name;
        public BGMergeWizardPage(Action gui, params WizardButton[] buttons)
        {
            Gui = gui;
            Buttons = buttons;
        }

        public override string ToString() => Name;

        public class WizardButton
        {
            public readonly string Name;
            public readonly Action OnClick;

            public WizardButton(string name, Action onClick)
            {
                Name = name;
                OnClick = onClick;
            }
        }

        public virtual void ResetPage()
        {
        }
    }
}