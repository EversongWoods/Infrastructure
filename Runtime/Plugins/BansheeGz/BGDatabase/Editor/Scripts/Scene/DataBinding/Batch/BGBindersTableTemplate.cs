/*
<copyright file="BGBindersTableTemplate.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGBindersTableTemplate : BGBindersTable<BGDBTemplate>
    {
        public BGBindersTableTemplate(BGDataBinderBatchGo binder) : base("Template binders", binder,  () => binder.TemplateBinders ?? new List<BGDBTemplate>(), .4f)
        {
        }

        protected override Type GetValueType(BGDBTemplate binder) => typeof(string);

        protected override void ShowResult(BGDBTemplate item, float totalWidth)
        {
            var text = (string)item.ValueToBind ?? "";
            GUILayout.TextArea(text, BGStyle.Editor_textArea, GUILayout.Width(totalWidth));
        }

        protected override void AddColumnsInternal(float availableSpace)
        {
            columns.Add(new Column(availableSpace, "Template", "Template text. Combine static text with fields values", (i, binder, options) =>
            {
                var myBinder = (BGDBTemplate)binder;
                if (GUILayout.Button(myBinder.Template, BGStyle.CellButtonLB, options))
                    BGPopup.Popup("Edit template", 500, 300, popup =>
                    {
                        var newValue = EditorGUILayout.TextArea(myBinder.Template, new GUIStyle(BGStyle.Editor_textArea) { stretchHeight = true, stretchWidth = true });
                        if (string.Equals(newValue, myBinder.Template)) return;
                        
                        Undo.RecordObject(batchBinder, "template change");
                        myBinder.Template = newValue;
                        if (binder.LiveUpdate && EditorApplication.isPlaying) binder.Bind();
                    });
            }));
        }

        protected override void ClearAll(BGDBTemplate binder)
        {
            base.ClearAll(binder);
            binder.Template = null;
        }
        
        protected override BGDBTemplate Add()
        {
            var template = new BGDBTemplate();
            batchBinder.EnsureTemplateBinders().Add(template);
            return template;
        }
        
        protected override void Delete(BGDBTemplate binder) => batchBinder.TemplateBinders.Remove(binder);

    }
}