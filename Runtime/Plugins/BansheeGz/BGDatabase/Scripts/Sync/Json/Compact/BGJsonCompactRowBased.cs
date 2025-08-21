/*
<copyright file="BGJsonCompactRowBased.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    internal class BGJsonCompactRowBased : BGJsonCompactReader.JsonEntitiesReader, BGJsonCompactWriter.JsonEntitiesWriter
    {
        private const string EntityId = "_id";
        public BGJsonFormatEnum Format => BGJsonFormatEnum.CompactRowBased;

        public bool ThrowIfError;

        public void OnRead(JSONObject metaObject, BGMetaEntity meta, Dictionary<string, JSONObject> jsonObjects, bool useCustomFormatters)
        {
            BGJsonCompactReader.ReadArray(metaObject, nameof(BGJsonRepoModel.Meta.Entities), node =>
            {
                var entity = meta.NewEntity(new BGId(BGJsonCompactReader.Str(node, EntityId)));
                foreach (var pair in node)
                {
                    var fieldName = pair.Key;
                    if (fieldName == EntityId) continue;
                    var fieldValue = pair.Value.Value;
                    try
                    {
                        var field = meta.GetField(fieldName);
                        if(useCustomFormatters) BGUtil.FromString(field, entity.Index, fieldValue);
                        else field.FromString(entity.Index, fieldValue);
                    }
                    catch (Exception e)
                    {
                        Debug.Log(BGUtil.Format("Can not fetch value for field=$, entity id=$. Field Value =$. Error=$",
                            fieldName, entity.Id, fieldValue, e.Message));
                        Debug.LogException(e);
                        if (ThrowIfError) throw;
                    }
                }
            });
        }

        public void OnWrite(JSONObject jsonMeta, BGMetaEntity meta, Dictionary<string, JSONObject> jsonObjects, bool useCustomFormatters)
        {
            var jsonEntities = new JSONArray();
            jsonMeta.Add(nameof(BGJsonRepoModel.Meta.Entities), jsonEntities);
            meta.ForEachEntity(entity =>
            {
                var jsonEntity = new JSONObject();
                jsonEntities.Add(jsonEntity);

                jsonEntity.Add(EntityId, entity.Id.ToString());
                meta.ForEachField(field => jsonEntity.Add(field.Name, useCustomFormatters ? BGUtil.ToString(field, entity.Index) : field.ToString(entity.Index)));
            });
        }
    }
}