/*
<copyright file="BGDsSOSettings.cs" company="Origine">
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
    public class BGDsSOSettings
    {
        [SerializeField] private HashtableId2MetaSettings id2Meta = new HashtableId2MetaSettings();
        public bool MetasExcludedByDefault;

        public bool IsMetaIncluded(BGId metaId)
        {
            if (id2Meta.TryGetValue(metaId, out var metaSettings)) return metaSettings.Included;
            return !MetasExcludedByDefault;
        }

        public MetaSettings GetMetaSettings(BGId metaId) => BGUtil.Get(id2Meta, metaId);

        public MetaSettings EnsureMetaSettings(BGId metaId)
        {
            if (id2Meta.TryGetValue(metaId, out var settings)) return settings;
            settings = new MetaSettings();
            id2Meta[metaId] = settings;
            return settings;
        }

        public void RemoveMetaSettings(BGId metaId) => id2Meta.Remove(metaId);

        public void Trim(BGRepo repo)
        {
            if (BGUtil.IsEmpty(id2Meta)) return;
            var toDelete = new List<BGId>();
            foreach (var metaSetting in id2Meta)
            {
                var meta = repo.GetMeta(metaSetting.Key);
                if (meta == null) toDelete.Add(metaSetting.Key);
                else metaSetting.Value.Trim(meta);
            }
            foreach (var id in toDelete) id2Meta.Remove(id);
        }


        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class HashtableId2MetaSettings : BGHashtableIdKey<MetaSettings>
        {
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class HashtableId2FieldSettings : BGHashtableIdKey<FieldSettings>
        {
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class MetaSettings
        {
            [SerializeField] private HashtableId2FieldSettings id2Field = new HashtableId2FieldSettings();
            public bool Included;
            public bool FieldsExcludedByDefault;
            public NameStrategy NameStrategy;
            public string NameFieldId;
            public string NameProvider;
            public FieldSettings GetFieldSettings(BGId fieldId) => BGUtil.Get(id2Field, fieldId);

            public FieldSettings EnsureFieldSettings(BGId fieldId)
            {
                if (id2Field.TryGetValue(fieldId, out var settings)) return settings;
                settings = new FieldSettings();
                id2Field[fieldId] = settings;
                return settings;
            }

            public void RemoveFieldIdSettings(BGId fieldId) => id2Field.Remove(fieldId);

            public void Trim(BGMetaEntity meta)
            {
                if (BGUtil.IsEmpty(id2Field)) return;
                var toDelete = new List<BGId>();
                foreach (var pair in id2Field)
                    if(!meta.HasField(pair.Key)) toDelete.Add(pair.Key);
                foreach (var id in toDelete) id2Field.Remove(id);
            }
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class FieldSettings
        {
            public bool Included;
            public string ExName;
        }

        public string IsFieldIncluded(BGField field, Func<BGId, bool> isMetaIncluded = null)
        {
            var notReason = BGRepoModelSOFieldProvider.IsFieldSupported(id => IsMetaIncluded(id) && (isMetaIncluded==null || isMetaIncluded(id)), field);
            if (notReason != null) return notReason;

            var metaSettings = GetMetaSettings(field.MetaId);
            if (metaSettings == null)
            {
                if (MetasExcludedByDefault) return "meta not included";
                return null;
            }

            if (!metaSettings.Included) return "meta not included";

            var fieldSettings = metaSettings.GetFieldSettings(field.Id);
            if (fieldSettings == null)
            {
                if (metaSettings.FieldsExcludedByDefault) return "by default";
                return null;
            }

            if (!fieldSettings.Included) return "not included";
            return null;
        }

        public enum NameStrategy
        {
            NameField,
            CustomField,
            CustomProvider
        }
    }
}