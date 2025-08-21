/*
<copyright file="BGMetaToolConvertA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMetaToolConvertA : BGMetaToolPopupA
    {
        protected abstract string Description { get; }

        protected override void Gui(BGPopup popup, BGMetaEntity meta)
        {
            BGEditorUtility.CatchException(() =>
            {
                BGEditorUtility.UniformStyle(() =>
                {
                    BGEditorUtility.HelpBox(Description, MessageType.Info);

                    Gui(meta);
                    
                    BGEditorUtility.Horizontal(() =>
                    {
                        GUILayout.FlexibleSpace();
                        if (!BGEditorUtility.Button("Run")) return;
                        Run(meta);
                        popup.Close();
                    });
                    GUILayout.FlexibleSpace();
                });
            }, popup.Close);
        }

        protected abstract void Gui(BGMetaEntity popup);

        //template method
        private void Run(BGMetaEntity rootMeta)
        {
            var repo = rootMeta.Repo;
            BeforeCopying(rootMeta);
            
            //======================== check
            Iterate(rootMeta, true, meta =>
            {
                meta.ForEachField(field =>
                {
                    if (BGLocalizationEditorUglyHacks.IsLocalizedField(field)) throw new Exception($"Localized fields are not supported! field={field.FullName}");
                });
            });

            //======================== backup data
            //views
            var views = new List<ViewBackup>();
            repo.ForEachView(view =>
            {
                if (!view.Metas.Contains(rootMeta)) return;
                views.Add(new ViewBackup(view));
            });

            //inbound relations
            var metaId2FieldIds = new Dictionary<BGId, List<BGId>>();
            var id2InboundRelation = new Dictionary<BGId, RelationBackup>();
            Iterate(rootMeta, true, meta =>
            {
                var inRelations = meta.RelationsInbound;
                foreach (var inRelation in inRelations)
                {
                    var relationField = (BGField)inRelation;
                    if (relationField is BGFieldNested) continue;
                    if (!metaId2FieldIds.ContainsKey(relationField.MetaId))
                    {
                        var fieldsIds = new List<BGId>(relationField.Meta.CountFields);
                        relationField.Meta.ForEachField(f => fieldsIds.Add(f.Id));
                        metaId2FieldIds.Add(relationField.MetaId, fieldsIds);
                    }

                    if (id2InboundRelation.ContainsKey(relationField.Id)) continue;
                    id2InboundRelation.Add(relationField.Id, new RelationBackup(relationField));
                }
            });

            //meta order
            var metaIds = new List<BGId>();
            repo.ForEachMeta(meta => metaIds.Add(meta.Id));

            //======================== copy
            var tempRepo = CopyToTemp(rootMeta);

            
            //======================== restore data
            tempRepo.ForEachMeta(tMeta => tMeta.CloneTo(repo, null, null, true), RestorationMetaFilter);


            //views
            foreach (var view in views) view.Complete();

            //inbound relations
            foreach (var relationManager in id2InboundRelation) relationManager.Value.Complete();

            AfterRestoration(repo);

            //reorder fields
            foreach (var pair in metaId2FieldIds)
            {
                var meta = repo.GetMeta(pair.Key);
                var fieldsIds = pair.Value;
                var currentIndex = 0;
                for (var i = 0; i < fieldsIds.Count; i++)
                {
                    var fieldId = fieldsIds[i];
                    var field = meta.GetField(fieldId, false);
                    if (field == null) continue;
                    if (field.Index > currentIndex) meta.SwapFields(field.Index, currentIndex);
                    currentIndex++;
                }
            }

            //reorder metas
            for (var i = 0; i < metaIds.Count; i++)
            {
                var mId = metaIds[i];
                var meta = repo.GetMeta(mId);
                if (meta.Index > i) repo.SwapMetas(meta.Index, i);
            }
        }

        protected virtual bool RestorationMetaFilter(BGMetaEntity obj) => true;

        protected abstract void BeforeCopying(BGMetaEntity rootMeta);

        protected abstract void AfterRestoration(BGRepo repo);
        protected abstract BGRepo CopyToTemp(BGMetaEntity rootMeta);

        protected static void Iterate(BGMetaEntity rootMeta, bool includeRoot, Action<BGMetaEntity> action)
        {
            if (includeRoot) action(rootMeta);
            rootMeta.ForEachField(field =>
            {
                var nestedMeta = ((BGFieldNestedContract)field).NestedMeta;
                action(nestedMeta);
                Iterate(nestedMeta, false, action);
            }, field => field is BGFieldNestedContract);
        }

        private static ArraySegment<byte> ArrayToSegment(byte[] array) => array == null ? new ArraySegment<byte>(Array.Empty<byte>(), 0, 0) : new ArraySegment<byte>(array);

        private class ViewBackup
        {
            private readonly BGMetaView view;
            private readonly BGId[] included;

            public ViewBackup(BGMetaView view)
            {
                this.view = view;
                included = view.Mappings.IncludedMetas;
            }

            public void Complete()
            {
                foreach (var id in included) view.Mappings.Add(id);
            }
        }

        private class RelationBackup
        {
            private readonly BGRepo repo;
            private readonly BGId metaId;
            private readonly BGId fieldId;
            private readonly string fieldName;
            private readonly string defaultValue;
            private readonly bool required;
            private readonly string fieldType;
            private readonly byte[] config;
            private readonly List<byte[]> values;

            public RelationBackup(BGField relation)
            {
                repo = relation.Repo;
                metaId = relation.MetaId;
                fieldId = relation.Id;
                fieldName = relation.Name;
                defaultValue = relation.DefaultValue;
                required = relation.Required;
                fieldType = BGReplacementUtils.GetFieldType(relation).FullName;
                config = relation.ConfigToBytes();
                values = new List<byte[]>(relation.Meta.CountEntities);
                foreach (var entity in relation.Meta) values.Add(relation.ToBytes(entity.Index));
            }

            public void Complete()
            {
                var meta = repo.GetMeta(metaId);
                if (meta == null) throw new Exception($"Unexpected error: meta with id={metaId} not found!");

                var field = meta.GetField(fieldId, false);
                if (field == null) field = BGField.Create(meta, fieldType, fieldId, fieldName, ArrayToSegment(config), false, null, defaultValue, required);
                else field.ConfigFromBytes(ArrayToSegment(config));

                field.Meta.ForEachEntity(entity => field.FromBytes(entity.Index, ArrayToSegment(values[entity.Index])));
            }
        }
    }
}