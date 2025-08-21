/*
<copyright file="BGEditorAssemblyExtensions.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;
using UnityEngine.U2D;

namespace Origine.BGDatabase.Editor
{
    public static class BGEditorAssemblyExtensions
    {
        public static void SetAsset<T>(this BGFieldUnityAssetA<T> field, int entityIndex, T value) where T : Object
        {
            if (value == null) field.SetStoredValue(entityIndex, null);
            else
            {
                var path = ResolvePath(field.AssetLoader, value);

                switch (field)
                {
                    //======================================== OVERRIDE FOR SPRITE
                    //!!!! COPIED FROM BGFieldManagerUnitySprite.OnDragValue
                    case BGFieldUnitySprite _ when !(value is Sprite):
                        throw new BGException("Can not assign field $ value: only sprite is supported! The actual value type is $", field.FullName, value.GetType().FullName);
                    case BGFieldUnitySprite _:
                    {
                        var sprite = (Sprite)(Object)value;
                        var assetPath = AssetDatabase.GetAssetPath(sprite);
                        if (string.IsNullOrEmpty(path)) throw new BGException("Can not find asset path for sprite $", value);

                        var typedField = (BGFieldUnitySprite)(object)field;

                        if ((AssetImporter.GetAtPath(assetPath) as TextureImporter).spriteImportMode != SpriteImportMode.Multiple)
                        {
                            //single
                            ExitIfConstraintIsInvalid(typedField, BGFieldUnitySprite.LocationConstraintEnum.Single);
                            field.SetStoredValue(entityIndex, path);
                        }
                        else
                        {
                            //multiple
                            ExitIfConstraintIsInvalid(typedField, BGFieldUnitySprite.LocationConstraintEnum.Multiple);
                            var spriteLocation = new BGFieldUnitySprite.SpriteLocation(BGFieldUnitySprite.LocationEnum.Multiple, path, sprite.name);

                            var fullPath = spriteLocation.FullPath;
                            field.SetStoredValue(entityIndex, fullPath);
                        }

                        break;
                    }
                    case BGFieldUnityObject _:
                    {
                        //======================================== OVERRIDE FOR UNITY OBJECT
                        //!!!! COPIED FROM BGFieldManagerUnityObject.OnDragValue
                        //check asset type constraint
                        var typedField = (BGFieldUnityObject)(object)field;
                        var objectType = typedField.AssetType;
                        if (objectType != null && objectType != value.GetType())
                        {
                            if (!typedField.AllowSubclasses)
                                throw new BGException("Assets of type $ can not be assigned to field $. This field accepts type $ only",
                                    value.GetType().FullName, field.FullName, objectType.FullName
                                );

                            if (!value.GetType().IsSubclassOf(objectType))
                                throw new BGException("Assets of type $ can not be assigned to field $. This field accepts type $  and all it's subclasses only",
                                    value.GetType().FullName, field.FullName, objectType.FullName
                                );
                        }

                        //check if it's single or complex
                        var assetDatabasePath = AssetDatabase.GetAssetPath(value);
                        var parentObject = AssetDatabase.LoadAssetAtPath<Object>(assetDatabasePath);
                        if (!Equals(parentObject, value))
                        {
                            var assetLocation = new BGFieldUnityObject.AssetLocation(BGFieldUnityObject.AssetLocationEnum.Complex, path, value.name);
                            field.SetStoredValue(entityIndex, assetLocation.FullPath);
                        }
                        else field.SetStoredValue(entityIndex, path);

                        break;
                    }
                    default:
                    {
                        //======================================== DEFAULT ASSET
                        if (!field.AssetType.IsInstanceOfType(value))
                            throw new BGException("Assets of type $ can not be assigned to field $. This field accepts type $ only",
                                value.GetType().FullName, field.FullName, field.AssetType.FullName
                            );
                        field.SetAssetPath(entityIndex, path);
                        break;
                    }
                }
            }
        }

        public static void SetAsset(this BGFieldUnitySprite field, int entityIndex, SpriteAtlas atlas, string spriteName) 
        {
            if (atlas == null || string.IsNullOrEmpty(spriteName)) field.SetStoredValue(entityIndex, null);
            else
            {
                var path = ResolvePath(field.AssetLoader, atlas);
                if (atlas.GetSprite(spriteName) == null) throw new BGException($"There is no sprite with name {spriteName} in provided sprite atlas");
                field.SetAssetPath(entityIndex, new BGFieldUnitySprite.SpriteLocation(BGFieldUnitySprite.LocationEnum.SpriteAtlas, path, spriteName).FullPath);
            }
        }

        public static string ResolvePath<T>(BGAssetLoaderA loader, T value) where T : Object
        {
            BGAssetLoaderManagerA loaderManager;
            switch (loader)
            {
                case BGAssetLoaderResources _:
                    loaderManager = new BGAssetLoaderManagerResources();
                    break;
                case BGAssetLoaderAddressables _:
                    loaderManager = new BGAssetLoaderManagerAddressables();
                    break;
                default:
                    loaderManager = BGAssetLoaderManagerA.GetManager(loader.GetType());
                    break;
            }

            if (loaderManager == null) throw new BGException("Can not assign field value: can not create asset loader manager");

            var path = loaderManager.ResolvePath(loader, value);
            if (string.IsNullOrEmpty(path)) throw new BGException("Can not resolve path/address for asset $ using loader $ - path is null", value, loaderManager.GetType().Name);
            return path;
        }

        private static void ExitIfConstraintIsInvalid(BGFieldUnitySprite spriteField, BGFieldUnitySprite.LocationConstraintEnum constraint)
        {
            if (spriteField.LocationConstraint == BGFieldUnitySprite.LocationConstraintEnum.None) return;
            var constraintNotValid = ((int)spriteField.LocationConstraint & (int)constraint) == 0;
            BGEditorUtility.ExitIf(constraintNotValid, "This field has location constraint, which does not allow following sprite location: "
                                                       + constraint + ". You can change constraints at Configuration -> [YouTableName] -> [YouFieldName]-> Settings(gear) icon"
            );
        }
    }
}