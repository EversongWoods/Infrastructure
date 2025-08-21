/*
<copyright file="BGColoringModelCell.cs" company="Origine">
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
    public abstract class BGColoringModelCell : ISerializationCallbackReceiver
    {
        [SerializeField] private int priority;
        [SerializeField] private BGColoringModelCellEnum enumModel;
        [SerializeField] private BGColoringModelCellRelation relationModel;
        [SerializeField] private BGColoringModelCellGraph graphModel;
        [SerializeField] private string provider;

        public int Priority
        {
            get => priority;
            set
            {
                if (priority == value) return;
                priority = value;
                BGColoringSettings.MarkDirty();
            }
        }

        public string Provider
        {
            get => provider;
            set
            {
                if (provider == value) return;
                provider = value;
                BGColoringSettings.MarkDirty();
            }
        }

        public BGColoringModelCellEnum EnumModel => enumModel;
        public BGColoringModelCellEnum EnumModelNotNull => enumModel ?? (enumModel = new BGColoringModelCellEnum());

        public BGColoringModelCellRelation RelationModel => relationModel;
        public BGColoringModelCellRelation RelationModelNotNull => relationModel ?? (relationModel = new BGColoringModelCellRelation());
        public BGColoringModelCellGraph GraphModel => graphModel;
        public BGColoringModelCellGraph GraphModelNotNull => graphModel ?? (graphModel = new BGColoringModelCellGraph());

        protected abstract bool IsEnumMode { get; }
        protected abstract bool IsRelationMode { get; }

        private BGCellColorProvider providerInstance;

        public BGCellColorProvider ProviderInstance
        {
            get
            {
                if (providerInstance != null && providerInstance.GetType().FullName == provider) return providerInstance;
                providerInstance = null;
                if (!string.IsNullOrEmpty(provider))
                {
                    var type = BGUtil.GetType(provider);
                    if (type != null)
                    {
                        try
                        {
                            providerInstance = (BGCellColorProvider)Activator.CreateInstance(type);
                        }
                        catch (Exception e)
                        {
                            Debug.LogException(e);
                        }
                    }
                }

                return providerInstance;
            }
        }

        public virtual void OnBeforeSerialize()
        {
            if (IsEnumMode) enumModel?.OnBeforeSerialize();
            else enumModel = null;

            if (IsRelationMode) relationModel?.OnBeforeSerialize();
            else relationModel = null;
        }

        public virtual void OnAfterDeserialize()
        {
            if (IsEnumMode)
            {
                enumModel = enumModel ?? new BGColoringModelCellEnum();
                enumModel.OnAfterDeserialize();
            }

            if (IsRelationMode)
            {
                relationModel = relationModel ?? new BGColoringModelCellRelation();
                relationModel.OnAfterDeserialize();
            }
        }

        //---------------------- Nested
        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class BGColoringModelEnumBased
        {
            public int Constant;
            public Color Color;
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class BGColoringModelRelationBased : BGColoringWithId
        {
            public string EntityId;
            public Color Color;
            public string Id => EntityId;
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class BGColoringModelCellEnum
        {
            [SerializeField] private List<BGColoringModelEnumBased> enumValues = new List<BGColoringModelEnumBased>();
            [SerializeField] private string enumFieldId;
            private readonly Dictionary<int, BGColoringModelEnumBased> id2Enum = new Dictionary<int, BGColoringModelEnumBased>();

            public string EnumFieldId
            {
                get => enumFieldId;
                set
                {
                    if (enumFieldId == value) return;
                    enumFieldId = value;
                    BGColoringSettings.MarkDirty();
                }
            }

            public void OnBeforeSerialize() => BGColoringModel.OnBeforeSerialize(ref enumValues, id2Enum);

            public void OnAfterDeserialize()
            {
                BGColoringModel.OnAfterDeserialize(enumValues, id2Enum, (BGColoringModelEnumBased t, out int i) =>
                {
                    i = t.Constant;
                    return true;
                });
            }

            public BGColoringModelEnumBased GetEnumSetting(Enum val) => id2Enum.TryGetValue((int)(object)val, out var result) ? result : default;

            public void RemoveEnumSetting(Enum val)
            {
                id2Enum.Remove((int)(object)val);
                BGColoringSettings.MarkDirty();
            }

            public BGColoringModelEnumBased EnsureEnumSetting(Enum val)
            {
                var result = GetEnumSetting(val);
                if (result != null) return result;
                BGColoringSettings.MarkDirty();
                result = new BGColoringModelEnumBased { Constant = (int)(object)val };
                id2Enum[result.Constant] = result;
                return result;
            }

            public void ForEachEnumSetting(Action<BGColoringModelEnumBased> action)
            {
                foreach (var pair in id2Enum) action(pair.Value);
            }
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class BGColoringModelCellRelation
        {
            [SerializeField] private List<BGColoringModelRelationBased> entityValues = new List<BGColoringModelRelationBased>();
            private readonly Dictionary<BGId, BGColoringModelRelationBased> id2Entity = new Dictionary<BGId, BGColoringModelRelationBased>();
            [SerializeField] private string relationFieldId;

            public string RelationFieldId
            {
                get => relationFieldId;
                set
                {
                    if (relationFieldId == value) return;
                    relationFieldId = value;
                    BGColoringSettings.MarkDirty();
                }
            }

            public void OnBeforeSerialize() => BGColoringModel.OnBeforeSerialize(ref entityValues, id2Entity);

            public void OnAfterDeserialize() => BGColoringModel.OnAfterDeserialize(entityValues, id2Entity);

            public BGColoringModelRelationBased GetRelationSetting(BGId entityId) => BGColoringModel.GetSettings(entityId, id2Entity);
            public void RemoveRelationSetting(BGId entityId) => BGColoringModel.RemoveSetting(entityId, id2Entity);

            public BGColoringModelRelationBased EnsureRelationSetting(BGId entityId) => BGColoringModel.EnsureSettings(entityId, id2Entity,
                () => new BGColoringModelRelationBased { EntityId = entityId.ToString() });

            public void ForEachRelationSetting(Action<BGColoringModelRelationBased> action)
            {
                foreach (var pair in id2Entity) action(pair.Value);
            }
        }      
        
        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class BGColoringModelCellGraph
        {
            [SerializeField] private string graph;

            public string Graph
            {
                get => graph;
                set
                {
                    if (graph == value) return;
                    graph = value;
                    BGColoringSettings.MarkDirty();
                }
            }
        }
    }
}