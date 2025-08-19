/*
<copyright file="BGFieldManagerArrayByte.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerArrayByte : BGFieldManagerWithButtonA
    {
        protected override Vector2 PopupSize => new Vector2(500, 500);
        private BGScrollView.DefaultScrollView scrollView;
        private Vector2 scrollPos;

        protected override string GetButtonText(BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var val = (byte[])field.GetValue(entity.Index);
            return val == null || val.Length == 0 ? "[Empty]" : "[" + val.Length + "] bytes";
        }

        protected override bool HasValue(BGField field, BGEntity entity)
        {
            var val = (byte[])field.GetValue(entity.Index);
            return val != null && val.Length > 0;
        }

        protected override void PopupGui(BGEntity entity, BGField field)
        {
            EditorGUILayout.LabelField(entity.Name + "." + field.Name + " (base64 encoded string)", BGStyle.CellHeader);

            var value = (byte[])field.GetValue(entity.Index);

            var strValue = value == null || value.Length == 0 ? "" : Convert.ToBase64String(value);

            scrollPos = GUILayout.BeginScrollView(scrollPos);
            var newValue = EditorGUILayout.TextArea(strValue, new GUIStyle(BGStyle.Editor_textArea) { stretchHeight = true, stretchWidth = true });
            GUILayout.EndScrollView();

            if (string.Equals(strValue, newValue)) return;

            try
            {
                var result = Convert.FromBase64String(newValue);
                entityContext.SetLastUpdatedFieldId(field.Id);
                field.SetValue(entity.Index, result);
            }
            catch (Exception e)
            {
                //ignore
                // Debug.LogException(e);
            }
        }
    }
}