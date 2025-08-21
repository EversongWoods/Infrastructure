/*
<copyright file="BGFieldManagerUnityClassInlinedA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGFieldManagerUnityClassInlinedA<T> : BGFieldManagerA where T : class, new()
    {
        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var typed = (BGField<T>)field;
            var value = typed[entity.Index];
            if (value == null)
            {
                if (GUILayout.Button("Create", fieldContext.Last ? BGStyle.CellButton : BGStyle.CellButtonLB, fieldContext.Options)) typed[entity.Index] = new T();
            }
            else
            {
                fieldContext.WithWidthHeight(fieldContext.Width - BGEditorUtility.MinRowHeight, fieldContext.Height, () =>
                {
                    GUILayout.Label("", fieldContext.Last ? BGStyle.Cell : BGStyle.CellLB, fieldContext.Options);
                    var rect = GUILayoutUtility.GetLastRect();
                    var position = new Rect(rect.x + 2, rect.y + 2, rect.width - 4, rect.height - 4);

                    EditorGUI.BeginChangeCheck();
                    var newValue = Edit(position, value);
                    if (EditorGUI.EndChangeCheck()) typed[entity.Index] = newValue;
                });
                fieldContext.WithWidthHeight(BGEditorUtility.MinRowHeight, fieldContext.Height, () =>
                {
                    if (BGEditorUtility.RemoveButton(fieldContext)) typed[entity.Index] = null;
                });
            }
        }

        protected abstract T Edit(Rect position, T value);
    }
}