/*
<copyright file="BGFilterOperatorManyTablesRelationHas.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.Linq;

namespace Origine.BGDatabase.Editor
{
    public class BGFilterOperatorManyTablesRelationHas : BGFilterOperatorA
    {
        private BGRowRef relatedId;

        public override string Name => "mRelatedHas";

        public override bool Support(BGField field) => field is BGFieldManyRelationsMultiple;

        public override string GetError(BGFilterFunction function)
        {
            if (!(function.Field is BGFieldManyRelationsMultiple)) return "field is not multiple relation";
            if (relatedId.IsEmpty) return "Related entity not chosen";
            return null;
        }

        public override List<BGEntity> Filter(List<BGEntity> entities, BGFilterFunction function)
        {
            if (!(function.Field is BGFieldManyRelationsMultiple relation)) return entities;
            if (relatedId.IsEmpty) return entities;

            return entities.FindAll(entity =>
            {
                var value = relation[entity.Index];
                if (value == null || value.Count == 0) return false;
                return value.FirstOrDefault(e => relatedId.IsMatch(e)) != null;
            });
        }

        public override string ConfigToString() => relatedId.IsEmpty ? "" : relatedId.ToString();

        public override void ConfigFromString(string config)
        {
            relatedId = BGRowRef.Empty;
            if (string.IsNullOrEmpty(config)) return;
            relatedId = new BGRowRef(config);
        }

        public override void Gui(BGFilterFunction filterFunction)
        {
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Related entity", 120);
                if (!(filterFunction.Field is BGFieldManyRelationsMultiple relation))
                {
                    BGEditorUtility.Label("field is not multiple relation");
                    return;
                }

                var message = "[No entity]";
                if (relatedId != null)
                {
                    var relatedEntity = relatedId.GetEntity(relation.Repo);
                    message = relatedEntity == null ? "[Not found]" : BGEditorUtility.GetEntityName(relatedEntity);
                }

                if (!BGEditorUtility.Button(message)) return;

                BGMetaManagerA.SelectEntity(e =>
                {
                    relatedId = e == null ? BGRowRef.Empty : new BGRowRef(e.MetaId, e.Id);
                }, m => relation.RelatedMetas.Contains(m));
            });
        }

        public override string ToString(BGFilterFunction function)
        {
            var idMessage = relatedId.IsEmpty ? "[value not set]" : relatedId.ToString(function.Field?.Repo);
            if (relatedId.IsEmpty || !(function.Field is BGFieldManyRelationsMultiple relation)) return Name + " " + idMessage;

            var e = relatedId.GetEntity(relation.Repo);
            if (e != null) idMessage = BGEditorUtility.GetEntityName(e);
            return Name + " " + idMessage;
        }
    }
}