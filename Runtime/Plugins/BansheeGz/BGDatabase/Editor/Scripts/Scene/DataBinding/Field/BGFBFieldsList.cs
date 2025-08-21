/*
<copyright file="BGFBFieldsList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    internal class BGFBFieldsList : BGFBCloseableList<BGDBField.FieldPath>
    {
        public Action AdditionalGui;
        private readonly BGFBFilter<BGDBField.FieldPath> filter = new BGFBFilter<BGDBField.FieldPath>((type, s) => type.PathAsNames.IndexOf(s, StringComparison.OrdinalIgnoreCase) != -1);

        public BGFBFieldsList(BGMetaEntity meta, Type targetType, BGDBField.FieldPath selected) : base("Field", null, selected)
        {
            CustomNameProvider = FieldPathNameProvider;
            var fieldsList = new List<BGDBField.FieldPath>();
            BGEditorDataBinderFieldGo.FillFields(meta, targetType, fieldsList);
            Provider = () => filter.DoFilter(fieldsList);
            Selected = selected;
            HeightProvider = () => BGEditorDataBinderFieldGo.DefaultListHeight;
        }

        public BGFBFieldsList(BGMetaEntity meta, BGDBField.FieldPath selected, Predicate<BGField> fieldsFilter = null) : base("Field", null, selected)
        {
            CustomNameProvider = FieldPathNameProvider;
            var fieldsList = new List<BGDBField.FieldPath>();
            meta.ForEachField(field => fieldsList.Add(new BGDBField.FieldPath(field, null)), fieldsFilter);
            Provider = () => filter.DoFilter(fieldsList);
            Selected = selected;
            HeightProvider = () => BGEditorDataBinderFieldGo.DefaultListHeight;
        }

        private static string FieldPathNameProvider(BGDBField.FieldPath t) => t == null ? "None" : t.PathAsNames;

        public override void Gui()
        {
            using (BGUsingEditor.DisableGUI(Selected == null))
            {
                if (GUILayout.Button("Clear value", BGStyle.Button)) Selected = null;
            }

            BGEditorUtility.Horizontal(() =>
            {
                filter.Gui();
                AdditionalGui?.Invoke();
            });

            base.Gui();
        }
    }
}