/*
<copyright file="BGMetaTableSettingsModel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Reflection;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public partial class BGMetaTableSettingsModel
    {
        public float WidthId = 40;
        public float WidthName = 100;

        public bool FilterEnabled;
        public string Filter;

        public string NameField;

        public string SortFieldId;
        public bool SortFieldOrder;

        // public bool Pinned;

        [NonSerialized] private BGId nameFieldId;

        public float RowHeight = BGEditorUtility.MinRowHeight;

        public int ActivePreset = -1;
        //columns presets
        public List<ColumnsPreset> CP = new List<ColumnsPreset>();
        
        public BGId NameFieldId
        {
            get
            {
                if (!nameFieldId.IsEmpty) return nameFieldId;
                if (NameField == null || NameField.Length != 22) return BGId.Empty;
                nameFieldId = BGId.Parse(NameField);
                return nameFieldId;
            }
            set
            {
                NameField = value.IsEmpty ? null : value.ToString();
                nameFieldId = value;
            }
        }

        public BGSettingsEditorModel.HashtableId2Float Id2Width = new BGSettingsEditorModel.HashtableId2Float();
        [Obsolete("HiddenColumns")]
        public BGIdList HiddenFields = new BGIdList();

        public List<string> HiddenColumns = new List<string>();
        public List<string> OrderFields = new List<string>();
        public List<string> PinnedColumns = new List<string>();

        public string[] FilterPresets;

        //advanced entity chooser filter
        public bool ACF;

        public float GetColumnWidth(BGId fieldId, float defaultValue = 100) => BGUtil.Get(Id2Width, fieldId, defaultValue);

        public void SetColumnWidth(BGId fieldId, float value)
        {
            Id2Width[fieldId] = value;
            BGSettingsEditor.FireChange();
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class ColumnsPreset
        {
            public string Name;
            public List<string> HiddenColumns = new List<string>();
            public List<string> OrderFields = new List<string>();
            public List<string> PinnedColumns = new List<string>();

        }
    }
}