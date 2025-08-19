/*
<copyright file="BGAddonSaveLoad.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Saving/Loading addon. Use this addon to save/load data during play session.
    /// See  <a href="http://www.Origine.com/BGDatabase/Addons/CodeGeneration/">this link</a> for more details.
    /// </summary>
    [AddonDescriptor(Name = "SaveLoad", ManagerType = "Origine.BGDatabase.Editor.BGAddonManagerSaveLoad")]
    public partial class BGAddonSaveLoad : BGAddon
    {
        private BGMergeSettingsEntity mergeSettings = new BGMergeSettingsEntity();

        /// <summary>
        /// Setting to use while saving/loading
        /// </summary>
        public BGMergeSettingsEntity MergeSettings => mergeSettings;

        public BGAddonSaveLoad()
        {
            mergeSettings.OnChange += SettingsChanged;
        }

        //================================================================================================
        //                                              Configuration
        //================================================================================================

        /// <inheritdoc />
        public override string ConfigToString()
        {
            var configToString = JsonUtility.ToJson(new Settings { MergeSettings = mergeSettings });
            return configToString;
        }

        /// <inheritdoc />
        public override void ConfigFromString(string config)
        {
            var fromJson = JsonUtility.FromJson<Settings>(config);
            mergeSettings = fromJson.MergeSettings;
            mergeSettings.OnChange += SettingsChanged;
        }

        [Serializable]
        private class Settings
        {
            public BGMergeSettingsEntity MergeSettings = new BGMergeSettingsEntity();
        }

        /// <inheritdoc />
        public override byte[] ConfigToBytes()
        {
            var configToBytes = mergeSettings.ConfigToBytes();
            var writer = new BGBinaryWriter(4 + BGBinaryWriter.GetBytesCount(configToBytes));

            //version
            writer.AddInt(1);

            //fields
            writer.AddByteArray(configToBytes);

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
                    mergeSettings.ConfigFromBytes(reader.ReadByteArray());
                    break;
                }
                default:
                {
                    throw new BGException("Unknown version: $", version);
                }
            }
        }

        //================================================================================================
        //                                              Methods
        //================================================================================================
        /// <inheritdoc />
        public override BGAddon CloneTo(BGRepo repo)
        {
            var clone = new BGAddonSaveLoad
            {
                Repo = repo,
                mergeSettings = (BGMergeSettingsEntity)mergeSettings.Clone()
            };
            clone.mergeSettings.OnChange += clone.SettingsChanged;
            return clone;
        }

        //fire settings change event
        private void SettingsChanged()
        {
            FireChange();
        }

        //check if save-load data should be encrypted
        private void CheckEncryption(BGRepo saveRepo)
        {
            var settingsAddon = Repo.Addons.Get<BGAddonSettings>();
            if (settingsAddon == null) return;
            if (string.IsNullOrEmpty(settingsAddon.EncryptorType)) return;
            var encryptor = settingsAddon.Encryptor;
            if (encryptor == null) return;
            saveRepo.Addons.Add(new BGAddonSettings
            {
                EncryptorType = settingsAddon.EncryptorType,
                EncryptorConfig = settingsAddon.EncryptorConfig
            });
        }

        //================================================================================================
        //                                              Saving Loading
        //================================================================================================

        /// <summary>
        /// Serialize current database state as byte array, using save/load merge setting
        /// </summary>
        public byte[] Save()
        {
            BGMainThreadRunner.EnsureMainThread("SaveLoad add-on should be run on main thread");
            //fire event
            var receivers = BGInterfaceFinder.FindObjects<BeforeSaveReciever>(true);
            if (receivers != null)
                for (var i = 0; i < receivers.Count; i++)
                    try
                    {
                        receivers[i].OnBeforeSave();
                    }
                    catch (Exception e)
                    {
                        Debug.LogException(e);
                    }


            //mt addon
            var mtAddon = Repo.Addons.Get<BGAddonMT>();
            if (mtAddon != null && mtAddon.MergeOnSave) mtAddon.Merge();

            //save
            var saveRepo = mergeSettings.NewRepo(Repo, true);
            CheckEncryption(saveRepo);
            return new BGRepoBinary().Write(saveRepo);
        }

        /// <summary>
        /// restore database state from byte array, using save/load merge setting
        /// </summary>
        public void Load(byte[] data)
        {
            BGMainThreadRunner.EnsureMainThread("SaveLoad add-on should be run on main thread");
            events?.BeforeLoad();
            //load
            BGRepo.Load();
            var loadedRepo = new BGRepoBinary().Read(data);
            new BGMergerEntity(null, loadedRepo, Repo, mergeSettings).Merge();

            //fire events
            var receivers = BGInterfaceFinder.FindObjects<AfterLoadReciever>();
            if (receivers != null)
                for (var i = 0; i < receivers.Count; i++)
                {
                    try
                    {
                        receivers[i].OnAfterLoad();
                    }
                    catch (Exception e)
                    {
                        Debug.LogException(e);
                    }
                }

            if (events != null)
            {
                var addonSaveLoad = Repo.Addons.Get<BGAddonSaveLoad>();
                addonSaveLoad.events = events;
                events.Addon = addonSaveLoad;
                events.AfterLoad();
                events = null;
            }
        }

        //================================================================================================
        //                                              Events
        //================================================================================================
        private BGSaveLoadEventsManager events;
        /// <summary>
        /// Add entity listener
        /// </summary>
        public void AddEntityListener(BGEntityPointer pointer, EventHandler<BGSaveLoadEventArgsEntityChanged> handler)
        {
            if (pointer == null) throw new Exception("entity pointer can not be null");
            events = events ?? new BGSaveLoadEventsManager(this);
            events.Add(pointer, handler);
        }
        /// <summary>
        /// Remove entity listener
        /// </summary>
        public void RemoveEntityListener(BGEntityPointer pointer , EventHandler<BGSaveLoadEventArgsEntityChanged> handler)
        {
            if (pointer == null) throw new Exception("entity pointer can not be null");
            if (events == null) return;
            events.Remove(pointer, handler);
        }
        /// <summary>
        /// Add cell listener
        /// </summary>
        public void AddCellListener(BGCellPointer pointer, EventHandler<BGSaveLoadEventArgsCellChanged> handler)
        {
            if (pointer == null) throw new Exception("cell pointer can not be null");
            events = events ?? new BGSaveLoadEventsManager(this);
            events.Add(pointer, handler);
        }
        /// <summary>
        /// Remove cell listener
        /// </summary>
        public void RemoveCellListener(BGCellPointer pointer , EventHandler<BGSaveLoadEventArgsCellChanged> handler)
        {
            if (pointer == null) throw new Exception("cell pointer can not be null");
            if (events == null) return;
            events.Remove(pointer, handler);
        }
        //================================================================================================
        //                                              Interfaces
        //================================================================================================

        /// <summary>
        /// Implement this interface in your MonoBehaviour inherited class, if you want to receive messages before saving
        /// </summary>
        public interface BeforeSaveReciever
        {
            void OnBeforeSave();
        }

        /// <summary>
        /// Implement this interface in your MonoBehaviour inherited class, if you want to receive messages after loading
        /// </summary>
        public interface AfterLoadReciever
        {
            void OnAfterLoad();
        }
    }
}