/*
<copyright file="BGMergeWizard.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeWizard2Way : BGMergeWizard<BGMergePageA.StateEnum>
    {
        public BGMergePageStart PageStart;
        public BGMergePageResult PageResult;

        public BGMergeWizard2Way(EditorWindow window) : base(window)
        {
            PageStart = new BGMergePageStart(this);
            PageResult = new BGMergePageResult(this);

        }
        public override void ReplacePage(BGMergePageA.StateEnum t, BGMergeWizardPage page)
        {
            base.ReplacePage(t, page);
            switch (t)
            {
                case BGMergePageA.StateEnum.StartPage:
                    PageStart = (BGMergePageStart)page;
                    break;
                case BGMergePageA.StateEnum.ResultPage:
                    PageResult = (BGMergePageResult)page;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(t), t, null);
            }
        }
    }
}