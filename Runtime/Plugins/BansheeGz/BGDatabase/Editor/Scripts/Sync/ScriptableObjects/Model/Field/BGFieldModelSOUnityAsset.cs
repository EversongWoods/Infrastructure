/*
<copyright file="BGFieldModelSOUnityAsset.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldModelSOUnityAsset : BGRepoModelSO.FieldModel
    {
        private readonly BGAssetLoaderA loader;
        private readonly BGAssetLoaderManagerA loaderManager;
        private readonly BGAssetLoaderA.WithLoaderI fieldWithLoader;
        private readonly BGField field;
        private readonly BGFieldManagerUnityAssetI editor;

        public BGFieldModelSOUnityAsset(BGRepoModelSO.MetaModel metaModel, BGField field, bool fetchTypes) 
            : base(metaModel, field, fetchTypes)
        {
            fieldWithLoader = (BGAssetLoaderA.WithLoaderI)field;
            loader = fieldWithLoader.AssetLoader;
            var manager = BGFieldManagerA.GetManager(field.GetType(), true);
            editor = (BGFieldManagerUnityAssetI)manager;
            loaderManager = BGAssetLoaderManagerA.GetManager(loader.GetType());
        }
        public override void Copy(ScriptableObject asset, BGField field, int entityIndex)
        {
            var assetValue = (Object)FieldInfo.GetValue(asset);
            //do not remove null check!!
            if (assetValue != null)
            {
                try
                {
                    var path = loaderManager.ResolvePath(loader, assetValue);
                    ((BGStorableString)field).SetStoredValue(entityIndex, path);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                    throw new BGException("It looks like the asset $, referenced from scriptable object asset $, " +
                                          "can not be loaded with $ loader, the original error is $. Check console for more details",
                        assetValue, asset, loader.Name, e.Message
                    );
                }
            }
            else ((BGStorableString)field).SetStoredValue(entityIndex, null);
        }

        public override void Copy(BGField field, int entityIndex, ScriptableObject asset, BGAssetsModelSO assetsModel)
        {
            var path = ((BGStorableString)field).GetStoredValue(entityIndex);
            if (string.IsNullOrEmpty(path)) FieldInfo.SetValue(asset, null);
            else
            {
                FieldInfo.SetValue(asset, editor.LoadAsset(field, loaderManager, loader, path));
            }
        }
    }
}