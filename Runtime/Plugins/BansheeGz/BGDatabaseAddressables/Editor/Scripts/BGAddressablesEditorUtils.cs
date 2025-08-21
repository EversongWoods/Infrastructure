/*
<copyright file="BGAddressablesEditorUtils.cs" company="Origine">
    Copyright (c) 2018-2020 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.U2D;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public static class BGAddressablesEditorUtils
    {
        /// <summary>
        /// Loads Unity asset in Editor (Addressables does not operate properly in Editor mode) 
        /// </summary>
        public static T Load<T>(BGField<T> field, int entityIndex) where T : Object
        {
            if (!(field is BGStorableString storableString))
                throw new Exception(field == null ? "Field is null" : $"Unsupported field type {field.GetType().FullName}");
            var storedValue = storableString.GetStoredValue(entityIndex);
            if (string.IsNullOrEmpty(storedValue)) return null;

            if (!(field is BGAssetLoaderA.WithLoaderI withLoader)) throw new Exception($"Unsupported field type {field.GetType().FullName}");
            if (withLoader.AssetLoader is BGAssetLoaderAddressablesByGuid) return LoadByGuid(field, storedValue);
            if (withLoader.AssetLoader is BGAssetLoaderAddressables) return LoadByPath(field, storedValue);
            throw new Exception($"Unsupported loader type {withLoader.AssetLoader.GetType()}");
        }

        private static T LoadByGuid<T>(BGField<T> field, string storedValue) where T : Object
        {
            switch (field)
            {
                case BGFieldUnityObject _:
                {
                    var location = new BGFieldUnityObject.AssetLocation(storedValue);
                    var assetPath = AssetDatabase.GUIDToAssetPath(location.AssetPath);
                    return (T)LoadObjectByPath(assetPath, location);
                }
                case BGFieldUnitySprite _:
                {
                    var location = new BGFieldUnitySprite.SpriteLocation(storedValue);
                    var assetPath = AssetDatabase.GUIDToAssetPath(location.AssetPath);
                    return (T)(object)LoadSpriteByPath(assetPath, ref location);
                }
                default:
                {
                    var assetPath = AssetDatabase.GUIDToAssetPath(storedValue);
                    return string.IsNullOrEmpty(assetPath) ? null : AssetDatabase.LoadAssetAtPath<T>(assetPath);
                    // throw new Exception($"Unsupported field type {field.GetType().FullName}");
                }
            }
        }

        private static T LoadByPath<T>(BGField<T> field, string storedValue) where T : Object
        {
            switch (field)
            {
                case BGFieldUnityObject _:
                {
                    var location = new BGFieldUnityObject.AssetLocation(storedValue);
                    var entry = BGAssetLoaderManagerAddressablesDelegate.Find(location.AssetPath);
                    if (entry == null) return null;
                    var assetPath = AssetDatabase.GUIDToAssetPath(entry.guid);
                    return (T)LoadObjectByPath(assetPath, location);
                }
                case BGFieldUnitySprite _:
                {
                    var location = new BGFieldUnitySprite.SpriteLocation(storedValue);
                    var entry = BGAssetLoaderManagerAddressablesDelegate.Find(location.AssetPath);
                    if (entry == null) return null;
                    var assetPath = AssetDatabase.GUIDToAssetPath(entry.guid);
                    return (T)(object)LoadSpriteByPath(assetPath, ref location);
                }
                default:
                {
                    var entry = BGAssetLoaderManagerAddressablesDelegate.Find(storedValue);
                    if (entry == null) return null;
                    var assetPath = AssetDatabase.GUIDToAssetPath(entry.guid);
                    return string.IsNullOrEmpty(assetPath) ? null : AssetDatabase.LoadAssetAtPath<T>(assetPath);
                }
            }
        }

        private static Object LoadObjectByPath(string assetPath, BGFieldUnityObject.AssetLocation location)
        {
            if (string.IsNullOrEmpty(assetPath)) return null;
            Object result = null;
            switch (location.Location)
            {
                case BGFieldUnityObject.AssetLocationEnum.Single:
                    result = AssetDatabase.LoadAssetAtPath<Object>(assetPath);
                    break;
                case BGFieldUnityObject.AssetLocationEnum.Complex:
                    //Is there any alternative???
                    var assets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
                    if (assets == null) return null;
                    for (var i = 0; i < assets.Length; i++)
                    {
                        var asset = assets[i];
                        if (!string.Equals(asset.name, location.SubAssetPath)) continue;
                        result = asset;
                        break;
                    }

                    break;
                default:
                    throw new ArgumentOutOfRangeException("location.Location");
            }

            return result;
        }

        private static Sprite LoadSpriteByPath(string assetPath, ref BGFieldUnitySprite.SpriteLocation location)
        {
            if (string.IsNullOrEmpty(assetPath)) return null;
            Sprite result = null;
            switch (location.Location)
            {
                case BGFieldUnitySprite.LocationEnum.Single:
                    result = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
                    break;
                case BGFieldUnitySprite.LocationEnum.Multiple:
                    var assets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
                    if (assets != null)
                    {
                        for (var i = 0; i < assets.Length; i++)
                        {
                            var asset = assets[i];
                            if (!(asset is Sprite sprite)) continue;
                            if (string.Equals(sprite.name, location.SubAssetPath))
                            {
                                result = sprite;
                                break;
                            }
                        }
                    }

                    break;
                case BGFieldUnitySprite.LocationEnum.SpriteAtlas:
                    //this code produces sprite clones!! is there any alternatives?
                    var atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(assetPath);
                    if (atlas != null)
                    {
                        result = atlas.GetSprite(location.SubAssetPath);
                        if (result != null && result.name.EndsWith("(Clone)")) result.name = result.name.Replace("(Clone)", "");
                    }

                    break;
                default:
                    throw new ArgumentOutOfRangeException("location.Location");
            }

            return result;
        }
    }
}