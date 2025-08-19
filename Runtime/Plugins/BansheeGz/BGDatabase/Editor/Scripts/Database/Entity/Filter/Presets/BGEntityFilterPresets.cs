/*
<copyright file="BGEntityFilterPresets.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGEntityFilterPresets
    {
        private readonly BGId metaId;
        private readonly List<BGFilterFunctionRoot> presets = new List<BGFilterFunctionRoot>();
        private int presetIndex;

        public BGFilterFunctionRoot Current
        {
            get
            {
                if (presetIndex <= 0 || presetIndex > presets.Count) return null;
                return presets[presetIndex - 1];
            }
        }

        public List<BGFilterFunctionRoot> Presets => presets;

        public int PresetIndex
        {
            get => presetIndex;
            set => presetIndex = value;
        }

        public BGId MetaId => metaId;

        public int Count => presets.Count;

        public BGEntityFilterPresets(BGId metaId)
        {
            this.metaId = metaId;
            Refresh();
        }

        public BGFilterFunctionRoot Get(int index)
        {
            return presets[index];
        }

        public void Refresh()
        {
            presets.Clear();
            var presetsAsStrings = BGSettingsEditor.Model.GetFilterPresets(metaId);
            if (presetsAsStrings != null)
                foreach (var presetsAsString in presetsAsStrings)
                    try
                    {
                        presets.Add(BGFilterFunctionRoot.FromJson(presetsAsString, metaId));
                    }
                    catch
                    {
                        //ignore
                    }

            if (presetIndex < 0 || presetIndex > presets.Count) presetIndex = 0;
        }

        public void Save()
        {
            var presetsAsStrings = new string[presets.Count];
            for (var i = 0; i < presets.Count; i++) presetsAsStrings[i] = presets[i].ToJson();

            BGSettingsEditor.Model.SetFilterPresets(metaId, presetsAsStrings);
        }

        public void Add(BGFilterFunctionRoot root)
        {
            presets.Add(root);
        }

        public void Remove(int index)
        {
            presets.RemoveAt(index);
        }
    }
}