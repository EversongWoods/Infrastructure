/*
<copyright file="BGFieldManagerManyRelationsA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGFieldManagerManyRelationsA : BGFieldManagerA, BGFieldManagerA.PopupEditorI, BGFieldManagerWithButtonI
    {
        private static List<BGMetaEntity> SortedMetas
        {
            get
            {
                var result = BGRepo.I.FindMetas();
                result = result.OrderBy(meta => meta.Name).ToList();
                return result;
            }
        }
        public BGButtonTextProviderI ButtonTextProvider { protected get; set; }
        public override bool CanReceiveKeyboardFocus => false;

        public event Action<object, BGField, BGEntity> OnOpen;

        public void Open(BGField field, BGEntity entity) => OnOpen?.Invoke(this, field, entity);

        public override AddHandler GetAddHandler() => new AddHandlerRelation(this);

        public override Action<BGField> GetEditSettings()
        {
            return field =>
            {
                var typed = (BGManyTablesRelationI)field;
                var table = new IncludedMetaTable(typed);
                BGPopup.Popup("Edit relation settings", 300, 460, popup =>
                {
                    if (table.onSelect == null) table.onSelect = popup.Close;
                    EditSettingsGui(typed);
                    typed.IsReversedListOrderIgnored = GUILayout.Toggle(typed.IsReversedListOrderIgnored, 
                        new GUIContent("The order of entities in reverse list is not defined", 
                            "Enable this toggle if the order of entities is not important when traversing relationships in reverse. " +
                            "This option is faster and uses less memory, but note that the order of entities will be undefined, they may appear in any arrangement."),
                        BGStyle.Editor_toggle);

                    table.Gui();
                });
            };
        }

        protected virtual void EditSettingsGui(BGManyTablesRelationI typed)
        {
        }

        public abstract BGField NewField(BGMetaEntity owner, string name, BGMetaEntity related);

        protected class AddHandlerRelation : AddHandler
        {
            private int relatedIndex;
            protected readonly BGFieldManagerManyRelationsA manager;

            public AddHandlerRelation(BGFieldManagerManyRelationsA manager)
            {
                this.manager = manager;
            }

            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                relatedIndex = EditorGUILayout.Popup("Related", relatedIndex, SortedMetas.ConvertAll(m => m.Name).ToArray(), BGStyle.Editor_MiniPopup);
                GUILayout.Label("We recommend to use a view and view relational fields instead", BGStyle.Attention);
            }

            public override void AddField(BGMetaEntity meta, string name, Type fieldType)
            {
                var related = GetRelated();
                manager.NewField(meta, name, related);
            }

            protected BGMetaEntity GetRelated()
            {
                var allTypes = SortedMetas;
                if (allTypes.Count == 0) throw new BGException("Related meta is a required field!");
                var related = allTypes[relatedIndex];
                return related;
            }
        }

        private class IncludedMetaTable : BGTableView<BGMetaEntity>
        {
            public Action onSelect;
            private float nameWidth = 200;
            private readonly BGManyTablesRelationI relation;
            private readonly HashSet<BGMetaEntity> included;

            public IncludedMetaTable(BGManyTablesRelationI relation) : base("Included metas", () => SortedMetas)
            {
                this.relation = relation;
                included = new HashSet<BGMetaEntity>(relation.RelatedMetas);

                UseScrollView = true;
                Add(new ColumnString("Name", meta => meta.Name)
                {
                    GetWidth = () => nameWidth,
                    SetWidth = f => nameWidth = f
                });

                Add(new ColumnBool("Related?", meta => included.Contains(meta), (meta, newValue) =>
                {
                    if (newValue) included.Add(meta);
                    else included.Remove(meta);
                })
                {
                    IsServiceColumn = true,
                    GetWidth = () => 60
                });
            }

            protected override void OnHeaderDraw()
            {
                var relatedMetas = relation.RelatedMetas.Distinct().ToArray();
                bool button;
                var noChanges = relatedMetas.All(included.Contains) && relatedMetas.Length == included.Count;
                using (BGUsingEditor.DisableGUI(noChanges))
                {
                    button = GUILayout.Button("Apply changes!", noChanges ? BGStyle.Button : BGStyle.ButtonError, GUILayout.Width(100), GUILayout.Height(18));
                }

                if (!button) return;

                if (BGEditorUtility.ShowInfo(included.Count == 0, "Can not remove all the metas! Leave at least one meta as related one")) return;

                var toAdd = included.Except(relatedMetas).ToArray();
                var toRemove = relatedMetas.Except(included).ToArray();
                if (toRemove.Length > 0 &&
                    !BGEditorUtility.Confirm($"You removed some metas from related list- all the references from the rows to these metas will be removed! Are you sure?")) return;

                foreach (var metaEntity in toRemove) relation.RemoveRelatedMeta(metaEntity);
                foreach (var metaEntity in toAdd) relation.AddRelatedMeta(metaEntity);

                onSelect?.Invoke();
            }
        }
    }
}