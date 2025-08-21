/*
<copyright file="BGEntityAddressablesExtensions.cs" company="Origine">
    Copyright (c) 2018-2020 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    public static class BGEntityAddressablesExtensions
    {
        public static void ReleaseAddressablesAssets(this BGEntity entity, Predicate<BGField> filter = null)
        {
            if (!BGAddressablesMonitor.Enabled)
                throw new Exception("Can not release assets, cause the addressables monitor is not enabled. " +
                                    "Please, visit our addressables plugin page for information about addressables monitor setup. " +
                                    "https://www.Origine.com/BGDatabase/Downloads/RuntimeAddressables/");
            
            if (entity.IsDeleted || entity.Meta == null || entity.Meta.IsDeleted) return;
            
            entity.Meta.ForEachField(field =>
            {
                if (field.IsDeleted) return;
                if (!(field is BGAddressablesAssetI assetI)) return;
                if (filter != null && !filter(field)) return;
                
                var address = assetI.GetAddressablesAddress(entity.Index);
                if (string.IsNullOrEmpty(address)) return;
                
                switch (field)
                {
                    case BGFieldUnityAudioClip bgFieldUnityAudioClip:
                        BGAddressablesMonitor.UnloadAsset(bgFieldUnityAudioClip, entity.Id);
                        break;
                    case BGFieldUnityFont bgFieldUnityFont:
                        BGAddressablesMonitor.UnloadAsset(bgFieldUnityFont, entity.Id);
                        break;
                    case BGFieldUnityMaterial bgFieldUnityMaterial:
                        BGAddressablesMonitor.UnloadAsset(bgFieldUnityMaterial, entity.Id);
                        break;
                    case BGFieldUnityObject bgFieldUnityObject:
                        BGAddressablesMonitor.UnloadAsset(bgFieldUnityObject, entity.Id);
                        break;
                    case BGFieldUnityPrefab bgFieldUnityPrefab:
                        BGAddressablesMonitor.UnloadAsset(bgFieldUnityPrefab, entity.Id);
                        break;
                    case BGFieldUnityScriptableObject bgFieldUnityScriptableObject:
                        BGAddressablesMonitor.UnloadAsset(bgFieldUnityScriptableObject, entity.Id);
                        break;
                    case BGFieldUnitySprite bgFieldUnitySprite:
                        BGAddressablesMonitor.UnloadAsset(bgFieldUnitySprite, entity.Id);
                        break;
                    case BGFieldUnitySpriteMultiple bgFieldUnitySpriteMultiple:
                        BGAddressablesMonitor.UnloadAsset(bgFieldUnitySpriteMultiple, entity.Id);
                        break;
                    case BGFieldUnityTexture bgFieldUnityTexture:
                        BGAddressablesMonitor.UnloadAsset(bgFieldUnityTexture, entity.Id);
                        break;
                    case BGFieldUnityTexture2d bgFieldUnityTexture2d:
                        BGAddressablesMonitor.UnloadAsset(bgFieldUnityTexture2d, entity.Id);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(field));
                }
            });
        }
        
    }
}