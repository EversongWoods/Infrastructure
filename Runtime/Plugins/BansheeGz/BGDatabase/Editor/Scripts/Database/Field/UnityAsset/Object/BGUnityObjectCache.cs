/*
<copyright file="BGUnityObjectCache.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    //copied from SpritesCache
    public class BGUnityObjectCache
    {
        private double Period = Random.Range(1.4f, 1.6f);
        private Dictionary<string, BGFieldManagerUnityObject.BGObjectWithAttributes> path2AssetResources = new Dictionary<string, BGFieldManagerUnityObject.BGObjectWithAttributes>();
        private Dictionary<string, BGFieldManagerUnityObject.BGObjectWithAttributes> path2AssetAddressables = new Dictionary<string, BGFieldManagerUnityObject.BGObjectWithAttributes>();
        private Dictionary<string, BGFieldManagerUnityObject.BGObjectWithAttributes> path2AssetOther = new Dictionary<string, BGFieldManagerUnityObject.BGObjectWithAttributes>();

        private double lastUpdated;

        internal bool Get(string fullPath, BGAssetLoaderA loader, out BGFieldManagerUnityObject.BGObjectWithAttributes result)
        {
            if (EditorApplication.timeSinceStartup > lastUpdated + Period) Clear();
            var dict = GetDict(loader);

            return dict.TryGetValue(fullPath, out result);
        }

        private Dictionary<string, BGFieldManagerUnityObject.BGObjectWithAttributes> GetDict(BGAssetLoaderA loader)
        {
            Dictionary<string, BGFieldManagerUnityObject.BGObjectWithAttributes> dict;
            switch (loader)
            {
                case BGAssetLoaderResources _:
                    dict = path2AssetResources;
                    break;
                case BGAssetLoaderAddressables _:
                    dict = path2AssetAddressables;
                    break;
                default:
                    dict = path2AssetOther;
                    break;
            }
            return dict;
        }

        private void Clear()
        {
            lastUpdated = EditorApplication.timeSinceStartup;
            path2AssetResources.Clear();
            path2AssetAddressables.Clear();
            path2AssetOther.Clear();
        }

        public void Add(BGAssetLoaderA loader, BGFieldUnityObject.AssetLocation location, Object parent, Object obj)
        {
            var dict = GetDict(loader);
            dict[location.FullPath] = new BGFieldManagerUnityObject.BGObjectWithAttributes(obj, parent, location);
        }
    }
}