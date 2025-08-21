/*
<copyright file="BGAssetLoaderManagerAddressablesDelegate.cs" company="Origine">
    Copyright (c) 2018-2020 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    [BGPlugin(Version = "1.5")]
    public class BGAssetLoaderManagerAddressablesDelegate : BGAssetLoaderManagerAddressables.BGAssetLoaderManagerDelegate
    {
        private static readonly SubAssetsCache cache = new SubAssetsCache();

        public void ChosePath(BGAssetLoaderA loader, string extensions, Action<string> newPathAction)
        {
            BGEditorUtility.OpenFileInProject("Choose addressable asset", BGEditorPrefs.AssetDirectory, extensions, s =>
            {
                BGEditorPrefs.AssetDirectory = s;

                var relativePath = BGEditorUtility.GetRelativePath(s);

                var asset = AssetDatabase.LoadAssetAtPath<Object>(relativePath);
                BGEditorUtility.ExitIf(asset == null, "Can not load asset at path $", relativePath);

                BGEditorUtility.ExitIf(!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(asset, out var guid, out long _), "Can not find asset GUID for path", relativePath);

                var settings = AddressableAssetSettingsDefaultObject.Settings;

                BGEditorUtility.ExitIf(settings == null, "There are no addressables settings in the project! Default location is [Assets/AddressableAssetsData/AddressableAssetSettings]");

                var entry = Find(guid);
                BGEditorUtility.ExitIf(entry == null, "Asset is not addressable!");

                newPathAction(loader is BGAssetLoaderAddressablesByGuid ? entry.guid : entry.address);

                if (BGRepoWindow.Active) BGRepoWindow.Instance.Repaint();
            });
        }

        public string ResolvePath(BGAssetLoaderA assetLoader, Object obj)
        {
            var assetPath = AssetDatabase.GetAssetPath(obj);
            BGException.ThrowIf(assetPath == null, "Can not find asset path $", obj);
            var guid = AssetDatabase.AssetPathToGUID(assetPath);
            BGException.ThrowIf(guid == null, "Can not find asset guid: $" + assetPath);

            var settings = AddressableAssetSettingsDefaultObject.Settings;
            BGException.ThrowIf(settings == null, "There is no addressables setting in the project");
            
            var assetEntry = Find(guid);
            BGException.ThrowIf(assetEntry == null, "Asset is not addressable!");

            return assetLoader is BGAssetLoaderAddressablesByGuid ? guid : assetEntry.address;
        }

        public T TryToLoad<T>(string path) where T : Object
        {
            if (string.IsNullOrEmpty(path)) return null;

            var entry = Find(path);
            if (entry == null) return null;
            var assetPath = AssetDatabase.GUIDToAssetPath(entry.guid);
            if (assetPath == null) return null;

            var result = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            return result;
        }

        public T[] TryToLoadAll<T>(string path) where T : Object
        {
            if (string.IsNullOrEmpty(path)) return null;
            var entry = Find(path);
            if (entry == null) return null;
            var assetPath = AssetDatabase.GUIDToAssetPath(entry.guid);
            if (assetPath == null) return null;

            var allAssets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            if (allAssets == null || allAssets.Length == 0) return null;
            var result = allAssets.OfType<T>().ToArray();

            return result.Length == 0 ? null : result.ToArray();
        }

        // private static AddressableAssetEntry FindByGuid(string guid) => Find(guid);

        public static AddressableAssetEntry Find(string path)
        {
            var settings = AddressableAssetSettingsDefaultObject.GetSettings(false);
            if (settings == null) return null;

            var useGuid = Guid.TryParse(path, out _);
            
            //Step 1 use cache with subassets (subassets are added automatically under folders)
            var cachedEntry = GetFromCache(useGuid, path);
            if (cachedEntry != null) return cachedEntry;


            //Step 2 search (by entries)
            if (useGuid)
            {
                var entry = settings.FindAssetEntry(path);
                if (entry != null)
                {
                    cache.AddGuid(path, entry);
                    return entry;
                }
            }
            else
            {
                var groups = settings.groups;
                if (groups == null) return null;
                foreach (var assetGroup in groups)
                {
                    var entries = assetGroup.entries;
                    if (entries == null) continue;
                    foreach (var entry in entries)
                    {
                        if (!string.Equals(entry.address, path)) continue;
                        cache.AddAddress(path, entry);
                        return entry;
                    }
                }
            }
            return null;
        }

        private static AddressableAssetEntry GetFromCache(bool useGuid, string path) => useGuid ? cache.GetByGuid(path) : cache.GetByAddress(path);

        public static void UpdateCache() => cache.ForceUpdate();

        /// <summary>
        /// retrieving subassets (assets under folders) is super slow, so we need this cache
        /// Cache updating strategy- cache is updated if any of the following 4 events happen:
        /// 1) Cache is missed- value was requested but it was not inside cache
        /// 2) Entry was found inside cache- but AssetDatabase was not able to find the asset
        /// 3) addressables settings are modified
        /// 4) assets are imported/moved/created
        /// </summary>
        private class SubAssetsCache //: AssetPostprocessor // UnityEditor.AssetModificationProcessor
        {
            //3 seconds period   
            private readonly Dictionary<string, AddressableAssetEntry> guid2entry = new Dictionary<string, AddressableAssetEntry>();
            private readonly Dictionary<string, AddressableAssetEntry> address2entry = new Dictionary<string, AddressableAssetEntry>();
            private readonly List<AddressableAssetEntry> subAssets = new List<AddressableAssetEntry>();

            //entry was found inside cache- but AssetDatabase was not able to find the actual asset 
            public bool cacheObsolete = true;

            private bool ShouldRun => cacheObsolete;


            public AddressableAssetEntry GetByGuid(string guid)
            {
                Update();
                return guid2entry.TryGetValue(guid, out var result) ? result : null;
            }

            public AddressableAssetEntry GetByAddress(string address)
            {
                Update();
                return address2entry.TryGetValue(address, out var result) ? result : null;
            }

            private void Update()
            {
                if (!ShouldRun) return;

                ForceUpdate();
            }

            public void ForceUpdate()
            {
                cacheObsolete = false;
                guid2entry.Clear();
                address2entry.Clear();

                var settings = AddressableAssetSettingsDefaultObject.GetSettings(false);
                if (settings == null) return;

                // settings.OnModification -= OnModification;
                // settings.OnModification += OnModification;

                subAssets.Clear();

                //!!! this call is super expensive !!!
                settings.GetAllAssets(subAssets, false);

                foreach (var entry in subAssets)
                {
                    if (entry.address == null || entry.guid == null) continue;
                    guid2entry[entry.guid] = entry;
                    address2entry[entry.address] = entry;
                }
            }
            public void AddGuid(string guid, AddressableAssetEntry entry) => guid2entry[guid] = entry;
            public void AddAddress(string address, AddressableAssetEntry entry) => address2entry[address] = entry;

            /*
            private void OnModification(AddressableAssetSettings arg1, AddressableAssetSettings.ModificationEvent arg2, object arg3)
            {
                cache.cacheObsolete = true;
            }

            //======================== AssetPostprocessor
            private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
            {
                cache.cacheObsolete = true;
            }
            */

            /*
            //======================== AssetModificationProcessor
            private static void OnWillCreateAsset(string assetName)
            {
                cache.cacheMissed = true;
            }

            private static AssetMoveResult OnWillMoveAsset(string sourcePath, string destinationPath)
            {
                cache.cacheMissed = true;
                return AssetMoveResult.DidNotMove;
            }
        */
        }
    }
}