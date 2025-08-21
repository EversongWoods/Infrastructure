/*
<copyright file="BGFilterOperatorManyTablesRelationEqual.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGFilterOperatorManyTablesRelationEqual : BGFilterOperatorA
    {
        private BGRowRef relatedId;

        public override string Name => "mRelatedEqual";

        public override bool Support(BGField field) => field is BGFieldManyRelationsSingleContract;

        public override string GetError(BGFilterFunction function)
        {
            if (!(function.Field is BGFieldManyRelationsSingleContract)) return "field is not single relation";
            if (relatedId.IsEmpty) return "Related entity not chosen";
            return null;
        }

        public override List<BGEntity> Filter(List<BGEntity> entities, BGFilterFunction function)
        {
            if (!(function.Field is BGFieldManyRelationsSingleContract relation)) return entities;
            if (relatedId.IsEmpty) return entities;

            return entities.FindAll(entity =>
            {
                var value = relation[entity.Index];
                if (value == null) return false;
                return value.MetaId == relatedId.MetaId && value.Id == relatedId.EntityId;
            });
        }

        public override string ConfigToString() => relatedId.IsEmpty ? "" : relatedId.ToJson();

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
                if (!(filterFunction.Field is BGFieldManyRelationsSingleContract relation))
                {
                    BGEditorUtility.Label("field is not single relation");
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
            if (relatedId.IsEmpty || !(function.Field is BGFieldManyRelationsSingleContract relation)) return Name + " " + idMessage;
            var e = relatedId.GetEntity(relation.Repo);
            if (e != null) idMessage = BGEditorUtility.GetEntityName(e);
            return Name + " " + idMessage;
        }
    }
}