/*
<copyright file="BGEditorAssemblyExtensions.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGEditorAssemblyExtensions
    {
        public static void SetAsset<T>(this BGFieldUnityAssetA<T> field, int entityIndex, T value) where T : Object
        {
            if (value == null) field.SetStoredValue(entityIndex, null);
            else
            {
                BGAssetLoaderManagerA loaderManager;
                switch (field.AssetLoader)
                {
                    case BGAssetLoaderResources _:
                        loaderManager = new BGAssetLoaderManagerResources();
                        break;
                    case BGAssetLoaderAddressables _:
                        loaderManager = new BGAssetLoaderManagerAddressables();
                        break;
                    default:
                        loaderManager = BGAssetLoaderManagerA.GetManager(field.AssetLoader.GetType());
                        break;
                }

                if (loaderManager == null) throw new BGException("Can not assign field value: can not create asset loader manager");

                var path = loaderManager.ResolvePath(field.AssetLoader, value);
                if (path == null) throw new BGException("Can not resolve path/address for asset $ using loader $ - path is null", value, loaderManager.GetType().Name);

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

                        if ((AssetImporter.GetAtPath(path) as TextureImporter).spriteImportMode != SpriteImportMode.Multiple)
                        {
                            //single
                            ExitIfConstraintIsInvalid(typedField, BGFieldUnitySprite.LocationConstraintEnum.Single);
                            field.SetStoredValue(entityIndex, assetPath);
                        }
                        else
                        {
                            //multiple
                            ExitIfConstraintIsInvalid(typedField, BGFieldUnitySprite.LocationConstraintEnum.Multiple);
                            var spriteLocation = new BGFieldUnitySprite.SpriteLocation(BGFieldUnitySprite.LocationEnum.Multiple, assetPath, sprite.name);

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