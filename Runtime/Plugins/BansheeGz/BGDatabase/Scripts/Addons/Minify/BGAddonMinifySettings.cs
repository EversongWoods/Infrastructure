using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// settings for minify addon. let you exclude some tables/fields from runtime database
    /// </summary>
    [Serializable]
    public class BGAddonMinifySettings
    {
        private readonly BGAddonMinify addon;

        [SerializeField] private HashtableId2MetaSettings id2Meta = new HashtableId2MetaSettings();

        //can not change the name! legacy code
        public bool MetasExcludedByDefault;

        //used by json serialization
        public BGAddonMinifySettings()
        {
        }

        public BGAddonMinifySettings(BGAddonMinify addon) => this.addon = addon;

        public void SetMetasExcludedByDefault(bool value)
        {
            if (value == MetasExcludedByDefault) return;
            MetasExcludedByDefault = value;
            addon?.FireChange();
        }

        public string GetExclusionReason(BGMetaEntity meta)
        {
            if (meta.System || !string.IsNullOrEmpty(meta.Addon)) return null;
            if (meta is BGMetaNestedContract nested)
            {
                if (GetExclusionReason(nested.OwnerRelation.To) != null) return "parent meta excluded";
                //recursion alert: do not use IsFieldIncluded method  
                if (IsFieldIncludedInternal(nested.OwnerNestedField) != null) return "parent nested field excluded";
            }

            if (id2Meta.TryGetValue(meta.Id, out var metaSettings)) return metaSettings.Included ? null : "not included";
            return MetasExcludedByDefault ? "excluded by default" : null;
        }

        public MetaSettings GetMetaSettings(BGId metaId) => BGUtil.Get(id2Meta, metaId);

        public MetaSettings EnsureMetaSettings(BGId metaId)
        {
            if (id2Meta.TryGetValue(metaId, out var settings)) return settings;
            settings = new MetaSettings(addon);
            id2Meta[metaId] = settings;
            addon?.FireChange();
            return settings;
        }

        public void RemoveMetaSettings(BGId metaId)
        {
            if (id2Meta.Remove(metaId)) addon?.FireChange();
        }

        public string GetExclusionReason(BGField field)
        {
            //relations block
            switch (field)
            {
                case BGRelationI typedField:
                {
                    if (GetExclusionReason(typedField.RelatedMeta) != null) return "related meta excluded";
                    break;
                }
                case BGManyTablesRelationI typedField:
                {
                    foreach (var relatedMeta in typedField.RelatedMetas)
                    {
                        if (GetExclusionReason(relatedMeta) != null) return $"related {relatedMeta.Name} meta excluded";
                    }

                    break;
                }
            }

            return IsFieldIncludedInternal(field);
        }

        private string IsFieldIncludedInternal(BGField field)
        {
            var metaSettings = GetMetaSettings(field.MetaId);
            if (metaSettings == null)
            {
                if (MetasExcludedByDefault) return "meta not included";
                return null;
            }

            if (!metaSettings.Included) return "meta not included";

            if (field.System || !string.IsNullOrEmpty(field.Addon)) return null;

            var fieldSettings = metaSettings.GetFieldSettings(field.Id);
            if (fieldSettings == null)
            {
                if (metaSettings.FieldsExcludedByDefault) return "by default";
                return null;
            }

            if (!fieldSettings.Included) return "not included";
            return null;
        }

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

        public BGAddonMinifySettings CopyTo(BGAddonMinifySettings settings)
        {
            settings.MetasExcludedByDefault = MetasExcludedByDefault;
            settings.id2Meta.Clear();
            foreach (var pair in id2Meta) settings.id2Meta[pair.Key] = pair.Value.CopyTo(new MetaSettings(settings.addon));
            return settings;
        }

        public void ToBytes(BGBinaryWriter writer)
        {
            writer.AddBool(MetasExcludedByDefault);
            writer.AddArray(() =>
            {
                foreach (var pair in id2Meta)
                {
                    writer.AddId(pair.Key);
                    pair.Value.ToBytes(writer);
                }
            }, id2Meta.Count);
        }

        public void FromBytes(BGBinaryReader reader)
        {
            MetasExcludedByDefault = reader.ReadBool();
            id2Meta.Clear();
            reader.ReadArray(() =>
            {
                var metaSettings = new MetaSettings(addon);
                id2Meta[reader.ReadId()] = metaSettings;
                metaSettings.FromBytes(reader);
            });
        }

        public bool IsKeyIncluded(BGKey key)
        {
            foreach (var field in key.FindFields())
            {
                if (GetExclusionReason(field) != null) return false;
            }

            return true;
        }

        public bool IsIndexIncluded(BGIndex index) => GetExclusionReason(index.Field) == null;

        [Serializable]
        public class HashtableId2MetaSettings : BGHashtableIdKey<MetaSettings>
        {
        }

        [Serializable]
        public class HashtableId2FieldSettings : BGHashtableIdKey<FieldSettings>
        {
        }

        [Serializable]
        public class MetaSettings
        {
            [SerializeField] private HashtableId2FieldSettings id2Field = new HashtableId2FieldSettings();
            public bool Included;
            public bool FieldsExcludedByDefault;

            private readonly BGAddonMinify addon;

            //used by json serialization
            public MetaSettings()
            {
            }

            public MetaSettings(BGAddonMinify addon) => this.addon = addon;

            public void SetIncluded(bool value)
            {
                if (value == Included) return;
                Included = value;
                addon?.FireChange();
            }
            public void SetFieldsExcludedByDefault(bool value)
            {
                if (value == FieldsExcludedByDefault) return;
                FieldsExcludedByDefault = value;
                addon?.FireChange();
            }
            
            public FieldSettings GetFieldSettings(BGId fieldId) => BGUtil.Get(id2Field, fieldId);

            public FieldSettings EnsureFieldSettings(BGId fieldId)
            {
                if (id2Field.TryGetValue(fieldId, out var settings)) return settings;
                settings = new FieldSettings(addon);
                id2Field[fieldId] = settings;
                addon?.FireChange();
                return settings;
            }

            public void RemoveFieldIdSettings(BGId fieldId)
            {
                if (id2Field.Remove(fieldId)) addon?.FireChange();
            }

            public void Trim(BGMetaEntity meta)
            {
                if (BGUtil.IsEmpty(id2Field)) return;
                var toDelete = new List<BGId>();
                foreach (var pair in id2Field)
                    if (!meta.HasField(pair.Key))
                        toDelete.Add(pair.Key);
                foreach (var id in toDelete) id2Field.Remove(id);
            }

            public MetaSettings CopyTo(MetaSettings metaSettings)
            {
                metaSettings.Included = Included;
                metaSettings.FieldsExcludedByDefault = FieldsExcludedByDefault;
                metaSettings.id2Field.Clear();
                foreach (var pair in id2Field)
                {
                    metaSettings.id2Field[pair.Key] = pair.Value.CopyTo(new FieldSettings(addon));
                }

                return metaSettings;
            }

            public void ToBytes(BGBinaryWriter writer)
            {
                writer.AddBool(Included);
                writer.AddBool(FieldsExcludedByDefault);
                writer.AddArray(() =>
                {
                    foreach (var pair in id2Field)
                    {
                        writer.AddId(pair.Key);
                        pair.Value.ToBytes(writer);
                    }
                }, id2Field.Count);
            }

            public void FromBytes(BGBinaryReader reader)
            {
                Included = reader.ReadBool();
                FieldsExcludedByDefault = reader.ReadBool();
                id2Field.Clear();
                reader.ReadArray(() =>
                {
                    var fieldSettings = new FieldSettings(addon);
                    id2Field[reader.ReadId()] = fieldSettings;
                    fieldSettings.FromBytes(reader);
                });
            }
        }

        [Serializable]
        public class FieldSettings
        {
            //can not change the name! legacy code
            public bool Included;

            private readonly BGAddonMinify addon;

            //used by json serialization
            public FieldSettings()
            {
            }

            public FieldSettings(BGAddonMinify addon) => this.addon = addon;

            public FieldSettings CopyTo(FieldSettings fieldSettings)
            {
                fieldSettings.Included = Included;
                return fieldSettings;
            }

            public void SetIncluded(bool value)
            {
                if (value == Included) return;
                Included = value;
                addon?.FireChange();
            }


            public void ToBytes(BGBinaryWriter writer) => writer.AddBool(Included);

            public void FromBytes(BGBinaryReader reader) => Included = reader.ReadBool();
        }
    }
}