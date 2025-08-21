/*
<copyright file="BGMerge3Wizard.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGMerge3Wizard : BGMergeWizard<BGMerge3PageA.StateEnum>
    {
        public BGMerge3PageStart PageStart;
        public BGMerge3PagePriorityConflicts PagePriorityConflicts;
        public BGMerge3PageAutoChanges PageAutoChanges;
        public BGMerge3PageConflicts PageConflicts;
        public BGMerge3PageResult PageResult;

        public BGMerge3Wizard(EditorWindow window) : base(window)
        {
            PageStart = new BGMerge3PageStart(this);
            PagePriorityConflicts = new BGMerge3PagePriorityConflicts(this);
            PageAutoChanges = new BGMerge3PageAutoChanges(this);
            PageConflicts = new BGMerge3PageConflicts(this);
            PageResult = new BGMerge3PageResult(this);
        }

        public override void ReplacePage(BGMerge3PageA.StateEnum t, BGMergeWizardPage page)
        {
            base.ReplacePage(t, page);
            switch (t)
            {
                case BGMerge3PageA.StateEnum.StartPage:
                    PageStart = (BGMerge3PageStart)page;
                    break;
                case BGMerge3PageA.StateEnum.PriorityConflictsPage:
                    PagePriorityConflicts = (BGMerge3PagePriorityConflicts)page;
                    break;
                case BGMerge3PageA.StateEnum.AutoChangesPage:
                    PageAutoChanges = (BGMerge3PageAutoChanges)page;
                    break;
                case BGMerge3PageA.StateEnum.ConflictsPage:
                    PageConflicts = (BGMerge3PageConflicts)page;
                    break;
                case BGMerge3PageA.StateEnum.ResultPage:
                    PageResult = (BGMerge3PageResult)page;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(t), t, null);
            }
        }
    }
}