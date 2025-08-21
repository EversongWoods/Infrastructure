/*
<copyright file="BGFieldModelSOSpritesMultiple.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldModelSOSpritesMultiple : BGRepoModelSO.FieldModel
    {
        private readonly BGAssetLoaderA loader;
        private readonly BGAssetLoaderManagerA loaderManager;
        private readonly BGFieldManagerUnitySpriteMultiple editor;

        public BGFieldModelSOSpritesMultiple(BGRepoModelSO.MetaModel metaModel, BGFieldUnitySpriteMultiple field, bool fetchTypes) 
            : base(metaModel, field, fetchTypes)
        {
            loader = field.AssetLoader;
            var manager = BGFieldManagerA.GetManager(field.GetType(), true);
            editor = (BGFieldManagerUnitySpriteMultiple)manager;
            loaderManager = BGAssetLoaderManagerA.GetManager(loader.GetType());
        }

        public override void Copy(ScriptableObject asset, BGField field, int entityIndex)
        {
            var assetValue = (Sprite[])FieldInfo.GetValue(asset);
            //do not remove null check!!
            if (assetValue != null && assetValue.Length > 0)
            {
                try
                {
                    var path = loaderManager.ResolvePath(loader, assetValue[0]);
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
                FieldInfo.SetValue(asset, editor.Load(loaderManager, loader, path));
            }
        }
    }
}