/*
<copyright file="BGAssetLoaderManagerA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGAssetLoaderManagerA
    {
        //================================================================================================
        //                                              Static
        //================================================================================================

        private static readonly Dictionary<Type, BGAssetLoaderManagerA> type2Manager = new Dictionary<Type, BGAssetLoaderManagerA>();

        private static Dictionary<Type, BGAssetLoaderManagerA> Type2Manager
        {
            get
            {
                if (type2Manager.Count == 0) BGEditorUtility.LoadManagers<BGAssetLoaderManagerA, BGAssetLoaderA.AssetLoaderDescriptor>(BGAssetLoaderA.LoaderTypes, type2Manager);
                return type2Manager;
            }
        }

        public static BGAssetLoaderManagerA GetManager(Type fieldType) => BGUtil.Get(Type2Manager, fieldType);

        public class AssetLoaderManagerDescriptor : BGAttribute
        {
            public Type Target;
        }

        //================================================================================================
        //                                              Methods
        //================================================================================================

        public virtual void Edit(BGAssetLoaderA loader)
        {
        }

        public virtual void BeforeEdit(BGAssetLoaderA loader)
        {
        }

        public virtual T TryToLoad<T>(string path, BGAssetLoaderA loader) where T : Object => loader.Load<T>(path);

        public virtual T[] TryToLoadAll<T>(string path, BGAssetLoaderA loader) where T : Object => loader.LoadAll<T>(path);

        public abstract void ChosePath(BGAssetLoaderA loader, string extensions, Action<string> newPathAction);
        public abstract string ResolvePath(BGAssetLoaderA assetLoader, Object obj);

        public virtual string GetButtonValue(string path, Object value, BGAssetLoaderA loader)
        {
            if (string.IsNullOrEmpty(path)) return "";

            var last = Math.Max(path.LastIndexOf('/'), path.LastIndexOf('\\'));
            if (last >= 0 && last < path.Length - 1) path = path.Substring(last + 1);
            return path;
        }

        public interface UpdatableCache
        {
            void Update();
        }
    }
}