/*
<copyright file="BGFieldManagerManyRelationsMultiple.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerManyRelationsMultiple : BGFieldManagerManyRelationsA
    {
        private const int Spacer = 18;
        private readonly List<BGEntity> candidates = new List<BGEntity>();

        private const int LeftSectionWidth = 320;
//        private const int RightSectionWidth = 280;

        public override string SettingsToString(BGField field)
        {
            var manyTablesRelationSingle = (BGFieldManyRelationsMultiple)field;
            var metas = manyTablesRelationSingle.RelatedMetas;
            var relatedNames = "";
            for (var i = 0; i < metas.Count; i++)
            {
                var meta = metas[i];
                if (i != 0) relatedNames += ", ";
                relatedNames += meta.Name;
            }

            return "Related: " + relatedNames + " allowDuplicates: " + manyTablesRelationSingle.AllowDuplicates
                   + " ReverseListOrderIsIgnored: " + manyTablesRelationSingle.IsReversedListOrderIgnored;
        }

        protected override void EditSettingsGui(BGManyTablesRelationI relation)
        {
            var typed = (BGFieldManyRelationsMultiple)relation;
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
        }

        public override BGField NewField(BGMetaEntity meta, string name, BGMetaEntity related)
        {
            return new BGFieldManyRelationsMultiple(meta, name, new List<BGMetaEntity>() { related });
        }

        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var relation = (BGFieldManyRelationsMultiple)field;
            var relatedList = relation[entity.Index];
            var hasValue = !BGUtil.IsEmpty(relatedList);
            if (!BGFieldManagerWithButtonA.GetTextFromTextProvider(ButtonTextProvider, field, entity, out var message))
                message = BGEditorUtility.GetButtonText(relatedList, BGEditorUtility.GetEntityName);
            if (!GUILayout.Button(new GUIContent(message, message), BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, hasValue), fieldContext.Options)) return;

            context.SetLastEditRequestEntityId(entity.Id, field.Id);
            BGEditorUtility.ResetKeyboardControl();

            //need to show editor

            //included
            var table = new BGRelatedEntitiesTable(() => relation[entity.Index], list =>
            {
                relation[entity.Index] = list;
                context.SetLastUpdatedFieldId(relation.Id);
            }, () => LeftSectionWidth - Spacer, context)
            {
                IncludeMetaName = true
            };

            //not included

            Open(field, entity);

            RelationSplitPane splitPane = null;
            BGMetaEntity meta = null;
            BGMetaEntity chooserMeta = null;
            BGScrollView.DefaultScrollView scrollPane = null;
            var tree = new BGTreeViewMeta(new BGTreeViewMeta.TreeConfig
            {
                metaFilter = m => relation.RelatedMetas.Contains(m)
            })
            {
                OnSelect = m =>
                {
                    meta = (BGMetaEntity)m;
                    GUIUtility.ExitGUI();
                },
                UseScrollView = true
            };
            var window = BGPopup2.GetPopup("Select values for [" + entity.Name + "." + relation.Name + "]", popup =>
            {
                if (splitPane == null)
                {
                    table.OnClear = () =>
                    {
                        relation.ClearValue(entity.Index);
                        context.SetLastUpdatedFieldId(field.Id);
                        popup.Close();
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

                    splitPane = new RelationSplitPane(new BGView.DefaultView(() =>
                    {
                        BGEditorUtility.Horizontal(() => BGEditorUtility.Vertical(table.Gui));
                    }), new BGView.DefaultView(() =>
                    {
                        if (meta == null) tree.Gui();
                        else
                        {
                            if (chooserMeta == null || !Equals(chooserMeta, meta))
                            {
                                chooserMeta = meta;
                                var manager = BGMetaManagerA.GetManager(meta.GetType());
                                var chooser = manager.GetEntityChoser(meta);
                                chooser.ClearValueDisabled = true;
                                chooser.Filter = e =>
                                {
                                    if (relation.AllowDuplicates) return true;
                                    var includedEntities = relation[entity.Index];
                                    return includedEntities == null || !includedEntities.Contains(e);
                                };
                                chooser.OnSelect = e =>
                                {
                                    if (e == null) return;
                                    if (BGEntityNavigation.OnNavigationButtonPressed(e, BGEntityNavigation.EffectOrigin.Inspector))
                                    {
                                        popup.Close();
                                        return;
                                    }

                                    var oldValue = relation[entity.Index] ?? new List<BGEntity>();
                                    oldValue.Add(e);
                                    relation[entity.Index] = oldValue;
                                    chooser.Selected = null;
                                    context.SetLastUpdatedFieldId(field.Id);
                                    GUIUtility.ExitGUI();
                                };
                                scrollPane = new BGScrollView.DefaultScrollView(chooser.Gui, false, false);
                            }

                            BGEditorUtility.Vertical(() =>
                            {
                                if (GUILayout.Button("<< Back to meta selection", BGStyle.Button))
                                {
                                    meta = null;
                                    tree.Selected = null;
                                }

                                scrollPane.Gui();
                            });
                        }
                    }));
                    table.getWidth = () => (int)splitPane.GetLeftWidth() - Spacer;
                }

                splitPane.Gui();
            }, null, w => BGEditorUtility.SaveWindowPosition(w, BGEditorPrefs.WindowPositionRelationMultipleKey));
            BGEditorUtility.ShowWindowWithPosition(window, BGEditorPrefs.WindowPositionRelationMultipleKey, BGSettingsEditor.Model.MRWidthProp, BGSettingsEditor.Model.MRHeightProp);
        }


        public override AddHandler GetAddHandler() => new AddHandlerRelationMultiple(this);

        private class AddHandlerRelationMultiple : AddHandlerRelation
        {
            private bool allowDuplicates;

            public AddHandlerRelationMultiple(BGFieldManagerManyRelationsA manager) : base(manager)
            {
            }

            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                base.OnGui(meta, fieldType);
                allowDuplicates = GUILayout.Toggle(allowDuplicates, "Allow duplicates", BGStyle.Editor_toggle);
            }

            public override void AddField(BGMetaEntity meta, string name, Type fieldType)
            {
                var related = GetRelated();
                var newField = (BGFieldManyRelationsMultiple)manager.NewField(meta, name, related);
                newField.AllowDuplicates = allowDuplicates;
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