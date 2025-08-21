/*
<copyright file="BGJsonCompactFieldBased.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    internal class BGJsonCompactFieldBased : BGJsonCompactReader.JsonEntitiesReader, BGJsonCompactWriter.JsonEntitiesWriter
    {
        private const string entityIds = "EntityIds";
        private const string entityValues = "EntityValues";
        public BGJsonFormatEnum Format => BGJsonFormatEnum.CompactFieldBased;

        public void OnRead(JSONObject metaObject, BGMetaEntity meta, Dictionary<string, JSONObject> name2Field, bool useCustomFormatters)
        {
            BGJsonCompactReader.ReadArray(metaObject, entityIds, node => meta.NewEntity(new BGId(node.Value)));

            foreach (var pair in name2Field)
            {
                var fieldName = pair.Key;
                var jsonField = pair.Value;
                var field = meta.GetField(fieldName);
                if (field is BGFieldNested) continue;
                var useFormatters = useCustomFormatters && field.CustomStringFormatSupported; 
                
                var counter = 0;
                var valuesCount = BGJsonCompactReader.ReadArray(jsonField, entityValues, node =>
                {
                    try
                    {
                        if(useFormatters) BGUtil.FromString(field, counter, node.Value);
                        else field.FromString(counter, node.Value);
                        counter++;
                    }
                    catch (Exception e)
                    {
                        Debug.Log(BGUtil.Format("Can not fetch value for field=$. Field Value =$. Error=$",
                            fieldName, node.Value, e.Message));
                        Debug.LogException(e);
                    }
                });
                if (valuesCount != meta.CountEntities)
                    throw new Exception("Values count mismatch: " +
                                        $"field {fieldName} has {valuesCount} values, but it should have {meta.CountEntities}");
            }
        }

        public void OnWrite(JSONObject jsonMeta, BGMetaEntity meta, Dictionary<string, JSONObject> name2Field, bool useCustomFormatters)
        {
            var ids = new JSONArray();
            jsonMeta.Add(entityIds, ids);
            meta.ForEachEntity(entity => ids.Add(entity.Id.ToString()));

            meta.ForEachField(field =>
            {
                var useFormatters = useCustomFormatters && field.CustomStringFormatSupported;
                var fieldJson = name2Field[field.Name];
                var valuesJson = new JSONArray();
                fieldJson.Add(entityValues, valuesJson);
                for (var i = 0; i < meta.CountEntities; i++) valuesJson.Add(useFormatters ? BGUtil.ToString(field, i) : field.ToString(i));
            }, field => !(field is BGFieldNested));
        }
    }
}