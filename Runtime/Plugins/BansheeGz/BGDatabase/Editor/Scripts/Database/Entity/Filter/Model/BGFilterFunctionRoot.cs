/*
<copyright file="BGFilterFunctionRoot.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public partial class BGFilterFunctionRoot : BGFilterFunctionGroup, ISerializationCallbackReceiver
    {
        public List<SortField> SortFields = new List<SortField>();

        public BGId MetaId;
        public string DName;

        public BGFilterFunctionRoot()
        {
        }

        public BGFilterFunctionRoot(BGId metaId)
        {
            MetaId = metaId;
        }

        public BGMetaEntity Meta => BGRepo.I.GetMeta(MetaId);

        public bool HasSortField => SortFields.Count > 0;

        public override string Name => "Root " + base.Name;

        public string DisplayName => string.IsNullOrEmpty(DName) ? "[no name]" : DName;

        public string ToJson()
        {
            return JsonUtility.ToJson(this);
        }

        public static BGFilterFunctionRoot FromJson(string json, BGId metaId)
        {
            try
            {
                var root = JsonUtility.FromJson<BGFilterFunctionRoot>(json);
                root.MetaId = metaId;
                root.Setup();
                return root;
            }
            catch (Exception e)
            {
                Debug.Log($"BGDatabase error: can not serialize filter value from JSON for meta with ID={metaId}, see the next error for more details. The JSON value={json}");
                Debug.LogException(e);
                return new BGFilterFunctionRoot(metaId);
            }
        }

        public override List<BGEntity> Filter(List<BGEntity> entities)
        {
            var result = base.Filter(entities);
            if (result.Count == 0 || SortFields.Count == 0) return result;

            var meta = Meta;
            if (meta == null) return result;

            for (var i = SortFields.Count - 1; i >= 0; i--)
            {
                var sortField = SortFields[i];
                if (!meta.HasField(sortField.FieldId))
                {
                    SortFields.RemoveAt(i);
                    continue;
                }

                var field = meta.GetField(sortField.FieldId);
                if (!typeof(IComparable).IsAssignableFrom(field.ValueType) && !SupportAsSortField(field))
                {
                    SortFields.RemoveAt(i);
                    continue;
                }
            }

            if (SortFields.Count == 0) return entities;

            var firstSortField = SortFields[0];
            var firstField = meta.GetField(firstSortField.FieldId);
            IOrderedEnumerable<BGEntity> sortedList;
            if (typeof(IComparable).IsAssignableFrom(firstField.ValueType))
            {
                object KeyProvider(BGEntity entity)
                {
                    return firstField.GetValue(entity.Id);
                }

                sortedList = firstSortField.Descending ? result.OrderByDescending(KeyProvider) : result.OrderBy(KeyProvider);
            }
            else
            {
                var keyProvider = GetSortProvider(firstField);
                sortedList = firstSortField.Descending ? result.OrderByDescending(keyProvider) : result.OrderBy(keyProvider);
            }

            for (var i = 1; i < SortFields.Count; i++)
            {
                var sortField = SortFields[i];
                var field = meta.GetField(sortField.FieldId);
                if (typeof(IComparable).IsAssignableFrom(firstField.ValueType))
                    sortedList = sortField.Descending ? sortedList.ThenByDescending(entity => field.GetValue(entity.Id)) : sortedList.ThenBy(entity => field.GetValue(entity.Id));
                else
                {
                    var keyProvider = GetSortProvider(field);
                    sortedList = sortField.Descending ? sortedList.ThenByDescending(keyProvider) : sortedList.ThenBy(keyProvider);
                }
            }

            return sortedList.ToList();
        }

        public void OnBeforeSerialize()
        {
            if (SortFields.Count == 0) return;
            foreach (var sortField in SortFields) sortField.FieldIdString = sortField.FieldId.ToString();
        }

        public void OnAfterDeserialize()
        {
            if (SortFields.Count == 0) return;
            foreach (var sortField in SortFields) sortField.FieldId = new BGId(sortField.FieldIdString);
        }

        public override string ToString()
        {
            var error = Error;
            if (error != null) return "Error: " + error;

            var result = base.ToString();
            if (!string.IsNullOrEmpty(result)) result = "WHERE " + result;
            if (SortFields.Count == 0) return result;
            result += " ORDER BY ";
            var meta = Meta;
            for (var i = 0; i < SortFields.Count; i++)
            {
                var sortField = SortFields[i];
                var field = meta.GetField(sortField.FieldId, false);
                if (i != 0) result += ", ";
                result += field == null ? "error" : field.Name;

                result += sortField.Descending ? " DESC" : " ASC";
            }

            return result;
        }

        public override void Clear()
        {
            base.Clear();
            SortFields.Clear();
        }

        public void CopyFrom(BGFilterFunctionRoot source)
        {
            base.CopyFrom(source);
            if (source != null)
            {
                MetaId = source.MetaId;
                foreach (var sortField in source.SortFields) SortFields.Add(new SortField(sortField));
            }

            Setup();
        }

        public bool SupportAsSortField(BGField field) => GetSortProvider(field) != null;

        private Func<BGEntity, object> GetSortProvider(BGField field)
        {
            switch (field)
            {
                case BGFieldRelationSingleContract relationSingle: return entity => relationSingle[entity.Index]?.Name;
                case BGFieldRelationMultipleContract relationMultiple:
                    return entity =>
                    {
                        var list = relationMultiple[entity.Index];
                        if (list == null || list.Count == 0) return null;
                        return list[0].Name;
                    };
                case BGFieldManyRelationsSingleContract relationSingle: return entity => relationSingle[entity.Index]?.Name;
                case BGFieldManyRelationsMultiple relationMultiple:
                    return entity =>
                    {
                        var list = relationMultiple[entity.Index];
                        if (list == null || list.Count == 0) return null;
                        return list[0].Name;
                    };
                case BGFieldBoolNullable _:
                case BGFieldIntNullable _:
                case BGFieldLongNullable _:
                case BGFieldFloatNullable _:
                case BGFieldDoubleNullable _: return entity => field.GetValue(entity.Index);
            }

            return null;
        }
        
        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class SortField : BGObjectI
        {
            public string FieldIdString;
            public BGId FieldId;
            public bool Descending;

            public BGId Id => FieldId;

            public SortField()
            {
            }

            public SortField(SortField other)
            {
                if (other == null) return;
                FieldIdString = other.FieldIdString;
                FieldId = other.FieldId;
                Descending = other.Descending;
            }
        }
    }
}