/*
<copyright file="BGFieldManagerMetaReference.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerMetaReference : BGFieldManagerWithButtonA
    {
        protected override Vector2 PopupSize => new Vector2(300, 500);

        protected MetasList list;

        protected override string GetButtonText(BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var fieldTyped = (BGFieldMetaReference)field;
            var value = fieldTyped[entity.Index];
            return value == null ? "No value" : value.Name;
        }

        protected override bool HasValue(BGField field, BGEntity entity) => ((BGFieldMetaReference)field)[entity.Index] != null;

        protected override void PopupGui(BGEntity entity, BGField field)
        {
            var fieldTyped = (BGFieldMetaReference)field;
            var value = fieldTyped[entity.Index];
            list.Selected = value;
            if (list.OnSelect == null)
                list.OnSelect = meta =>
                {
                    fieldTyped[entity.Index] = meta;
                    popup.Close();
                };

            list.Gui();
        }

        public override void Open(BGField field, BGEntity entity)
        {
            base.Open(field, entity);
            list = new MetasList(field.Repo, (int)PopupSize.y);
        }

        protected override void OnClose(EditorWindow popup)
        {
            base.OnClose(popup);
            list = null;
        }

        protected class MetasList : BGListView<BGMetaEntity>
        {
            private readonly List<BGMetaEntity> allMetas = new List<BGMetaEntity>();
            private readonly BGTableFocusController.TransferFocus focus = new BGTableFocusController.TransferFocus();
            private string filter;

            internal Predicate<BGMetaEntity> customFilter
            {
                set
                {
                    for (var i = allMetas.Count - 1; i >= 0; i--)
                    {
                        var meta = allMetas[i];
                        if (!value(meta)) allMetas.RemoveAt(i);
                    }
                }
            }

            public MetasList(BGRepo repo, int height) : base(null, null)
            {
                ExitGuiOnSelect = false;
                HeightProvider = () => height;
                repo.FindMetas(allMetas);
                Provider = () =>
                {
                    if (string.IsNullOrEmpty(filter)) return allMetas;
                    IEnumerable<BGMetaEntity> result = allMetas;
                    if (!string.IsNullOrEmpty(filter)) result = result.Where(m => m.Name.IndexOf(filter, StringComparison.InvariantCultureIgnoreCase) != -1);
                    return result.ToList();
                };
            }

            public override void Gui()
            {
                if (BGEditorUtility.Button("Clear value")) Selected = null;
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.Label("Filter", string.IsNullOrEmpty(filter) ? BGStyle.Editor_label : new GUIStyle(BGStyle.Editor_label) { normal = { textColor = Color.red } }, GUILayout.Width(60));
                    focus.Start();
                    filter = GUILayout.TextField(filter, BGStyle.Editor_textField);
                    focus.End();
                });
                base.Gui();
            }
        }
    }
}