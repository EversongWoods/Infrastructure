/*
<copyright file="BGEntitySheetDataInfo.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public class BGEntitySheetDataInfo
    {
        private readonly BGField[] fields;
        private readonly BGSyncCustomFieldValuesManager.IFieldValueParser[] fieldValueParsers;
        private readonly List<RowData> rowsData = new List<RowData>();

        public int FieldsCount => fields.Length;
        public int RowsCount => rowsData.Count;

        // used by legacy code (should we keep it???)
        public BGEntitySheetDataInfo(BGField[] fields) : this(fields, null){}
        
        public BGEntitySheetDataInfo(BGField[] fields, BGSyncCustomFieldValuesManager customValuesManager)
        {
            this.fields = fields;
            if (customValuesManager != null)
            {
                for (var i = 0; i < this.fields.Length; i++)
                {
                    var field = this.fields[i];
                    var parser = customValuesManager.GetValueParser(field.Id);
                    if (parser == null) continue;
                    if (fieldValueParsers == null) fieldValueParsers = new BGSyncCustomFieldValuesManager.IFieldValueParser[fields.Length];
                    fieldValueParsers[i] = parser;
                }
            }
        }

        public BGField GetField(int index) => fields[index];
        public BGSyncCustomFieldValuesManager.IFieldValueParser GetFieldValueParser(int index) => fieldValueParsers?[index];
        
        public void AddRow(RowData data)
        {
            if (fields.Length != data.Data.Length) throw new Exception($"counts mismatch {fields.Length} != {data.Data.Length}");
            rowsData.Add(data);
        }

        public RowData GetRow(int index) => rowsData[index];

        public class RowData
        {
            public BGId EntityId { get; set; }

            public string[] Data { get; }
            
            public object ExtraData { get; }
            public BGEntity Entity { get; set; }

            public RowData(BGId entityId, string[] data, object extraData)
            {
                EntityId = entityId;
                Data = data ?? throw new Exception("data can not be null");
                ExtraData = extraData;
            }

            public string GetValue(int index) => Data[index];
        }
    }
}