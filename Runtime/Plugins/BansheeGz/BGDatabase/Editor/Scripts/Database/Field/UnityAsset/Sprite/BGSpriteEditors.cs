/*
<copyright file="BGSpriteEditors.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.U2D;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGSpriteEditors
    {
        private readonly BGSpriteEditor[] editors =
        {
            new BGSpriteEditorSingle(),
            new BGSpriteEditorMultiple(),
            new BGSpriteEditorSpriteAtlas(),
            new BGSpriteEditorNoProtocol()
        };

        private BGSpriteEditor NoProtocolEditor => editors[3];

        private BGSpriteEditor SingleEditor => editors[(int)BGFieldUnitySprite.LocationEnum.Single];

        private BGSpriteEditor MultipleEditor => editors[(int)BGFieldUnitySprite.LocationEnum.Multiple];

        private BGSpriteEditor SpriteAtlasEditor => editors[(int)BGFieldUnitySprite.LocationEnum.SpriteAtlas];

        public void OnDragValue(BGEntityViewContext context, BGFieldUnityAssetA<Sprite> field, BGEntity entity, Object obj,
            BGAssetLoaderManagerA loaderManager)
        {
            BGEditorUtility.ExitIf(!(obj is SpriteAtlas) && !(obj is Sprite) && !(obj is Texture2D) && !(obj is GameObject),
                "Please choose Sprite or SpriteAtlas or Texture2D object! $ type is not supported by sprite field",
                obj.GetType().FullName);

            string assetPath = null;
            try
            {
                assetPath = loaderManager.ResolvePath(field.AssetLoader, obj);
            }
            catch (Exception e)
            {
                BGEditorUtility.Exit("This object path can not be resolved with field's loader= $. Error: $", field.AssetLoader.Name, e.Message);
            }

            BGSpriteEditor editor = null;
            try
            {
                var spriteField = (BGFieldUnitySprite)field;
                switch (obj)
                {
                    case SpriteAtlas _:
                        ExitIfConstraintIsInvalid(spriteField, BGFieldUnitySprite.LocationConstraintEnum.SpriteAtlas);
                        editor = SpriteAtlasEditor;
                        break;
                    case Texture2D _:
                    case GameObject _:
                    {
                        var path = GetAssetPath(obj);
                        var assetImporter = AssetImporter.GetAtPath(path);
                        if (assetImporter == null) throw new Exception($"Can not get an asset importer at path {path}");
                        editor = GetEditorByImporter(assetImporter, spriteField, path);
                        break;
                    }
                    default:
                    {
                        var sprite = (Sprite)obj;
                        var path = AssetDatabase.GetAssetPath(sprite);
                        if (string.IsNullOrEmpty(path)) throw new BGException("Can not find asset path for this sprite");

                        if (IsSingleSprite(sprite))
                        {
                            ExitIfConstraintIsInvalid(spriteField, BGFieldUnitySprite.LocationConstraintEnum.Single);
                            editor = SingleEditor;
                        }
                        else
                        {
                            ExitIfConstraintIsInvalid(spriteField, BGFieldUnitySprite.LocationConstraintEnum.Multiple);
                            editor = MultipleEditor;
                        }

                        break;
                    }
                }
            }
            catch (Exception e)
            {
                if (e is ExitGUIException) throw;
                Debug.LogException(e);
                BGEditorUtility.Exit(e.Message);
            }

            editor.OnDrag(context, field, entity, loaderManager, obj, assetPath);
        }

        private BGSpriteEditor GetEditorByImporter(AssetImporter assetImporter, BGFieldUnitySprite spriteField, string path)
        {
            BGSpriteEditor editor = null;
            if (assetImporter is TextureImporter importer)
            {
                if (importer.textureType != TextureImporterType.Sprite) throw new BGException("Only textures with \"Sprite\" type are supported!");
                editor = GetEditorBySpriteMode(importer.spriteImportMode, spriteField, path);
            }
            else if (IsPsb(assetImporter))
            {
                var settings = GetPsbSettings(assetImporter);
                if (settings.textureType != TextureImporterType.Sprite) throw new Exception($"Texture type is not a sprite");
                editor = GetEditorBySpriteMode((SpriteImportMode)settings.spriteMode, spriteField, path);
            }

            if (editor == null) throw new Exception($"Can not create a sprite editor for asset importer of type {assetImporter.GetType().FullName}");
            return editor;
        }

        private BGSpriteEditor GetEditorBySpriteMode(SpriteImportMode mode, BGFieldUnitySprite spriteField, string path)
        {
            BGSpriteEditor editor;
            switch (mode)
            {
                case SpriteImportMode.Single:
                    ExitIfConstraintIsInvalid(spriteField, BGFieldUnitySprite.LocationConstraintEnum.Single);
                    var sprite = AssetDatabase.LoadAllAssetsAtPath(path).First(o => o is Sprite);
                    if (sprite == null) throw new BGException("Can not load sprite from path $!", path);
                    editor = SingleEditor;
                    break;
                case SpriteImportMode.Multiple:
                    ExitIfConstraintIsInvalid(spriteField, BGFieldUnitySprite.LocationConstraintEnum.Multiple);
                    editor = MultipleEditor;
                    break;
                default:
                    throw new Exception($"Unsupported spriteMode=" + mode);
            }
            return editor;
        }

        public static TextureImporterSettings GetPsbSettings(AssetImporter assetImporter) =>
            BGPrivate.GetField<TextureImporterSettings>(assetImporter, "m_TextureImporterSettings");

        public static bool IsPsb(AssetImporter assetImporter) => assetImporter.GetType().FullName == "UnityEditor.U2D.PSD.PSDImporter";

        public void OnFileChosen(BGEntityViewContext context, BGFieldUnitySprite spriteField,
            BGEntity entity, BGAssetLoaderManagerA loaderManager, string newPath)
        {
            var atlas = loaderManager.TryToLoad<SpriteAtlas>(newPath, spriteField.AssetLoader);
            if (atlas != null)
            {
                ExitIfConstraintIsInvalid(spriteField, BGFieldUnitySprite.LocationConstraintEnum.SpriteAtlas);
//                if (BGEditorUtility.ShowInfo("Can not load SpriteAtlas with selected field loader: " + assetField.AssetLoader.GetType().Name, atlas == null)) return;
                SpriteAtlasEditor.OnFileChosen(context, spriteField, entity, loaderManager, atlas, newPath);
            }
            else
            {
                var parent = loaderManager.TryToLoad<Object>(newPath, spriteField.AssetLoader);
                BGEditorUtility.ExitIf(parent == null, "Can not load an asset (texture/atlas) with selected field loader [$]",
                    spriteField.AssetLoader.GetType().Name);
                if (IsSingleSprite(parent))
                {
                    ExitIfConstraintIsInvalid(spriteField, BGFieldUnitySprite.LocationConstraintEnum.Single);
                    SingleEditor.OnFileChosen(context, spriteField, entity, loaderManager, parent, newPath);
                }
                else
                {
                    ExitIfConstraintIsInvalid(spriteField, BGFieldUnitySprite.LocationConstraintEnum.Multiple);
                    MultipleEditor.OnFileChosen(context, spriteField, entity, loaderManager, parent, newPath);
                }
            }
        }

        public BGSpriteEditor GetEditor(int index) => editors[index];

        public bool ShowNoValue(BGEntityViewContext context, BGFieldViewContext fieldContext, BGFieldUnitySprite assetField,
            BGAssetLoaderManagerA loaderManager, BGEntity entity, out Rect buttonRect) =>
            NoProtocolEditor.ShowValue(context, fieldContext, assetField, loaderManager, entity, null, out buttonRect);

        private static string GetAssetPath(Object obj)
        {
            var path = AssetDatabase.GetAssetPath(obj);
            if (string.IsNullOrEmpty(path)) throw new Exception("Can not get path for this asset");
            return path;
        }

        private void ExitIfConstraintIsInvalid(BGFieldUnitySprite spriteField, BGFieldUnitySprite.LocationConstraintEnum constraint)
        {
            if (spriteField.LocationConstraint == BGFieldUnitySprite.LocationConstraintEnum.None) return;
            var constraintNotValid = ((int)spriteField.LocationConstraint & (int)constraint) == 0;
            BGEditorUtility.ExitIf(constraintNotValid, "This field has location constraint, which does not allow following sprite location: "
                                                       + constraint +
                                                       ". You can change constraints at Configuration -> [YouTableName] -> [YouFieldName]-> Settings(gear) icon"
            );
        }

        private bool IsSingleSprite(Object obj)
        {
            var path = GetAssetPath(obj);
            var assetImporter = AssetImporter.GetAtPath(path);
            if (assetImporter is TextureImporter textureImporter) return textureImporter.spriteImportMode != SpriteImportMode.Multiple;

            if (IsPsb(assetImporter))
            {
                var settings = GetPsbSettings(assetImporter);
                return (SpriteImportMode)settings.spriteMode == SpriteImportMode.Single;
            }

            throw new Exception("Unsupported asset importer of type " + assetImporter.GetType().FullName);
            // return GetTextureImporter(obj).spriteImportMode != SpriteImportMode.Multiple;
        }

        /*
        private TextureImporter GetTextureImporter(Object obj)
        {
            var path = GetAssetPath(obj);
            return GetTextureImporter(path);
        }
        private TextureImporter GetTextureImporter(string path)
        {
            var assetImporter = AssetImporter.GetAtPath(path);
            var importer = assetImporter as TextureImporter;
            if (importer == null) throw new Exception("Can not get TextureImporter at path=" + path);
            return importer;
        }
    */
    }
}