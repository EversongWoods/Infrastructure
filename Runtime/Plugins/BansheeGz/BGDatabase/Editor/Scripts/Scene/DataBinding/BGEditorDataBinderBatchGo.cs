/*
<copyright file="BGEditorDataBinderBatchGo.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    [CustomEditor(typeof(BGDataBinderBatchGo))]
    public class BGEditorDataBinderBatchGo : BGEditorDataBinderGoA
    {
        private BGDataBinderBatchGo dataBinderBatchGo;

        private BGBindersTableField tableFields;
        private BGBindersTableTemplate tableTemplates;
        private BGBindersTableGraph tableGraph;

        protected override void OnEnableInternal()
        {
            dataBinderBatchGo = (BGDataBinderBatchGo)target;

            tableFields = new BGBindersTableField(dataBinderBatchGo);
            tableTemplates = new BGBindersTableTemplate(dataBinderBatchGo);
            tableGraph = new BGBindersTableGraph(dataBinderBatchGo);
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            // serializedObject.Update();

            BGEditorUtility.UniformStyle(() =>
            {
                BGEditorUtility.Horizontal(() =>
                {
                    var oldValue = dataBinderBatchGo.ShowResults;
                    if (oldValue != GUILayout.Toggle(oldValue, "Show results", BGStyle.Editor_toggle, GUILayout.Width(100)))
                    {
                        var property = serializedObject.FindProperty("showResults");
                        Change(property, () => property.boolValue = !oldValue);
                        GUIUtility.ExitGUI();
                    }

                    GUILayout.Space(8);
                    SourceMethod(false);
                });
                ShowSourceManualWarning();

                tableFields.Gui();
                GUILayout.Space(8);
                tableTemplates.Gui();
                GUILayout.Space(8);
                tableGraph.Gui();

                BGEntityNavigation.ProcessEffect(BGEntityNavigation.EffectOrigin.Inspector);

                IgnoreErrors();

                var error = dataBinderBatchGo.Error;
                if (error != null) BGEditorUtility.HelpBox("Errors list:" + Environment.NewLine + error, MessageType.Error);
                
                BindButtons();
            });
        }

        protected override void BeforeBind()
        {
            var objects = new List<Object>();
            Gather(dataBinderBatchGo.FieldBinders, objects);
            Gather(dataBinderBatchGo.TemplateBinders, objects);
            Gather(dataBinderBatchGo.GraphBinders, objects);

            if (objects.Count == 0) return;
            Undo.RecordObjects(objects.ToArray(), "before binding");
        }

        private static void Gather<T>(List<T> binders, List<Object> result) where T:BGDBA
        {
            if (binders == null || binders.Count == 0) return;
            foreach (var binder in binders)
            {
                if(binder.Error!=null) continue;
                result.Add(binder.TargetComponent);
            }
        }

        protected override void BeforeReverseBind() => Undo.RecordObject(dataBinderBatchGo, "before reverse binding");
    }
}