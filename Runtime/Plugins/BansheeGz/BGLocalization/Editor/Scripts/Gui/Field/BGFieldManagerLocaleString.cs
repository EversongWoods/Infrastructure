/*
<copyright file="BGFieldManagerLocaleString.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerLocaleString : BGFieldManagerA
    {
        private readonly BGFieldManagerString delegateManager = new BGFieldManagerString();
        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var typed = (BGFieldLocaleString)field;
            string value = null;
            if (!IsActionValid(() => value = typed[entity.Index], fieldContext.Options, fieldContext.Last)) return;
            // var val = EditorGUILayout.TextField(value, BGFieldManagerString.GetStyle(fieldContext, value), fieldContext.Options);
            var val = !delegateManager.RichText ? delegateManager.Show(value, fieldContext) : delegateManager.EditWithRichText(fieldContext, field.ToString() + entity.Index, value);
            if (!string.Equals(value, val)) typed[entity.Index] = val;
        }

        public static bool IsActionValid(Action action, GUILayoutOption[] options, bool last)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception e)
            {
                GUILayout.Label(new GUIContent(e.Message, e.Message),
                    new GUIStyle(last ? BGStyle.CellNoValue : BGStyle.CellNoValueLB) { normal = { textColor = new Color(1f, 0f, 0f, 0.79f) } },
                    options
                );
                return false;
            }
        }
    }
}