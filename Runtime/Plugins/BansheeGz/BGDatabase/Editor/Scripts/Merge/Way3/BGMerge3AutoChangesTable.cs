/*
<copyright file="BGMerge3AutoChangesTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMerge3ChangesTable : BGMergeTableA
    {
        private List<BGMergeModelA> changes;

        public List<BGMergeModelA> Changes
        {
            get => changes;
            set => changes = value;
        }

        private readonly string help;

        public BGMerge3ChangesTable(string help, List<BGMergeModelA> changes) : base(null)
        {
            this.changes = changes;
            this.help = help;
            foreach (var change in this.changes) change.DisableApply = true;
            Provider = () => this.changes;
        }

        protected override void AdditionalHeader() => BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () => BGEditorUtility.Label(help));
    }

    public class BGMerge3AutoChangesTable : BGMerge3ChangesTable
    {
        public BGMerge3AutoChangesTable(List<BGMergeModelA> changes) : base("These changes will be applied automatically", changes)
        {
        }
    }

    public class BGMerge3LocalChangesTable : BGMerge3ChangesTable
    {
        public BGMerge3LocalChangesTable(List<BGMergeModelA> changes) : base("These changes are already in your local database. They are shown for review purpose only.", changes)
        {
        }
    }
}