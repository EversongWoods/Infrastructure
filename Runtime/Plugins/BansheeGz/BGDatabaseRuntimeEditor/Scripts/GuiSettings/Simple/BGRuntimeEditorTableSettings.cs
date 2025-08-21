/*
<copyright file="BGTableSettings.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public class BGRuntimeEditorTableSettings
    {
        public event Action OnChange;
        
        private readonly Dictionary<BGId, BGRuntimeEditorMetaSettings> id2meta = new Dictionary<BGId, BGRuntimeEditorMetaSettings>();

        public int CountMetas => id2meta.Count;

        public void FireOnChange()
        {
            OnChange?.Invoke();
        }
        
        public BGRuntimeEditorMetaSettings Get(BGId metaId)
        {
            BGRuntimeEditorMetaSettings state;
            if (!id2meta.TryGetValue(metaId, out state)) return null;
            return state;
        }

        public BGRuntimeEditorMetaSettings Ensure(BGId metaId)
        {
            var result = Get(metaId);
            if (result != null) return result;
            result = new BGRuntimeEditorMetaSettings();
            id2meta.Add(metaId, result);
            return result;
        }

        public void Set(BGId metaId, BGRuntimeEditorMetaSettings settings)
        {
            if (settings == null || (settings.State == BGRuntimeEditorItemStateEnum.Enabled && settings.FieldCount == 0)) id2meta.Remove(metaId);
            else id2meta[metaId] = settings;
        }

        //====================================================================================
        //                        Serialization
        //====================================================================================
        public void From(byte[] config)
        {
            id2meta.Clear();
            if (config == null || config.Length < 5) return;
            var reader = new BGBinaryReader(config);
            var version = reader.ReadInt();
            switch (version)
            {
                case 1:
                {
                    reader.ReadArray(() =>
                    {
                        var metaId = reader.ReadId();
                        var metaState = (BGRuntimeEditorItemStateEnum) reader.ReadByte();
                        var metaSettings = new BGRuntimeEditorMetaSettings() {State = metaState};
                        reader.ReadArray(() =>
                        {
                            var fieldId = reader.ReadId();
                            var fieldState = (BGRuntimeEditorItemStateEnum) reader.ReadByte();
                            metaSettings.Set(fieldId, new BGRuntimeEditorFieldSettings() {State = fieldState});
                        });
                        id2meta[metaId] = metaSettings;
                    });
                    break;
                }
                default:
                {
                    throw new Exception("can not deserialize BGRuntimeEditorTableSettings: unknown version " + version);
                }
            }
        }

        public byte[] To()
        {
            Trim();
            if (id2meta.Count == 0) return null;

            var writer = new BGBinaryWriter(512);
            //version
            writer.AddInt(1);
            writer.AddArray(() =>
            {
                foreach (var pair in id2meta)
                {
                    writer.AddId(pair.Key);
                    var metaConfig = pair.Value;
                    writer.AddByte((byte) metaConfig.State);
                    writer.AddArray(() =>
                    {
                        metaConfig.ForEach((fieldId, fieldSetting) =>
                        {
                            writer.AddId(fieldId);
                            writer.AddByte((byte) fieldSetting.State);
                        });
                    }, metaConfig.FieldCount);
                }
            }, id2meta.Count);
            return writer.ToArray();
        }

        private void Trim()
        {
            if (id2meta.Count == 0) return;
            if (!BGRepo.Ok) return;

            var toRemoveMeta = new List<BGId>();
            foreach (var pair in id2meta)
            {
                var metaId = pair.Key;
                var metaSettings = pair.Value;

                if (metaSettings.FieldCount == 0 && metaSettings.State == BGRuntimeEditorItemStateEnum.Enabled) toRemoveMeta.Add(metaId);
                else
                {
                    var meta = BGRepo.I.GetMeta(metaId);
                    if (meta == null) toRemoveMeta.Add(metaId);
                    else
                    {
                        List<BGId> toRemoveFields = null;
                        metaSettings.ForEach((id, settings) =>
                        {
                            if (!meta.HasField(id))
                            {
                                toRemoveFields = toRemoveFields ?? new List<BGId>();
                                toRemoveFields.Add(id);
                            }
                        });
                        if (toRemoveFields != null)
                        {
                            foreach (var removeField in toRemoveFields) metaSettings.Set(removeField, null);
                        }
                    }
                }
            }

            if (toRemoveMeta.Count != 0)
            {
                foreach (var id in toRemoveMeta) id2meta.Remove(id);
            }
        }
    }
}