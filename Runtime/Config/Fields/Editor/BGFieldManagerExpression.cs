/*
<copyright file="BGFieldManagerAnimationCurve2018.cs" company="Origine">
    Copyright (c) 2018-2020 All Rights Reserved
</copyright>
*/

using GameDevWare.Dynamic.Expressions.CSharp;

using Origine;

using UnityEditor;

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerExpression : BGFieldManagerWithButtonA
    {
        private string value;
        private BGFieldExpression fieldOnOpen;
        private BGEntity entityOnOpen;

        protected override Vector2 PopupSize => new Vector2(500, 300);

        public BGFieldManagerExpression()
        {
            OnOpen += ReadValue;
        }

        protected override string GetButtonText(BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var expr = ((BGFieldExpression)field)?[entity.Index];
            return expr?.SyntaxTree.Format() ?? string.Empty;
        }

        private void ReadValue(object arg1, BGField field, BGEntity entity)
        {
            fieldOnOpen = (BGFieldExpression)field;
            value = fieldOnOpen[entity.Index]?.SyntaxTree?.Format() ?? string.Empty;
            entityOnOpen = entity;
        }

        protected override void PopupGui(BGEntity entity, BGField field)
        {
            value = EditorGUILayout.TextField(value, BGStyle.Editor_textArea, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
        }
 
        protected override void OnClose(EditorWindow popup)
        {
            if (fieldOnOpen == null)
                return;
            if (value == null
                || value.Trim() == "")
            {
                fieldOnOpen.ClearValue(entityOnOpen.Index);
                return;
            }
            var expr = value.ConvertToExpression();
            fieldOnOpen[entityOnOpen.Index] = expr;
        }
    }
}