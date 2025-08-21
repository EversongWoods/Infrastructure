/*
<copyright file="BGAssetLoaderManagerAddressables.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGAssetLoaderManagerAddressables : BGAssetLoaderManagerA
    {
        private static BGAssetLoaderManagerDelegate delegateManager;
        private static bool loaderDelegateLoadAttempted;

        private const string delegateClass = "Origine.BGDatabase.Editor.BGAssetLoaderManagerAddressablesDelegate";
        private const string noDelegate = "Can not load delegate manager with class" + delegateClass;


        private static bool WarningShown;

        public static BGAssetLoaderManagerDelegate DelegateManager
        {
            get
            {
                EnsureDelegate(false);
                return delegateManager;
            }
        }

        public override void BeforeEdit(BGAssetLoaderA loader)
        {
            if (BGAssetLoaderAddressables.LoaderDelegate == null && !WarningShown)
            {
                WarningShown = true;
                BGEditorUtility.Exit("Your BGDatabase Addressables plug-in is not installed or outdated. Please download the latest version at www.Origine.com/BGDatabase/Downloads/");
            }
        }

        public override T TryToLoad<T>(string path, BGAssetLoaderA loader)
        {
            EnsureDelegate(false);
            return delegateManager?.TryToLoad<T>(path);
        }

        public override T[] TryToLoadAll<T>(string path, BGAssetLoaderA loader)
        {
            EnsureDelegate(false);
            return delegateManager?.TryToLoadAll<T>(path);
        }

        public override void ChosePath(BGAssetLoaderA loader, string extensions, Action<string> newPathAction)
        {
            EnsureDelegate(false);
            BGEditorUtility.ExitIf(delegateManager == null, noDelegate);
            delegateManager.ChosePath(loader, extensions, newPathAction);
        }

        public override string ResolvePath(BGAssetLoaderA assetLoader, Object obj)
        {
            EnsureDelegate(true);
            return delegateManager.ResolvePath(assetLoader, obj);
        }

        public override string GetButtonValue(string path, Object value, BGAssetLoaderA loader)
        {
            if (!string.IsNullOrEmpty(path) && "AddressablesByGuid".Equals(loader.Name))
            {
                var result = AssetDatabase.GUIDToAssetPath(path);
                if (!string.IsNullOrEmpty(result)) path = result;
            }

            return base.GetButtonValue(path, value, loader);
        }

        private static void EnsureDelegate(bool throwException)
        {
            if (delegateManager == null && !loaderDelegateLoadAttempted)
            {
                loaderDelegateLoadAttempted = true;
                try
                {
                    delegateManager = BGUtil.Create<BGAssetLoaderManagerDelegate>(delegateClass, false);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }

                if (delegateManager == null) Debug.Log(BGAssetLoaderAddressables.NoPluginWarning);
            }

            if (delegateManager != null) return;

            if (throwException) throw new Exception(noDelegate);
        }

        public interface BGAssetLoaderManagerDelegate
        {
            void ChosePath(BGAssetLoaderA loader, string extensions, Action<string> newPathAction);
            string ResolvePath(BGAssetLoaderA assetLoader, Object obj);
            T TryToLoad<T>(string path) where T : Object;
            T[] TryToLoadAll<T>(string path) where T : Object;
        }

        public static void UpdateCache()
        {
            var addressablesDelegate = DelegateManager;
            if (addressablesDelegate == null) throw new BGException("Addressables plugin is not installed or outdated");
            var method = addressablesDelegate.GetType().GetMethod("UpdateCache", BindingFlags.Public | BindingFlags.Static);
            if (method == null) throw new BGException("Addressables plugin is outdated. Please upgrade to plugin version 1.2 at least!");
            method.Invoke(null, null);
        }
    }
}