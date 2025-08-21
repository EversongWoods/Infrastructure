/*
<copyright file="BGColoringModelFields.cs" company="Origine">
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
    public class BGColoringModelFields : ISerializationCallbackReceiver, BGColoringWithId
    {
        public string MetaId;
        [SerializeField] private List<BGColoringModelField> fields = new List<BGColoringModelField>();

        private readonly Dictionary<BGId, BGColoringModelField> id2Field = new Dictionary<BGId, BGColoringModelField>();
        public string Id => MetaId;
        public void OnBeforeSerialize() => BGColoringModel.OnBeforeSerialize(ref fields, id2Field);

        public void OnAfterDeserialize() => BGColoringModel.OnAfterDeserialize(fields, id2Field);

        public int CountFieldSettings => id2Field.Count;
        public BGColoringModelField GetFieldSetting(BGId fieldId) => BGColoringModel.GetSettings(fieldId, id2Field);

        public void RemoveFieldSetting(BGId fieldId) =>  BGColoringModel.RemoveSetting(fieldId, id2Field);

        public void ForEachFieldSetting(Action<BGColoringModelField> action)
        {
            foreach (var pair in id2Field) action(pair.Value);
        }
        public BGColoringModelField EnsureFieldSetting(BGId fieldId) =>
            BGColoringModel.EnsureSettings(fieldId, id2Field, () => new BGColoringModelField { FieldId = fieldId.ToString() });
    }
}