/*
<copyright file="BGFieldManagerRelationMultiple.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerRelationMultiple : BGFieldManagerRelationA
    {
        private const int Spacer = 18;
        private readonly List<BGEntity> candidates = new List<BGEntity>();

        private const int LeftSectionWidth = 320;
//        private const int RightSectionWidth = 280;

        public override string SettingsToString(BGField field)
        {
            var relationMultiple = (BGFieldRelationMultipleContract)field;
            return "Related: " + relationMultiple.To.Name + " Duplicates:" + relationMultiple.AllowDuplicates+ " ReverseListOrderIsIgnored: " + relationMultiple.IsReversedListOrderIgnored;
        }

        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var relation = (BGFieldRelationMultipleContract)field;
            var relatedList = relation[entity.Index];
            var hasValue = !BGUtil.IsEmpty(relatedList);
            // var nameField = GetNameField(relation.To);
            if (!BGFieldManagerWithButtonA.GetTextFromTextProvider(ButtonTextProvider, field, entity, out var text)) 
                text = BGEditorUtility.GetButtonText(relatedList, BGEditorUtility.GetEntityName);

            if (!GUILayout.Button(new GUIContent(text, text), BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, hasValue), fieldContext.Options)) return;

            context.SetLastEditRequestEntityId(entity.Id, field.Id);
            BGEditorUtility.ResetKeyboardControl();

            //need to show editor

            //included
            var table = new BGRelatedEntitiesTable(() => relation[entity.Index], list =>
            {
                relation[entity.Index] = list;
                context.SetLastUpdatedFieldId(relation.Id);
            }, () => LeftSectionWidth - Spacer, context);

            //not included
            var manager = BGMetaManagerA.GetManager(relation.To.GetType());
            var chooser = manager.GetEntityChoser(relation.To);
            chooser.ClearValueDisabled = true;
            chooser.Filter = e =>
            {
                if (relation.AllowDuplicates) return true;
                var includedEntities = relation[entity.Index];
                return includedEntities == null || !includedEntities.Contains(e);
            };
            var scrollPane = new BGScrollView.DefaultScrollView(chooser.Gui, false, false);

            RelationSplitPane splitPane = null;

            Open(field, entity);
            var window = BGPopup2.GetPopup("Select values for [" + entity.Name + "." + relation.Name + "]", popup =>
            {
                //init
                if (splitPane == null)
                {
                    table.OnClear = () =>
                    {
                        relation.ClearValue(entity.Index);
                        context.SetLastUpdatedFieldId(field.Id);
                        popup.Close();
                    };
                    splitPane = new RelationSplitPane(new BGView.DefaultView(() =>
                    {
                        BGEditorUtility.Horizontal(() => BGEditorUtility.Vertical(table.Gui));
                    }), new BGView.DefaultView(() =>
                    {
                        BGEditorUtility.Vertical(scrollPane.Gui);
                    }));
                    table.getWidth = () => (int)splitPane.GetLeftWidth() - Spacer;


                    chooser.OnSelect = e =>
                    {
                        if (e == null) return;
                        if (BGEntityNavigation.OnNavigationButtonPressed(e, BGEntityNavigation.EffectOrigin.Inspector))
                        {
                            popup.Close();
                            return;
                        }

                        var oldValue = relation[entity.Index];
                        if (oldValue == null) oldValue = new List<BGEntity>();
                        oldValue.Add(e);
                        relation[entity.Index] = oldValue;
                        chooser.Selected = null;
                        context.SetLastUpdatedFieldId(field.Id);
                        GUIUtility.ExitGUI();
                    };
                    table.RightClickInterceptor = e =>
                    {
                        if (BGEntityNavigation.OnNavigationButtonPressed(e, BGEntityNavigation.EffectOrigin.Inspector))
                        {
                            popup.Close();
                            return true;
                        }

                        return false;
                    };
                }


                splitPane.Gui();
            }, null, w => BGEditorUtility.SaveWindowPosition(w, BGEditorPrefs.WindowPositionRelationMultipleKey));
            BGEditorUtility.ShowWindowWithPosition(window, BGEditorPrefs.WindowPositionRelationMultipleKey, BGSettingsEditor.Model.MRWidthProp, BGSettingsEditor.Model.MRHeightProp);
        }

        public override Action<BGField> GetEditSettings()
        {
            return field =>
            {
                var typed = (BGFieldRelationMultipleContract)field;
                BGPopup.Popup("Edit relation settings", 500, 200, popup =>
                {
                    typed.IsReversedListOrderIgnored = GUILayout.Toggle(typed.IsReversedListOrderIgnored, 
                        new GUIContent("The order of entities in reverse list is not defined", 
                            "Enable this toggle if the order of entities is not important when traversing relationships in reverse. " +
                            "This option is faster and uses less memory, but note that the order of entities will be undefined, they may appear in any arrangement."),
                        BGStyle.Editor_toggle);
                    var newValue = GUILayout.Toggle(typed.AllowDuplicates, "Allow duplicates", BGStyle.Editor_toggle);
                    if (newValue != typed.AllowDuplicates)
                    {
                        if (newValue) typed.AllowDuplicates = true;
                        else
                            BGEditorUtility.Confirm("All duplicates will be removed! Are you sure?", () =>
                            {
                                typed.AllowDuplicates = false;
                            });
                    }
                });
            };
        }

        public override AddHandler GetAddHandler() => new AddHandlerRelationMultiple(this);

        public override BGField NewField(BGMetaEntity meta, string name, BGMetaEntity related) => new BGFieldRelationMultiple(meta, name, related);

        private class AddHandlerRelationMultiple : AddHandlerRelation
        {
            private bool allowDuplicates;

            public AddHandlerRelationMultiple(BGFieldManagerRelationA manager) : base(manager)
            {
            }

            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                base.OnGui(meta, fieldType);
                allowDuplicates = GUILayout.Toggle(allowDuplicates, "Allow duplicates", BGStyle.Editor_toggle);
            }

            public override void AddField(BGMetaEntity meta, string name, Type fieldType)
            {
                if (related == null || related.IsDeleted) throw new BGException("Related meta is a required parameter!");
                var newField = (BGFieldRelationMultipleContract)manager.NewField(meta, name, related);
                newField.AllowDuplicates = allowDuplicates;
                newField.IsReversedListOrderIgnored = reverseListOrderIgnored;
            }
        }

        public class RelationSplitPane : BGSplitPane<BGView.DefaultView, BGView.DefaultView>
        {
            public RelationSplitPane(DefaultView leftView, DefaultView rightView) : base(leftView, rightView)
            {
                SetLeftWidth(LeftSectionWidth);
                HeightGetter = () => BGSettingsEditor.Model.MRHeightProp;
            }
        }
    }
}