/*
<copyright file="BGMetaToolNestedToRow.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaToolConvertNestedToRow : BGMetaToolConvertA
    {
        private RelationStrategy relationStrategy = RelationStrategy.Keep;
        private BGId ownerRelationId;
        private BGId metaId;

        public override string Name => "Convert meta from 'Nested' to 'Row'";
        protected override string Description => "This tool converts NESTED table to a regular ROW table";
        protected override Vector2 Size => new Vector2(400, 120);

        public override bool Comply(BGMetaEntity meta) => !meta.System && string.IsNullOrEmpty(meta.Addon) && meta is BGMetaNestedContract;


        protected override void Gui(BGMetaEntity meta)
        {
            BGEditorUtility.Label("Current meta: " + meta.Name);
            relationStrategy = (RelationStrategy)EditorGUILayout.EnumPopup(new GUIContent("Keep relation?",
                    $"This setting defines, how to deal with the relation, which is used for " +
                    $"referencing parent meta ({((BGMetaNestedContract)meta).OwnerRelation.Name}). You can delete it or keep is as a regular singleRelation"),
                relationStrategy, BGStyle.Editor_MiniPopup);
        }

        protected override void BeforeCopying(BGMetaEntity rootMeta)
        {
            ownerRelationId = ((BGMetaNestedContract)rootMeta).OwnerRelation.Id;
            metaId = rootMeta.Id;
        }

        protected override BGRepo CopyToTemp(BGMetaEntity rootMeta)
        {
            var ownerMeta = ((BGMetaNestedContract)rootMeta).Owner;
            var ownerNestedField = ownerMeta.FindField(field => field is BGFieldNested nested && nested.NestedMeta.Equals(rootMeta));
            
            var tempRepo = new BGRepo();
            var tempMeta = BGMetaEntity.Create(tempRepo, typeof(BGMetaRow).FullName, rootMeta.Id, rootMeta.Name,
                new ArraySegment<byte>(Array.Empty<byte>(), 0, 0), false, null, rootMeta.UniqueName, rootMeta.Singleton, rootMeta.EmptyName);
            rootMeta.CloneTo(new BGCloneContextMeta(tempRepo, null, null, true, null)
            {
                TargetMeta = tempMeta
            });
            Iterate(rootMeta, false, nested => nested.CloneTo(tempRepo, null, null, true));

            //======================== delete
            ownerNestedField.Delete();
            return tempRepo;
        }

        protected override void AfterRestoration(BGRepo repo)
        {
            //owner relation
            var targetMeta = repo.GetMeta(metaId);
            var ownerRel = targetMeta.GetField(ownerRelationId);
            ownerRel.System = false;
            if (relationStrategy == RelationStrategy.Remove) ownerRel.Delete();
        }

        private enum RelationStrategy
        {
            Keep,
            Remove,
        }
    }
}