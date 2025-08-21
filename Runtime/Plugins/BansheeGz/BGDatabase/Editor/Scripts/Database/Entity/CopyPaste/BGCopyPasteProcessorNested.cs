using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGCopyPasteProcessorNested : BGCopyPasteProcessorA
    {
        private BGFieldNested fromField;
        private BGRepo repo;

        public override bool IsSupported(BGField field) => field is BGFieldNested;

        public override void Copy(BGField sourceField, BGEntity entity)
        {
            fromField = (BGFieldNested)sourceField;
            repo = new BGRepo();
            TransferRows(fromField[entity.Index], repo, null);
        }

        public override void Clear(BGField fromField, BGEntity entity)
        {
            var nested = (BGFieldNested)fromField;
            var rows = nested[entity.Index];
            if (!BGUtil.IsEmpty(rows)) nested.NestedMeta.DeleteEntities(rows);
        }

        public override void Paste(BGField toField, BGEntity entity)
        {
            if (!ReferenceEquals(fromField, toField)) throw new Exception("The same nested field only");
            ThrowIfSystem(toField);
            var fromMeta = repo.GetMeta(fromField.NestedMeta.Id);
            if (fromMeta != null)
            {
                Clear(toField, entity);
                TransferRows(fromMeta.EntitiesToList(), toField.Repo, entity);
                toField.FireValueChanged(entity);
            }
        }

        private static void TransferRows(List<BGEntity> entities, BGRepo repo, BGEntity newParent)
        {
            if (BGUtil.IsEmpty(entities)) return;
            var fromMeta = entities[0].Meta;
            var toMeta = repo.GetMeta(fromMeta.Name);
            if (toMeta == null) toMeta = fromMeta.CloneTo(repo, null, f => !BGLocalizationEditorUglyHacks.ExcludedFromBatchUpdate(f), false);
            var actions = new List<Action<BGEntity, BGEntity>>();
            fromMeta.ForEachField(fromField =>
            {
                var toField = toMeta.GetField(fromField.Id);
                if (toField == null) return;
                if (fromField is BGFieldNested fromNested)
                    actions.Add((fromEntity, toEntity) => TransferRows(fromNested[fromEntity.Index], toEntity.Repo, newParent != null ? toEntity : null));
                else if (newParent != null && toField is BGFieldRelationSingleContract rel && BGMetaNested.IsNestedRelation(rel))
                    actions.Insert(0, (fromEntity, toEntity) => rel[toEntity.Index] = newParent);
                else actions.Add((fromEntity, toEntity) => toField.CopyValue(new BGCopyCellRequest(fromField, fromEntity.Index, toEntity.Index)));
            });

            foreach (var fromEntity in entities)
            {
                var toEntity = newParent == null ? toMeta.NewEntity(fromEntity.Id) : toMeta.NewEntity();
                foreach (var action in actions) action(fromEntity, toEntity);
            }
        }
    }
}