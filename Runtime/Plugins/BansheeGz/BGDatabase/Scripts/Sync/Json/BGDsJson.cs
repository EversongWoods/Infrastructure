/*
<copyright file="BGDsJson.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

//DO NOT CHANGE NAMESPACE! we are stuck here because class is stored inside settings

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// Data source for JSON format
    /// </summary>
    [Descriptor(Name = "Json", SupportSettings = false)]
    public partial class BGDsJson : BGDsFileBased, BGJson.MetaFilter
    {
        /// <inheritdoc/>
        public override bool RequireMergeSettings => false;

        public BGJsonFormatEnum Format;
        public BGJsonTransferModeEnum Mode;
        public BGJsonDefaultInclusionEnum Inclusion;
        
        private readonly Dictionary<BGId, MetaSettings> id2Meta = new BGIdDictionary<MetaSettings>();
        
        public MetaSettings GetMetaSettings(BGId id) => id2Meta.TryGetValue(id, out var settings) ? settings : null;
        
        public MetaSettings EnsureMetaSettings(BGId id)
        {
            var settings = GetMetaSettings(id);
            if(settings!=null) return settings;
            settings = new MetaSettings { Id = id.ToString() };
            id2Meta[id] = settings;
            return settings;
        }
        
        public bool IsMetaIncluded(BGId id)
        {
            var settings = GetMetaSettings(id);
            if(settings!=null) return settings.Included;
            return Inclusion == BGJsonDefaultInclusionEnum.AllIncluded;
        }

        public void RemoveMetaSettings(BGId id) => id2Meta.Remove(id);
        
        /// <inheritdoc/>
        public override string ConfigToString()
        {
            var settings = new Settings
            {
                Path = Path,
                ActionsType = ActionsType,
                Format = Format,
                Mode = Mode,
                Inclusion = Inclusion,
            };
            foreach (var pair in id2Meta) settings.Metas.Add(pair.Value);
            return JsonUtility.ToJson(settings);
        }

        /// <inheritdoc/>
        public override void ConfigFromString(string config)
        {
            var settings = JsonUtility.FromJson<Settings>(config);
            Path = settings.Path;
            ActionsType = settings.ActionsType;
            Format = settings.Format;
            Mode = settings.Mode;
            Inclusion = settings.Inclusion;
            
            id2Meta.Clear();
            foreach (var meta in settings.Metas)
            {
                if(BGId.TryParse(meta.Id, out var id)) id2Meta[id] = meta;
            }
        }

        
        [Serializable]
        protected class Settings : BGDsFileBased.Settings 
        {
            public BGJsonFormatEnum Format;
            public BGJsonTransferModeEnum Mode;
            public BGJsonDefaultInclusionEnum Inclusion;
            
            public List<MetaSettings> Metas = new List<MetaSettings>();
        }

        [Serializable]
        public class MetaSettings
        {
            public string Id;
            public bool Included;
        }
    }
}