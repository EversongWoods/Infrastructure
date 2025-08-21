/*
<copyright file="BGColoringModel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public class BGColoringModel : ISerializationCallbackReceiver
    {
        //serializable
        [SerializeField] private List<BGColoringModelMeta> Metas = new List<BGColoringModelMeta>();
        [SerializeField] private List<BGColoringModelFields> Fields = new List<BGColoringModelFields>();
        [SerializeField] private List<BGColoringModelEntity> Entities = new List<BGColoringModelEntity>();

        [SerializeField] private bool applyToSelectedMeta;

        //non serializable
        private readonly Dictionary<BGId, BGColoringModelMeta> id2Meta = new Dictionary<BGId, BGColoringModelMeta>();
        private readonly Dictionary<BGId, BGColoringModelFields> id2Field = new Dictionary<BGId, BGColoringModelFields>();
        private readonly Dictionary<BGId, BGColoringModelEntity> id2Entity = new Dictionary<BGId, BGColoringModelEntity>();

        //========================== Props
        public bool ApplyToSelectedMeta
        {
            get => applyToSelectedMeta;
            set
            {
                if (applyToSelectedMeta == value) return;
                applyToSelectedMeta = value;
                BGColoringSettings.MarkDirty();
            }
        }
        
        //========================== Trimming
        public void Trim()
        {
            if (!BGRepo.Ok) return;
            var repo = BGRepo.I;
            if (repo.CountMeta == 0) return;

            var toRemove = new List<BGId>();
            CheckMeta(repo, toRemove, id2Meta);
            CheckMeta(repo, toRemove, id2Field);
            CheckMeta(repo, toRemove, id2Entity);

            foreach (var pair in id2Field)
            {
                var meta = repo.GetMeta(pair.Key);
                if (meta == null) continue;
                pair.Value.ForEachFieldSetting(field =>
                {
                    if (!BGId.TryParse(field.FieldId, out var id) || !meta.HasField(id)) toRemove.Add(id);
                });
                foreach (var id in toRemove) pair.Value.RemoveFieldSetting(id);
                toRemove.Clear();
            }
        }

        private void CheckMeta<T>(BGRepo repo, List<BGId> toRemove, Dictionary<BGId, T> dict)
        {
            foreach (var pair in dict)
            {
                if (!repo.HasMeta(pair.Key)) toRemove.Add(pair.Key);
            }

            Remove(dict, toRemove);
        }

        private void Remove<T>(Dictionary<BGId, T> dict, List<BGId> toRemove)
        {
            if (toRemove.Count == 0) return;
            foreach (var id in toRemove) dict.Remove(id);
            toRemove.Clear();
        }

        //========================== Serialization
        public void OnBeforeSerialize()
        {
            OnBeforeSerialize(ref Metas, id2Meta);
            OnBeforeSerialize(ref Fields, id2Field);
            OnBeforeSerialize(ref Entities, id2Entity);
        }

        public void OnAfterDeserialize()
        {
            OnAfterDeserialize(Metas, id2Meta);
            OnAfterDeserialize(Fields, id2Field);
            OnAfterDeserialize(Entities, id2Entity);
        }

        internal static void OnBeforeSerialize<T>(ref List<T> list, Dictionary<BGId, T> dictionary) where T : BGColoringWithId => 
            OnBeforeSerialize<T, BGId>(ref list, dictionary);

        internal static void OnAfterDeserialize<T>(List<T> list, Dictionary<BGId, T> dictionary) where T : BGColoringWithId =>
            OnAfterDeserialize(list, dictionary, (T t, out BGId id) => BGId.TryParse(t.Id, out id));
        
        internal static void OnBeforeSerialize<T, K>(ref List<T> list, Dictionary<K, T> dictionary) 
        {
            if (list == null) list = new List<T>();
            else list.Clear();
            foreach (var pair in dictionary) list.Add(pair.Value);
        }

        internal delegate bool KeyProvider<T, K>(T a, out K b);
        internal static void OnAfterDeserialize<T, K>(List<T> list, Dictionary<K, T> dictionary, KeyProvider<T,K> keyProvider) 
        {
            dictionary.Clear();
            if (list == null || list.Count == 0) return;
            foreach (var model in list)
            {
                if(!keyProvider(model, out var key)) continue;
                dictionary[key] = model;
            }
        }

        //========================== Meta
        public int CountMetaSettings => id2Meta.Count;
        public BGColoringModelMeta GetMetaSetting(BGId metaId) => GetSettings(metaId, id2Meta);
        public void RemoveMetaSetting(BGId metaId) => RemoveSetting(metaId, id2Meta);

        public BGColoringModelMeta EnsureMetaSetting(BGId metaId) =>
            EnsureSettings(metaId, id2Meta, () => new BGColoringModelMeta { MetaId = metaId.ToString() });

        //========================== Fields
        public int CountFieldsSettings => id2Field.Count;
        public BGColoringModelFields GetFieldsSetting(BGId metaId) => GetSettings(metaId, id2Field);
        public void RemoveFieldsSetting(BGId metaId) => RemoveSetting(metaId, id2Field);

        public void ForEachFieldsSetting(Action<BGColoringModelFields> action)
        {
            foreach (var pair in id2Field) action(pair.Value);
        }

        public BGColoringModelFields EnsureFieldsSetting(BGId metaId) =>
            EnsureSettings(metaId, id2Field, () => new BGColoringModelFields { MetaId = metaId.ToString() });

        //========================== Entity
        public int CountEntitySettings => id2Entity.Count;
        public BGColoringModelEntity GetEntitySetting(BGId metaId) => GetSettings(metaId, id2Entity);
        public void RemoveEntitySetting(BGId metaId) => RemoveSetting(metaId, id2Entity);

        public BGColoringModelEntity EnsureEntitySetting(BGId metaId) =>
            EnsureSettings(metaId, id2Entity, () => new BGColoringModelEntity { MetaId = metaId.ToString() });
        
        public void ForEachEntitySetting(Action<BGColoringModelEntity> action)
        {
            foreach (var pair in id2Entity) action(pair.Value);
        }
        //========================== Utils
        internal static T GetSettings<T>(BGId id, Dictionary<BGId, T> dict) => dict.TryGetValue(id, out var result) ? result : default;

        internal  static void RemoveSetting<T>(BGId id, Dictionary<BGId, T> dict)
        {
            if (dict.Remove(id)) BGColoringSettings.MarkDirty();
        }

        internal static T EnsureSettings<T>(BGId id, Dictionary<BGId, T> dict, Func<T> factory)
        {
            var result = GetSettings(id, dict);
            if (result != null) return result;
            BGColoringSettings.MarkDirty();
            result = factory();
            dict[id] = result;
            return result;
        }
    }
}