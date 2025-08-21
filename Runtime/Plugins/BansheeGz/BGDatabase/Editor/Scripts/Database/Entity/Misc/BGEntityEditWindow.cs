/*
<copyright file="BGEntityEditWindow.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public class BGEntityEditWindow : EditorWindow
    {
        private BGEntity entity;

        public int FieldValueWidth => Math.Max((int)(EditorGUIUtility.currentViewWidth - EditorGUIUtility.labelWidth) - 42, 60);

        public BGEntityViewContext Context => new BGEntityViewContext(BGEntityViewContext.ModeEnum.Editor, null);

        public BGFieldViewContext FieldContext => new BGFieldViewContext(FieldValueWidth, BGEditorUtility.MinRowHeight, 0, 1);

        public GUILayoutOption[] LabelOptions
        {
            get { return new[] { GUILayout.Width(EditorGUIUtility.labelWidth + 4), GUILayout.Height(BGEditorUtility.MinRowHeight) }; }
        }

        private BGScrollView.DefaultScrollView scrollView;
        private readonly List<Tuple<BGField, BGFieldManagerA>> managers = new List<Tuple<BGField, BGFieldManagerA>>();

        public static void OpenWindow(BGEntity entity)
        {
            var window = GetWindow<BGEntityEditWindow>();
            window.Entity = entity;
            window.titleContent = new GUIContent("BGDatabase:EntityEditor");
            window.Show();
        }

        private BGEntity Entity
        {
            set
            {
                scrollView = new BGScrollView.DefaultScrollView(ShowFieldsInternal, false, false);
                entity = value;
                managers.Clear();
                entity.Meta.ForEachField(field => managers.Add(Tuple.Create(field, BGFieldManagerA.GetManager(field.GetType()))));
            }
        }

        private void OnGUI()
        {
            BGEditorUtility.WindowLayout(null, () =>
            {
                if (entity == null || entity.IsDeleted || entity.Meta == null || entity.Meta.IsDeleted)
                    BGEditorUtility.HelpBox("Please re-open this window, because the context was lost", MessageType.Error);
                else Gui();
            });
        }

        private void OnDestroy() => scrollView = null;

        private void Gui()
        {
            if (Toolbar()) return;
            ShowFields();
        }

        private void ShowFields()
        {
            GUILayout.Space(2);
            BGEditorUtility.TabPanel("[" + entity.Meta.Name + "] fields", () => scrollView.Gui());
        }

        private void ShowFieldsInternal()
        {
            var context = Context;
            var fieldContext = FieldContext;
            var labelOptions = LabelOptions;
            for (var i = 0; i < managers.Count; i++)
            {
                var (field, manager) = managers[i];
                if (entity.Meta.EmptyName && field is BGFieldEntityName) return;

                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.Label(field.Name, i == 0 ? BGStyle.CellHeader : BGStyle.CellHeaderLRB, labelOptions);
                    manager.Edit(context, field, entity, fieldContext);
                });
            }
        }

        private bool Toolbar()
        {
            var closeRequested = false;
            BGEditorUtility.Horizontal(() =>
            {
                if (BGEditorUtility.Button(new GUIContent("Delete row", "Delete this entity"), 80))
                {
                    entity.Delete();
                    Close();
                    closeRequested = true;
                    return;
                }

                BGEditorUtility.Label("Id: ");
                EditorGUILayout.TextField("" + entity.Id, BGStyle.Editor_textField);
                GUILayout.FlexibleSpace();
                if (BGEditorUtility.Button(new GUIContent("Navigate", "Navigate to current entity in main database window"), 70))
                {
                    BGEntityNavigation.Navigate(BGEntityNavigation.GetPointer(entity), BGEntityNavigation.EffectOrigin.Buttons);
                }

                if (BGEditorUtility.Button(new GUIContent("Close", "Close popup editor (this window)"), 50))
                {
                    Close();
                    closeRequested = true;
                    return;
                }
            });
            return closeRequested;
        }
    }
}