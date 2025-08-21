/*
<copyright file="BGEntityTextFilter.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEntityTextFilter
    {
        public event Action FilterChanged;

        private readonly GUIContent quickSearchContent;
        private readonly GUIContent removeValueContent;
        private readonly GUIContent byNameOnlyContent;
        private readonly GUIContent caseSensitiveContent;
        private readonly GUIContent includeIdsContent;

        private readonly BGMetaEntity meta;
        private string value = "";
        private bool filterByNameOnlyFields;
        private bool caseSensitives;
        private bool includeIds;

        private bool HasValue => !string.IsNullOrEmpty(value);

        public string Value => value;

        public BGEntityTextFilter(BGMetaEntity meta, string value = "")
        {
            this.meta = meta;
            quickSearchContent = new GUIContent("Find:", "Search by all fields using fields text representation OR by name only");
            removeValueContent = new GUIContent("", "Remove quick filter value");
            byNameOnlyContent = new GUIContent("", "Search by all fields using fields text representation (off) OR by name field only (on)");
            caseSensitiveContent = new GUIContent("", "Case sensitive");
            includeIdsContent = new GUIContent("", "Include ID values into search (relations values also contain ID)");
            if (value != null) this.value = value;
        }

        public void Gui()
        {
            BGEditorUtility.Label(quickSearchContent);
            var newValue = GUILayout.TextField(value, BGStyle.Editor_textField, GUILayout.Width(100));
            if (!string.Equals(newValue, value))
            {
                value = newValue;
                FireEvent();
            }

            Toggle(ref filterByNameOnlyFields, byNameOnlyContent);
            Toggle(ref caseSensitives, caseSensitiveContent);
            Toggle(ref includeIds, includeIdsContent);


            using (BGUsingEditor.DisableGUI(!HasValue))
            {
                if (GUILayout.Button(removeValueContent,
                    HasValue ? BGStyle.ButtonClearFilterActive : BGStyle.ButtonClearFilter, GUILayout.Width(21)))
                {
                    value = "";
                    FireEvent();
                }
            }
        }

        private void Toggle(ref bool value, GUIContent content)
        {
            var newValue = GUILayout.Toggle(value, content, BGStyle.Editor_toggle, GUILayout.Width(10));
            if (newValue == value) return;

            value = newValue;
            FireEvent();
        }

        private void FireEvent()
        {
            FilterChanged?.Invoke();
        }

        public List<BGEntity> Filter(List<BGEntity> data)
        {
            if (!HasValue) return data;

            if (filterByNameOnlyFields)
                //by name only
                return data.Where(entity => Comply(entity.Name)).ToList();

            //by ALL text fields
            var fields = meta.FindFields();
            if (fields != null && fields.Count > 0)
                return data.Where(entity =>
                {
                    if (includeIds && Comply(entity.Id.ToString())) return true;
                    foreach (var field in fields)
                        if (Comply(BGFilterOperatorA.GetEntityValue(field, entity), field))
                            return true;

                    return false;
                }).ToList();

            return data;
        }

        private bool Comply(string entityValue, BGField field = null)
        {
            if (string.IsNullOrEmpty(entityValue)) return false;

            if (field != null && !includeIds)
                switch (field)
                {
                    //remove id from string representation
                    case BGFieldRelationSingleContract _:
                        entityValue = RemoveId(entityValue);
                        break;
                    case BGFieldRelationMultipleContract _:
                    {
                        var ids = entityValue.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
                        if (ids.Length > 0) entityValue = ids.Aggregate("", (current, id) => current + (RemoveId(id) + '|'));

                        break;
                    }
                    case BGFieldManyRelationsSingleContract _:
                        entityValue = RemoveMetaName(RemoveDoubleId(entityValue));
                        break;
                    case BGFieldManyRelationsMultiple _:
                    {
                        var ids = entityValue.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
                        if (ids.Length > 0) entityValue = ids.Aggregate("", (current, id) => current + RemoveMetaName(RemoveDoubleId(id) + '|'));
                        break;
                    }
                }

            if (caseSensitives) return entityValue.Contains(value);

            return entityValue.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string RemoveId(string entityValue)
        {
            var separatorIndex = entityValue.LastIndexOf(BGFieldRelationSingle.ValueIdSeparator);
            if (separatorIndex > 0 && separatorIndex < entityValue.Length - 1 &&
                !BGId.Parse(entityValue.Substring(separatorIndex + 1)).IsEmpty) entityValue = entityValue.Substring(0, separatorIndex);

            return entityValue;
        }

        private static string RemoveDoubleId(string entityValue)
        {
            var separatorIndex = entityValue.LastIndexOf(BGFieldRelationSingle.ValueIdSeparator);
            if (separatorIndex > 0
                && separatorIndex < entityValue.Length - 44
                && !BGId.Parse(entityValue.Substring(separatorIndex + 1, 22)).IsEmpty
                && !BGId.Parse(entityValue.Substring(separatorIndex + 1 + 22, 22)).IsEmpty) entityValue = entityValue.Substring(0, separatorIndex);

            return entityValue;
        }

        private string RemoveMetaName(string entityValue)
        {
            var metaSeparator = entityValue.IndexOf('.');
            if (metaSeparator == -1 || metaSeparator == entityValue.Length - 1) return entityValue;
            return entityValue.Substring(metaSeparator + 1);
        }
    }
}