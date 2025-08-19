/*
<copyright file="BGAssetBundlesUtil.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static partial class BGAssetBundlesUtil
    {
        private static readonly HashSet<string> Set = new HashSet<string>();
        public static bool BundlesLoaded;

        public static void LoadBundles()
        {
            if (BundlesLoaded || !BGRepo.Ok || EditorApplication.isPlaying) return;

            Set.Clear();
            ForEachFieldWithBundle((field, loader) =>
            {
                if (!Set.Add(loader.AssetBundle)) return;
                LoadBundle(loader.AssetBundle);
            });
            Set.Clear();
            BundlesLoaded = true;
        }

        public static bool LoadBundle(string bundle)
        {
            if (string.IsNullOrEmpty(bundle)) return false;
            if (AssetBundle.GetAllLoadedAssetBundles().Any(assetBundle => string.Equals(bundle, assetBundle.name))) return true;

            var guidList = AssetDatabase.FindAssets(bundle);
            if (guidList != null)
                foreach (var guid in guidList)
                {
                    var assetPath = AssetDatabase.GUIDToAssetPath(guid);
                    if (string.IsNullOrEmpty(assetPath)) continue;
                    var fileName = Path.GetFileNameWithoutExtension(assetPath);
                    if (!string.Equals(bundle, fileName)) continue;
                    assetPath = Path.Combine(Path.GetDirectoryName(assetPath), fileName);
                    var bundleAsset = AssetBundle.LoadFromFile(assetPath);

                    if (bundleAsset == null) continue;

                    return true;
                }

            return false;
        }

        public static void ForEachFieldWithBundle(Action<BGField, BGAssetLoaderAssetBundle> action)
        {
            var loaderOwnerType = typeof(BGAssetLoaderA.WithLoaderI);
            var loaderType = typeof(BGAssetLoaderAssetBundle);

            BGRepo.I.ForEachField(field =>
            {
                var loaderOwner = (BGAssetLoaderA.WithLoaderI)field;
                if (loaderOwner.AssetLoader.GetType() != loaderType) return;

                var loader = (BGAssetLoaderAssetBundle)loaderOwner.AssetLoader;
                action(field, loader);
            }, field => loaderOwnerType.IsInstanceOfType(field));
        }
    }
}