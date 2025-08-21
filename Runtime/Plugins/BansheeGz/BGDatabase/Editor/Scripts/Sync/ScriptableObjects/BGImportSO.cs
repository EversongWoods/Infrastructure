/*
<copyright file="BGImportSO.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGImportSO
    {
        public void Import(BGLogger logger, BGDsSO dataSource, BGMergeSettingsEntity settings)
        {
            var error = dataSource.Error;
            if (error != null) throw new Exception(error);
            var soModel = new BGRepoModelSO(logger, dataSource, settings.IsMetaIncluded, settings.IsFieldIncluded, true);
            var assetsModel = new BGAssetsModelSO(logger, soModel, settings, true);
            logger.Section("Importing assets to rows", () =>
            {
                assetsModel.ForEachMeta(model =>
                {
                    var meta = BGRepo.I.GetMeta(model.Meta.Id);
                    var fields = new List<Tuple<BGField, BGField>>();
                    foreach (var fieldModel in model.Fields) fields.Add(Tuple.Create(fieldModel.Field, meta.GetField(fieldModel.Field.Id)));

                    var deleted = new List<BGEntity>();
                    meta.ForEachEntity(entity =>
                    {
                        var entityModel = model.GetEntity(entity.Id);
                        if (entityModel == null) deleted.Add(entity);
                        else
                        {
                            //matching
                            Copy(entityModel.Entity, entity, fields);
                        }
                    });
                    var added = new List<BGEntity>();
                    model.ForEachEntity(entityModel =>
                    {
                        if (meta.GetEntity(entityModel.Entity.Id) == null) added.Add(entityModel.Entity);
                    });
                    foreach (var entity in deleted) entity.Delete();
                    foreach (var entity in added) Copy(entity, meta.NewEntity(entity.Id), fields);
                });
            });
            BGRepo.I.Events.FireAnyChange();
        }

        private void Copy(BGEntity from, BGEntity to, List<Tuple<BGField, BGField>> fields)
        {
            var request = new BGCopyCellRequest();
            foreach (var tuple in fields)
            {
                request.FromField = tuple.Item1;
                request.FromEntityIndex = from.Index;
                request.ToEntityIndex = to.Index;
                tuple.Item2.CopyValue(request);
            }
        }
    }
}