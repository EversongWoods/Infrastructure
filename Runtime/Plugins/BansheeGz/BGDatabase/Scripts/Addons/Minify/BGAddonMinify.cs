/*
<copyright file="BGAddonDiagram.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Let you exclude tables/fields from runtime database. Triggers on build started event. 
    /// See  <a href="http://www.Origine.com/BGDatabase/Addons/Minify/">this link</a> for more details.
    /// </summary>
    [AddonDescriptor(Name = "Minify", ManagerType = "Origine.BGDatabase.Editor.BGAddonManagerMinify")]
    public class BGAddonMinify : BGAddon
    {
        private readonly BGAddonMinifySettings settings;

        private bool disableTemporarily;

        /// <summary>
        /// Disable addon temporarily 
        /// </summary>
        public bool DisableTemporarily
        {
            get => disableTemporarily;
            set
            {
                if (disableTemporarily == value) return;
                disableTemporarily = value;
                FireChange();
            }
        }
        private bool emulateBuild;

        /// <summary>
        /// Disable addon temporarily 
        /// </summary>
        public bool EmulateBuild
        {
            get => emulateBuild;
            set
            {
                if (emulateBuild == value) return;
                emulateBuild = value;
                FireChange();
            }
        }
    
        public BGAddonMinifySettings Settings => settings;

        public BGAddonMinify() => settings = new BGAddonMinifySettings(this);
        //================================================================================================
        //                                              Methods
        //================================================================================================

        public override BGAddon CloneTo(BGRepo repo)
        {
            var clone = new BGAddonMinify();
            settings.CopyTo(clone.settings);
            clone.disableTemporarily = disableTemporarily;
            clone.emulateBuild = emulateBuild;
            return clone;
        }

        public bool IsMetaIncluded(BGMetaEntity meta) => settings.GetExclusionReason(meta) == null;
        public string GetExclusionReason(BGMetaEntity meta) => settings.GetExclusionReason(meta);

        public bool IsFieldIncluded(BGField field) => settings.GetExclusionReason(field) == null;
        public string GetExclusionReason(BGField field) => settings.GetExclusionReason(field);

        public bool IsKeyIncluded(BGKey key) => settings.IsKeyIncluded(key);
        public bool IsIndexIncluded(BGIndex key) => settings.IsIndexIncluded(key);

        //================================================================================================
        //                                              Configuration
        //================================================================================================

        /// <inheritdoc />
        public override string ConfigToString()
        {
            var configToString = JsonUtility.ToJson(new JsonSettings
            {
                settings = settings,
                disableTemporarily = disableTemporarily,
                emulateBuild = emulateBuild,
            });
            return configToString;
        }

        /// <inheritdoc />
        public override void ConfigFromString(string config)
        {
            var fromJson = JsonUtility.FromJson<JsonSettings>(config);
            fromJson.settings.CopyTo(settings);
            disableTemporarily = fromJson.disableTemporarily;
            emulateBuild = fromJson.emulateBuild;
        }

        [Serializable]
        private class JsonSettings
        {
            public BGAddonMinifySettings settings;
            public bool disableTemporarily;
            public bool emulateBuild;
        }

        /// <inheritdoc />
        public override byte[] ConfigToBytes()
        {
            var writer = new BGBinaryWriter(32);

            //version
            writer.AddInt(1);

            //fields
            settings.ToBytes(writer);

            //flags
            writer.AddBool(disableTemporarily);
            writer.AddBool(emulateBuild);

            return writer.ToArray();
        }

        /// <inheritdoc />
        public override void ConfigFromBytes(ArraySegment<byte> config)
        {
            var reader = new BGBinaryReader(config);
            var version = reader.ReadInt();
            switch (version)
            {
                case 1:
                {
                    settings.FromBytes(reader);

                    disableTemporarily = reader.ReadBool();
                    emulateBuild = reader.ReadBool();

                    break;
                }
                default:
                {
                    throw new BGException("Unknown version: $", version);
                }
            }
        }

        public override int OnMainDatabaseLoadOrder => 2048;
        public override void OnMainDatabaseLoad()
        {
            if (!Application.isPlaying || !Application.isEditor || disableTemporarily || !emulateBuild) return;
            //simulate build
            Minify();
        }

        public void Minify()
        {
            //remove
            var metasToRemove = new List<BGMetaEntity>();
            Repo.ForEachMeta(meta => metasToRemove.Add(meta), meta => !IsMetaIncluded(meta));
            foreach (var meta in metasToRemove) meta.Delete();

            Repo.ForEachMeta(meta =>
            {
                var keysToRemove = new List<BGKey>();
                meta.ForEachKey(key => keysToRemove.Add(key), key => !IsKeyIncluded(key));
                foreach (var key in keysToRemove) key.Delete();

                var indexesToRemove = new List<BGIndex>();
                meta.ForEachIndex(index => indexesToRemove.Add(index), index => !IsIndexIncluded(index));
                foreach (var index in indexesToRemove) index.Delete();

                var fieldsToRemove = new List<BGField>();
                meta.ForEachField(field => fieldsToRemove.Add(field), field => !IsFieldIncluded(field));
                foreach (var field in fieldsToRemove) field.Delete();
            });

        }
    }
}