/*
<copyright file="BGAssetLoaderManagerAssetBundle.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public partial class BGAssetLoaderManagerAssetBundle : BGAssetLoaderManagerA
    {
        public override void Edit(BGAssetLoaderA loader)
        {
            var typed = (BGAssetLoaderAssetBundle)loader;

            var bundles = AssetDatabase.GetAllAssetBundleNames();
            if (bundles == null || bundles.Length == 0) BGEditorUtility.Label("There are no asset bundles in the project");
            else
            {
                var index = Array.FindIndex(bundles, s => string.Equals(s, typed.AssetBundle));
                if (index == -1)
                {
                    var list = new List<string>(bundles);
                    list.Insert(0, typed.AssetBundle + "[not found]");
                    bundles = list.ToArray();
                    index = 0;
                }

                var newIndex = EditorGUILayout.Popup("AssetBundle", index, bundles, BGStyle.Editor_MiniPopup);
                if (index != newIndex) typed.AssetBundle = bundles[newIndex];
            }
        }

        public override void BeforeEdit(BGAssetLoaderA loader)
        {
            BGAssetBundlesUtil.LoadBundles();
        }

        public override void ChosePath(BGAssetLoaderA loader, string extensions, Action<string> newPathAction)
        {
            BGEditorUtility.OpenFileInProject("Choose file included in AssetBundle", BGEditorPrefs.AssetDirectory, extensions, s =>
            {
                BGEditorPrefs.AssetDirectory = s;

                var path = BGEditorUtility.GetRelativePath(s);

                var bundleName = AssetDatabase.GetImplicitAssetBundleName(path);
                BGEditorUtility.ExitIf(string.IsNullOrEmpty(bundleName), "There is no bundle associated with this asset");

                var typed = (BGAssetLoaderAssetBundle)loader;
                BGEditorUtility.ExitIf(!string.Equals(bundleName, typed.AssetBundle), "This asset is included into another assetbundle. Expected assetbundle is $, actual is $",
                    typed.AssetBundle, bundleName);

                var name = Path.GetFileNameWithoutExtension(path);
                newPathAction(name);
                BGRepoWindow.RepaintInstance();
            });
        }

        public override string ResolvePath(BGAssetLoaderA loader, Object obj)
        {
            var path = AssetDatabase.GetAssetPath(obj);
            BGException.ThrowIf(path == null, "Can not find path for asset", obj);

            var bundleName = AssetDatabase.GetImplicitAssetBundleName(path);
            BGException.ThrowIf(string.IsNullOrEmpty(bundleName), "Asset is not included to any asset bundle", obj);

            var typed = (BGAssetLoaderAssetBundle)loader;
            BGException.ThrowIf(!string.Equals(bundleName, typed.AssetBundle), "This asset is included into another assetbundle. Expected assetbundle is $, actual is $", typed.AssetBundle,
                bundleName);

            var name = Path.GetFileNameWithoutExtension(path);

            return name;
        }
    }
}