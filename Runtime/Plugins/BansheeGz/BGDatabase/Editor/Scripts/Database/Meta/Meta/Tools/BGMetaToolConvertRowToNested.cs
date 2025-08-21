/*
<copyright file="BGMetaToolConvertRowToNested.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaToolConvertRowToNested : BGMetaToolConvertA
    {
        private BGId metaId;

        public override string Name => "Convert meta from 'Row' to 'Nested'";
        protected override string Description => "This tool converts ROW table to a NESTED table";
        protected override Vector2 Size => new Vector2(400, 160);

        public override bool Comply(BGMetaEntity meta) => !meta.System && string.IsNullOrEmpty(meta.Addon) && meta is BGMetaRowContract;
        // public override bool Comply(BGMetaEntity meta) => false;

        private BGFieldRelationSingleContract relation;
        private string nestedFieldName;
        private BGFieldNested tempNestedField;
        private BGMetaEntity ownerMeta;
        private BGId relationId;

        protected override void Gui(BGMetaEntity meta)
        {
            BGEditorUtility.Label("Current meta: " + meta.Name);
            BGEditorUtility.Label("New owner meta: " + (relation == null ? "[not specified, no relation]" : relation.To.Name));
            var relations = meta.FindFields(null,
                field => !field.System && string.IsNullOrEmpty(field.Addon) && field is BGFieldRelationSingleContract rel && !rel.To.Equals(meta)
                && !rel.To.System && string.IsNullOrEmpty(rel.To.Addon)
                && (!(rel.To is BGMetaNestedContract relNested) || GetTopOwner(relNested) != meta)
            );
            if (relations.Count == 0)
            {
                BGEditorUtility.HelpBox("This meta does not have relationSingle field, pointing to a valid possible owner table. " +
                                        "This tool requires such field to determine new owner table", MessageType.Error);
            }
            else
            {
                var relationIndex = 0;
                if (relation != null)
                {
                    var index = relations.FindIndex(field => field.Equals(relation));
                    if (index >= 0) relationIndex = index;
                }
                else relation = (BGFieldRelationSingleContract)relations[0];

                var newIndex = EditorGUILayout.Popup(
                    new GUIContent("Relation", "Single relation will be used to determine owner(parent) rows. All rows values should be set for this field"),
                    relationIndex, relations.ConvertAll(f => new GUIContent(f.Name)).ToArray(), BGStyle.Editor_MiniPopup);
                if (newIndex != relationIndex) relation = (BGFieldRelationSingleContract)relations[newIndex];
                BGEditorUtility.TextField(new GUIContent("Nested field name", "Nested field is a new field, belonging to the owner table"), nestedFieldName, s => nestedFieldName = s);
            }
        }

        private BGMetaEntity GetTopOwner(BGMetaNestedContract nested)
        {
            BGMetaEntity current = (BGMetaEntity)nested;
            const int max = 10000;
            var i = 0;
            while (current is BGMetaNestedContract n && ++i<max) current = n.Owner;
            if (i == max) throw new Exception($"Max recursion level {max} is reached");
            return current;
        }

        protected override void BeforeCopying(BGMetaEntity rootMeta)
        {
            if (relation == null) throw new Exception("relationSingle field is not specified");
            if (string.IsNullOrEmpty(nestedFieldName)) throw new Exception("Nested field name is not specified");
            var error = BGMetaObject.CheckName(nestedFieldName);
            if (error != null) throw new Exception($"{nestedFieldName} is not a valid field name. error={error}");
            if (relation.To.HasField(nestedFieldName)) throw new Exception($"Meta {relation.To.Name} already has field with name {nestedFieldName}");
            relation.Meta.ForEachEntity(entity =>
            {
                if (relation[entity.Index] == null)
                    throw new Exception($"Entity # {entity.Index} does not have a value for {relation.Name} relation. All entities should have a value for this relation");
            });

            metaId = rootMeta.Id;
            relationId = relation.Id;
        }

        protected override BGRepo CopyToTemp(BGMetaEntity rootMeta)
        {
            ownerMeta = relation.To;

            var tempRepo = new BGRepo();

            var tempMeta = BGMetaEntity.Create(tempRepo, typeof(BGMetaRow).FullName, ownerMeta.Id, ownerMeta.Name,
                new ArraySegment<byte>(Array.Empty<byte>(), 0, 0), false, null, false, false, false);
            var nestedMeta = BGMetaEntity.Create(tempRepo, typeof(BGMetaNested).FullName, metaId, rootMeta.Name,
                JsonUtility.ToJson(new MetaJsonConfig { OwnerRelationId = relation.Id.ToString() }), false, null, rootMeta.UniqueName, rootMeta.Singleton, rootMeta.EmptyName);

            var tempNestedField = BGField.Create(tempMeta, typeof(BGFieldNested).FullName, BGId.NewId, nestedFieldName,
                JsonUtility.ToJson(new FieldJsonConfig { NestedMetaId = metaId.ToString(), OwnerRelationId = relation.Id.ToString() }), false, null, null, false
            );

            rootMeta.CloneTo(new BGCloneContextMeta(tempRepo, null, null, true, null)
            {
                TargetMeta = nestedMeta,
                CustomConfig = nestedMeta.ConfigToBytes()
            });
            Iterate(rootMeta, false, meta =>
            {
                var nested = (BGMetaNestedContract)meta;
                var clone = BGMetaEntity.Create(tempRepo, typeof(BGMetaNested).FullName, nested.Id, nested.Name,
                    JsonUtility.ToJson(new MetaJsonConfig { OwnerRelationId = nested.OwnerRelation.Id.ToString() }), false, null, nested.UniqueName, nested.Singleton, nested.EmptyName);

                // nested.CloneTo(tempRepo, null, null, true);
                nested.CloneTo(new BGCloneContextMeta(tempRepo, null, null, true, null)
                {
                    TargetMeta = clone,
                    CustomConfig = clone.ConfigToBytes()
                });
            });

            //======================== delete
            rootMeta.Delete();

            //clone new field
            tempNestedField.CloneTo(ownerMeta, false);

            return tempRepo;
        }

        protected override bool RestorationMetaFilter(BGMetaEntity meta) => meta.Id != ownerMeta.Id;

        protected override void AfterRestoration(BGRepo repo) => repo.GetMeta(metaId).GetField(relationId).System = true;

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        private struct FieldJsonConfig
        {
            public string NestedMetaId;
            public string OwnerRelationId;
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        private struct MetaJsonConfig
        {
            public string OwnerRelationId;
        }
    }
}