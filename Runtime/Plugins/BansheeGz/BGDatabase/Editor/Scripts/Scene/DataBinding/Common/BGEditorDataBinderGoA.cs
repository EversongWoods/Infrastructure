/*
<copyright file="BGEditorDataBinderGoA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGEditorDataBinderGoA : UnityEditor.Editor
    {
        protected BGDataBinderGoA dataBinderGo;
        private bool inited;

        private BGButtonGroup sourceButtonGroup;

        public void OnEnable()
        {
            // BGStyle.Init();

            dataBinderGo = (BGDataBinderGoA)target;

            sourceButtonGroup = new BGButtonGroup(new GUIContent("Bind on"), 50,
                new[]
                {
                    new GUIContent("Start", "Binding will be called from Start method"),
                    new GUIContent("Awake", "Binding will be called from Awake method"),
                    new GUIContent("Manual", "Binding will not be called. You need to execute it from your script using Bind method")
                },
                new int[] { 60, 60, 60 }, () =>
                {
                    Change(serializedObject, "sourceMethod", property => property.enumValueIndex = sourceButtonGroup.Current);
                    GUIUtility.ExitGUI();
                })
            {
                Current = (int)dataBinderGo.SourceMethod
            };
        }

        protected abstract void OnEnableInternal();

        public override void OnInspectorGUI()
        {
            if (inited) return;
            inited = true;
            OnEnableInternal();
        }

        public static void Change(SerializedObject serializedObject, string[] names, Action<SerializedProperty[]> action)
        {
            Undo.RecordObject(serializedObject.targetObject, "entity changed");
            var properties = new SerializedProperty[names.Length];
            for (var i = 0; i < names.Length; i++) properties[i] = serializedObject.FindProperty(names[i]);
            action(properties);
            serializedObject.ApplyModifiedProperties();
        }

        public static void Change(SerializedObject serializedObject, string name, Action<SerializedProperty> action, bool nested = false)
        {
            if (!nested) Undo.RecordObject(serializedObject.targetObject, "entity changed");
            var property = serializedObject.FindProperty(name);
            action(property);
            if (!nested) serializedObject.ApplyModifiedProperties();
        }

        public static void Change(SerializedProperty property, Action action)
        {
            Undo.RecordObject(property.serializedObject.targetObject, "entity changed");
            action();
            property.serializedObject.ApplyModifiedProperties();
        }

        protected void SourceMethod(bool showManualWarning = true)
        {
            sourceButtonGroup.Gui();
            if (showManualWarning) ShowSourceManualWarning();
        }

        protected static void BindIfRuntime(BGDataBinderGoA binder)
        {
            if (!Application.isPlaying) return;
            if (binder.Error != null) return;
            binder.Bind();
        }

        protected void ShowSourceManualWarning()
        {
            if (dataBinderGo.SourceMethod == BGDataBinderGoA.SourceMethodEnum.Manual)
                BGEditorUtility.HelpBox("You choose manual binding, meaning binding will not be applied automatically", MessageType.Warning);
        }

        protected void IgnoreErrors()
        {
            BGEditorUtility.EditorToggle(new GUIContent("Ignore errors", "If you toggle it on, errors for this binder will be ignored, otherwise they will be printed to a console as exceptions"),
                dataBinderGo.IgnoreErrors, b =>
                {
                    Change(serializedObject, "ignoreErrors", property => property.boolValue = b);
                    GUIUtility.ExitGUI();
                });
        }

        protected void BindButtons()
        {
            using (BGUsingEditor.DisableGUI(dataBinderGo.Error != null))
            {
                BGEditorUtility.Horizontal(() =>
                {
                    if (BGEditorUtility.Button("Bind"))
                    {
                        BeforeBind();
                        dataBinderGo.Bind();
                        //repaint scene view
                        EditorUtility.SetDirty(dataBinderGo);
                        SceneView.RepaintAll();
                    }

                    using (BGUsingEditor.DisableGUI(!dataBinderGo.SupportReverseBinding))
                    {
                        if (BGEditorUtility.Button("Reverse Bind"))
                        {
                            BeforeReverseBind();
                            dataBinderGo.ReverseBind();
                        }
                    }

                    if (BGEditorUtility.Button("Save database")) BGEditorEntityGoDefault.Save();
                });
            }
        }

        protected virtual void BeforeBind()
        {
        }

        protected virtual void BeforeReverseBind()
        {
        }

        public void PropertyField(string name) => EditorGUILayout.PropertyField(Find(name));

        public SerializedProperty Find(string name) => serializedObject.FindProperty(name);

        protected virtual void OnDisable() => inited = false;
    }
}