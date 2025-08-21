/*
<copyright file="BGRuntimeEntityFilter.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGRuntimeEntityFilter : BGRuntimeEntityFilterI
    {
        private readonly BGRuntimeEntitiesTableContext context;
        public event Action OnChange;
        private string filter;

        public BGRuntimeEntityFilter(BGRuntimeEntitiesTableContext context)
        {
            this.context = context;
        }

        public bool RequireSortedList => false;

        public void Gui()
        {
            var newFilter = GuiInternal();
            if (!string.Equals(filter, newFilter))
            {
                filter = newFilter;
                OnChange?.Invoke();
            }
        }

        private string GuiInternal()
        {
            var labelStyle = context.guiCustomization.GetToolbarStyle(BGRuntimeStyle.Editor_label);
            var controlStyle = context.guiCustomization.GetToolbarStyle(BGRuntimeStyle.Editor_textField);
            const string label = "Filter:";
            GUILayout.Label(label, labelStyle , GUILayout.Width(controlStyle.CalcSize(new GUIContent(label)).x));
            return GUILayout.TextField(filter, controlStyle, GUILayout.Width(100));
        }

        public void Filter(List<BGEntity> result)
        {
            if (string.IsNullOrEmpty(filter) || result.Count == 0) return;
            var filterUpper = filter.ToUpper(CultureInfo.InvariantCulture);
            var meta = result[0].Meta;
            for (var i = result.Count - 1; i >= 0; i--)
            {
                var entity = result[i];
                var delete = true;
                for (var j = 0; j < meta.CountFields; j++)
                {
                    var field = meta.GetField(j);
                    var stringValue = field.ToString(entity.Index);
                    if (string.IsNullOrEmpty(stringValue)) continue;
                    var stringValueUpper = stringValue.ToUpper(CultureInfo.InvariantCulture);
                    if (stringValueUpper.IndexOf(filterUpper, StringComparison.Ordinal) == -1) continue;
                    delete = false;
                    break;
                }

                if (delete) result.RemoveAt(i);
            }
        }
    }
}