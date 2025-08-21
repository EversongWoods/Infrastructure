/*
<copyright file="BGRuntimeEditorMetaSettings.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;


namespace Origine.BGDatabase
{
    public class BGRuntimeEditorMetaSettings
    {
        private BGRuntimeEditorItemStateEnum state;
        private readonly Dictionary<BGId, BGRuntimeEditorFieldSettings> field2State = new Dictionary<BGId, BGRuntimeEditorFieldSettings>();

        public int FieldCount
        {
            get { return field2State.Count; }
        }

        public BGRuntimeEditorItemStateEnum State
        {
            get => state;
            set => state = value;
        }

        public void ForEach(Action<BGId, BGRuntimeEditorFieldSettings> action)
        {
            foreach (var pair in field2State)
            {
                action(pair.Key, pair.Value);
            }
        }

        public BGRuntimeEditorFieldSettings Get(BGId fieldId)
        {
            BGRuntimeEditorFieldSettings fieldSettings;
            if (!field2State.TryGetValue(fieldId, out fieldSettings)) return null;
            return fieldSettings;
        }

        public void Set(BGId fieldId, BGRuntimeEditorFieldSettings settings)
        {
            if (settings == null || settings.State == BGRuntimeEditorItemStateEnum.Enabled) field2State.Remove(fieldId);
            else field2State[fieldId] = settings;
        }

        public BGRuntimeEditorFieldSettings Ensure(BGId fieldId)
        {
            var result = Get(fieldId);
            if (result != null) return result;
            result = new BGRuntimeEditorFieldSettings();
            field2State.Add(fieldId, result);
            return result;
        }
    }
}