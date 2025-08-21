/*
<copyright file="BGFieldManagerNested.cs" company="Origine">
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
    public partial class BGFieldManagerNested : BGFieldManagerA, BGFieldManagerWithButtonI
    {
        internal static readonly Vector2 nestedTablePopupSize = new Vector2(900, 400);
        public override bool CanReceiveKeyboardFocus => false;

        public BGButtonTextProviderI ButtonTextProvider { private get; set; }

        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var nested = (BGFieldNested)field;

            var value = nested.OwnerRelation.GetRelatedIn(entity.Id);
            if (!BGFieldManagerWithButtonA.GetTextFromTextProvider(ButtonTextProvider, field, entity, out var text)) text = GetButtonText(value);
            if (!GUILayout.Button(new GUIContent(text, text), BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, value.Count != 0), fieldContext.Options)) return;

            context.SetLastEditRequestEntityId(entity.Id, field.Id);

            //navigation
            if (!BGEntityNavigation.IgnoreNavigation)
            {
                BGEntityNavigation.ClearForward();
                if (context.parentView?.Delegate is BGTableEntities table) BGEntityNavigation.AddBack(table.CreatePointer());
                else BGEntityNavigation.AddBack(entity.MetaId, entity.Id);
            }

            BGEditorUtility.ResetKeyboardControl();
            if (context.parentView != null)
            {
                BGEditorUtility.ResetHotControl();
                var parentTable = context.parentView.Delegate as BGTableEntities;
                var tableNested = new BGTableNested(context, entity, nested.OwnerRelation, parentTable, parentTable?.Window)
                {
                    ViewportSizeProvider = parentTable?.ViewportSizeProvider,
                    // DisableNavigationButtons = parentTable?.DisableNavigationButtons ?? false,
                };
                tableNested.AssignToContext();
                context.parentView.Delegate = tableNested;

                //is there a better way to find out if the main table is currently used?
                if (context.Widget is BGTableEntities && BGRepoWindow.Active && BGRepoWindow.Instance.TabbedView != null)
                    BGRepoWindow.Instance.TabbedView.DatabaseMetaChanged(nested.NestedMeta);
            }
            else
            {
                ShowPopup("Nested entities", context.Mode, (popup, newContext) =>
                    new BGTableNested(newContext, entity, nested.OwnerRelation, null, popup)
                    {
                        DisableNavigationButtons = true,
                    });
            }
        }

        public static void ShowPopup(string title, BGEntityViewContext.ModeEnum contextMode, Func<EditorWindow, BGEntityViewContext, BGTableEntities> provider)
        {
            var regular = BGEditorPrefs.NestedPopupInRegularWindow;
            var popup = EditorWindow.GetWindow<NestedPopupWindow>(!regular, title, true);

            popup.Delegate = new NestedViewDelegate();
            var tableEntities = provider(popup, new BGEntityViewContext(contextMode, null, popup.Delegate));
            popup.Delegate.Delegate = tableEntities;
            tableEntities.ViewportSizeProvider = () => regular
                ? new Vector2(popup.position.width, popup.position.height - BGEditorUtility.MinRowHeight * 3)
                : new Vector2(nestedTablePopupSize.x, nestedTablePopupSize.y - BGEditorUtility.MinRowHeight * 3);

            //switch windows mode
            tableEntities.OnHeaderDrawAction = () =>
            {
                GUILayout.FlexibleSpace();
                if (BGEditorUtility.Button(regular ? "Switch to dropdown" : "Switch to regular"))
                {
                    BGEditorPrefs.NestedPopupInRegularWindow = !regular;
                    popup.Close();
                    ShowPopup(title, contextMode, provider);
                }
            };
            if (regular) popup.Show();
            else popup.ShowAsDropDown(new Rect(GUIUtility.GUIToScreenPoint(Event.current.mousePosition), new Vector2(2, 2)), nestedTablePopupSize);
        }

        public override string SettingsToString(BGField field)
        {
            var typed = ((BGFieldNested)field);
            return "Nested: " + typed.NestedMeta.Name + " OrderIsIgnored: " + typed.IsReversedListOrderIgnored;
        }

        public override AddHandler GetAddHandler() => new AddHandlerNested();

        internal static string GetButtonText(List<BGEntity> value)
        {
            if (BGUtil.IsEmpty(value)) return "No value";
            string text;
            var meta = value[0].Meta;
            var nameField = BGFieldManagerRelationA.GetNameField(meta);
            if (!meta.EmptyName || !(nameField is BGFieldEntityName)) text = BGEditorUtility.GetButtonText(value, e => nameField[e.Index]);
            else
            {
                //try to get a string field or single relation
                BGField<string> stringField = null;
                BGFieldContract<BGEntity> relationField = null;
                for (var i = 0; i < meta.CountFields; i++)
                {
                    var nestedField = meta.GetField(i);
                    if (nestedField is BGFieldEntityName) continue;
                    if (nestedField.ValueType == typeof(string))
                    {
                        stringField = (BGField<string>)nestedField;
                        break;
                    }

                    if (nestedField is BGFieldRelationSingleContract rel && !BGMetaNested.IsNestedRelation(rel))
                    {
                        relationField = rel;
                        break;
                    }

                    if (nestedField is BGFieldManyRelationsSingleContract rel2)
                    {
                        relationField = rel2;
                        break;
                    }
                }

                if (stringField != null) text = BGEditorUtility.GetButtonText(value, e => stringField[e.Index]);
                else if (relationField != null)
                {
                    text = BGEditorUtility.GetButtonText(value, e =>
                    {
                        var related = relationField[e.Index];
                        if (related == null) return "(no name)";
                        var relatedName = related.Name;
                        return string.IsNullOrEmpty(relatedName) ? "(no name)" : relatedName;
                    });
                }
                else text = BGEditorUtility.GetButtonText(value, e => nameField[e.Index]);
            }

            return text;
        }

        public override Action<BGField> GetEditSettings()
        {
            return field =>
            {
                var typed = (BGFieldNestedContract)field;
                BGPopup.Popup("Edit settings", 400, 80, popup =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        typed.IsReversedListOrderIgnored = GUILayout.Toggle(typed.IsReversedListOrderIgnored,
                            new GUIContent("The order of entities is not defined", 
                                "Enable this toggle if the order of entities is not important when retrieving the list of nested entities. " +
                                "This option is faster and consumes less memory, however, the order of entities will be undefined, and they may appear in any arrangement."),
                             BGStyle.Editor_toggle);
                    });
                });
            };
        }

        private class NestedViewDelegate : BGViewWithDelegate
        {
            public override void Gui()
            {
                if (Delegate is BGTableEntities table && table.Meta.IsDeleted)
                {
                    BGEditorUtility.HelpBox("Please reopen this window, because the context was lost", MessageType.Error);
                    return;
                }

                base.Gui();
            }
        }

        protected class AddHandlerNested : AddHandler
        {
            private bool reverseListOrdered;

            public override void OnGui(BGMetaEntity meta, Type fieldType) =>
                reverseListOrdered = GUILayout.Toggle(reverseListOrdered, 
                    new GUIContent("The order of entities is not defined", 
                        "Enable this toggle if the order of entities is not important when retrieving the list of nested entities. " +
                        "This option is faster and consumes less memory, however, the order of entities will be undefined, and they may appear in any arrangement."),
                    BGStyle.Editor_toggle);

            public override void AddField(BGMetaEntity meta, string name, Type fieldType)
            {
                var error = BGPaneMeta.CheckMetaNameCaseInsensitive(name);
                if (error != null) throw new Exception(error);
                Add(meta, name);
            }

            protected virtual void Add(BGMetaEntity meta, string name)
            {
                new BGFieldNested(meta, name)
                {
                    IsReversedListOrderIgnored = reverseListOrdered
                };
            }
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        private class NestedPopupWindow : EditorWindow
        {
            public NestedViewDelegate Delegate;

            private void OnGUI()
            {
                try
                {
                    BGEditorUtility.UniformStyle(() => Delegate.Gui());
                }
                catch (ExitGUIException)
                {
                    Repaint();
                    throw;
                }
            }
        }
    }
}