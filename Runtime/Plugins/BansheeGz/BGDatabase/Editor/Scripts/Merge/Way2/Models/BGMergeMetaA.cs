/*
<copyright file="BGMergeMetaA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMergeMetaA : BGMergeModelA
    {
        private readonly BGMetaEntity meta;

        public BGMetaEntity Meta => meta;

        public override SourceEnum Source => SourceEnum.Meta;

        public override string SourceName => meta.Name;

        public override string SourceId => Meta.Id.ToString();
        public override int Order => 10;

        protected BGMergeMetaA(BGRepo repo, BGRepo repo2, BGMetaEntity meta) : base(repo, repo2)
        {
            this.meta = meta;
        }

        public static void Check(BGMetaObject metaObject, string name)
        {
            if (metaObject.System) throw new BGException("Can not add/remove system " + name);
            if (!string.IsNullOrEmpty(metaObject.Addon)) throw new BGException("This " + name + " belongs to addon $. Remove addon to remove this " + name, metaObject.Addon);
        }


        public static void CloneMeta(BGRepo repo, BGMetaEntity metaEntity, Predicate<BGField> fieldFilter = null, Action<BGField> onAfterFieldCreate = null)
        {
            var excludeIds = new HashSet<BGId>();
            var nestedFields = new List<BGFieldNested>();

            metaEntity.ForEachField(field =>
            {
                switch (field)
                {
                    case BGRelationI rel:
                    {
                        var relatedMeta = rel.RelatedMeta;
                        if (rel is BGFieldNested nested)
                        {
                            excludeIds.Add(field.Id);
                            nestedFields.Add(nested);
                        }
                        else if (relatedMeta == null || !repo.HasMeta(relatedMeta.Id)) excludeIds.Add(field.Id);

                        break;
                    }
                    case BGManyTablesRelationI manyRel:
                    {
                        var relatedMetas = manyRel.RelatedMetas;
                        foreach (var relatedMeta in relatedMetas)
                        {
                            if (relatedMeta != null && repo.HasMeta(relatedMeta.Id)) continue;
                            excludeIds.Add(field.Id);
                            break;
                        }

                        break;
                    }
                }
            }, field => field is BGRelationI);

            //clone
            var context = new BGCloneContextMeta(repo, null,
                excludeIds.Count == 0 ? fieldFilter : field => !excludeIds.Contains(field.Id) && (fieldFilter == null || fieldFilter(field)),
                true, null
            ) { OnAfterFieldCreated = onAfterFieldCreate };
            var clone = metaEntity.CloneTo(context);

            //nested
            if (nestedFields.Count > 0)
                foreach (var nestedField in nestedFields)
                    CloneNestedField(clone, nestedField);
        }

        public static void CloneNestedField(BGMetaEntity metaEntity, BGFieldNested nestedField)
        {
            CloneMeta(metaEntity.Repo, nestedField.NestedMeta);
            nestedField.CloneTo(metaEntity, true);
        }

        public static string TwoMetaSourceName(BGMetaEntity meta, BGMetaEntity meta2)
        {
            return string.Equals(meta.Name, meta2.Name) ? meta.Name : meta.Name + "(" + meta2.Name + ")";
        }
    }
}