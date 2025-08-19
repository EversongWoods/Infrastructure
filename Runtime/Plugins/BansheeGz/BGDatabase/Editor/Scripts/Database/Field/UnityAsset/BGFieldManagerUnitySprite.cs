/*
<copyright file="BGFieldManagerUnitySprite.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.U2D;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerUnitySprite : BGFieldManagerUnityAssetA<Sprite>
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

        public override string SupportedFileFormats => "psd,tiff,jpg,tga,png,gif,bmp,iff,pict,spriteatlas";

        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            //copy paste from base class
            var assetField = (BGFieldUnitySprite)field;

            BGAssetLoaderManagerA loaderManager;
            switch (assetField.AssetLoader)
            {
                case BGAssetLoaderResources _:
                    loaderManager = resourcesManager;
                    break;
                case BGAssetLoaderAddressables _:
                    loaderManager = addressablesManager;
                    break;
                default:
                    loaderManager = BGAssetLoaderManagerA.GetManager(assetField.AssetLoader.GetType());
                    break;
            }

            loaderManager.BeforeEdit(assetField.AssetLoader);

            var path = assetField.GetStoredValue(entity.Index);
            var value = string.IsNullOrEmpty(path) ? null : LoadWithAttributes(loaderManager, assetField.AssetLoader, path);

            //show value
            Rect buttonRect;
            bool buttonPressed;
            if (value == null) buttonPressed = NoProtocolEditor.ShowValue(context, fieldContext, assetField, loaderManager, entity, null, out buttonRect);
            else buttonPressed = value.editor.ShowValue(context, fieldContext, assetField, loaderManager, entity, value, out buttonRect);

            //drag n drop
            BGEditorUtility.DragArea<Object>(buttonRect, obj =>
            {
                OnDragValue(context, assetField, entity, obj, loaderManager);
            });


            if (!buttonPressed) return;

            context.SetLastEditRequestEntityId(entity.Id, field.Id);

            Open(field, entity);

            var transferFocus = new BGTableFocusController.TransferFocus();
            if (value == null || !value.editor.ManageButtonClick || value.parentObject == null)
            {
                Popup(context, entity, assetField, value?.sprite, path, loaderManager);
            }
            else
                value.editor.ChoseSpriteByParent(value.parentObject, value.sprite, context, assetField, entity, loaderManager, value.location.AssetPath, popup =>
                {
                    PopupGui(context, assetField, entity, value.sprite, path, loaderManager, popup, transferFocus);
                });
        }


        protected override void ShowValue(Rect rect, Sprite value)
        {
            BGSpriteEditor.ShowValueWithAspectRatio(rect, value, false, (int)rect.height, false, true);
        }


        protected override void SelectObjectInEditor(Sprite value, string path, BGAssetLoaderManagerA loaderManager, BGAssetLoaderA assetFieldAssetLoader)
        {
            if (string.IsNullOrEmpty(path)) return;
            var location = new BGFieldUnitySprite.SpriteLocation(path);
            switch (location.Location)
            {
                case BGFieldUnitySprite.LocationEnum.Single:
                case BGFieldUnitySprite.LocationEnum.Multiple:
                    EditorGUIUtility.PingObject(value);
                    break;
                case BGFieldUnitySprite.LocationEnum.SpriteAtlas:
                    var targetAsset = GetTargetAsset(value, path, loaderManager, assetFieldAssetLoader);
                    if (targetAsset == null) return;
                    EditorGUIUtility.PingObject(targetAsset);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        protected override string GetAssetPath(Sprite value, string path, BGAssetLoaderManagerA loaderManager, BGAssetLoaderA assetFieldAssetLoader)
        {
            var targetAsset = GetTargetAsset(value, path, loaderManager, assetFieldAssetLoader);
            return targetAsset == null ? null : AssetDatabase.GetAssetPath(targetAsset);
        }

        private static Object GetTargetAsset(Sprite value, string path, BGAssetLoaderManagerA loaderManager, BGAssetLoaderA assetFieldAssetLoader)
        {
            var location = new BGFieldUnitySprite.SpriteLocation(path);
            switch (location.Location)
            {
                case BGFieldUnitySprite.LocationEnum.Single:
                    return value;
                case BGFieldUnitySprite.LocationEnum.Multiple:
                    return value.texture;
                case BGFieldUnitySprite.LocationEnum.SpriteAtlas:
                    return loaderManager.TryToLoad<SpriteAtlas>(location.AssetPath, assetFieldAssetLoader);
                default:
                    throw new ArgumentOutOfRangeException("location.Location");
            }
        }

        protected override bool ShowValue(BGEntityViewContext context, BGFieldViewContext fieldContext, Sprite value, BGAssetLoaderManagerA loaderManager, string path,
            BGFieldUnityAssetA<Sprite> assetField, BGEntity entity, out Rect buttonRect)
        {
            throw new Exception("This method is Not supposed to be called");
        }


        protected override void OnDragValue(BGEntityViewContext context, BGFieldUnityAssetA<Sprite> field, BGEntity entity, Object obj, BGAssetLoaderManagerA loaderManager)
        {
            BGEditorUtility.ExitIf(!(obj is SpriteAtlas) && !(obj is Sprite) && !(obj is Texture2D),
                "Please, chose Sprite or SpriteAtlas or Texture2D object! $ type is not supported by sprite field",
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
                var spriteField = field as BGFieldUnitySprite;
                switch (obj)
                {
                    case SpriteAtlas _:
                        ExitIfConstraintIsInvalid(spriteField, BGFieldUnitySprite.LocationConstraintEnum.SpriteAtlas);
                        editor = SpriteAtlasEditor;
                        break;
                    case Texture2D texture2D:
                    {
                        var path = GetAssetPath(texture2D);
                        var importer = GetTextureImporter(path);
                        if (importer.textureType != TextureImporterType.Sprite) throw new BGException("Only textures with \"Sprite\" type are supported!");
                        if (importer.spriteImportMode != SpriteImportMode.Multiple)
                        {
                            //single
                            ExitIfConstraintIsInvalid(spriteField, BGFieldUnitySprite.LocationConstraintEnum.Single);
                            var sprite = AssetDatabase.LoadAllAssetsAtPath(path).First(o => o is Sprite);
                            if (sprite == null) throw new BGException("Can not load sprite from path $!", path);
                            editor = SingleEditor;
                        }
                        else
                        {
                            //multiple
                            ExitIfConstraintIsInvalid(spriteField, BGFieldUnitySprite.LocationConstraintEnum.Multiple);
                            editor = MultipleEditor;
                        }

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
                // Debug.LogException(e);
                BGEditorUtility.Exit(e.Message);
            }

            editor.OnDrag(context, field, entity, loaderManager, obj, assetPath);
        }

        private bool IsSingleSprite(Object obj)
        {
            return GetTextureImporter(obj).spriteImportMode != SpriteImportMode.Multiple;
        }

        private TextureImporter GetTextureImporter(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) throw new Exception("Can not get TextureImporter at path=" + path);
            return importer;
        }

        private TextureImporter GetTextureImporter(Object obj)
        {
            var path = GetAssetPath(obj);
            return GetTextureImporter(path);
        }

        private static string GetAssetPath(Object obj)
        {
            var path = AssetDatabase.GetAssetPath(obj);
            if (string.IsNullOrEmpty(path)) throw new Exception("Can not get path for this asset");
            return path;
        }


        protected override void OnFileChosen(EditorWindow popup, BGEntityViewContext context, BGFieldUnityAssetA<Sprite> assetField,
            BGEntity entity, BGAssetLoaderManagerA loaderManager, string newPath)
        {
            var spriteField = assetField as BGFieldUnitySprite;

            var atlas = loaderManager.TryToLoad<SpriteAtlas>(newPath, assetField.AssetLoader);
            if (atlas != null)
            {
                ExitIfConstraintIsInvalid(spriteField, BGFieldUnitySprite.LocationConstraintEnum.SpriteAtlas);
//                if (BGEditorUtility.ShowInfo("Can not load SpriteAtlas with selected field loader: " + assetField.AssetLoader.GetType().Name, atlas == null)) return;
                SpriteAtlasEditor.OnFileChosen(context, assetField, entity, loaderManager, atlas, newPath);
            }
            else
            {
                var texture = loaderManager.TryToLoad<Texture2D>(newPath, assetField.AssetLoader);
                BGEditorUtility.ExitIf(texture == null, "Can not load a texture/atlas with selected field loader [$]", assetField.AssetLoader.GetType().Name);
                if (IsSingleSprite(texture))
                {
                    ExitIfConstraintIsInvalid(spriteField, BGFieldUnitySprite.LocationConstraintEnum.Single);
                    SingleEditor.OnFileChosen(context, assetField, entity, loaderManager, texture, newPath);
                }
                else
                {
                    ExitIfConstraintIsInvalid(spriteField, BGFieldUnitySprite.LocationConstraintEnum.Multiple);
                    MultipleEditor.OnFileChosen(context, assetField, entity, loaderManager, texture, newPath);
                }
            }

            if (popup != null) popup.Close();
        }

        private void ExitIfConstraintIsInvalid(BGFieldUnitySprite spriteField, BGFieldUnitySprite.LocationConstraintEnum constraint)
        {
            if (spriteField.LocationConstraint == BGFieldUnitySprite.LocationConstraintEnum.None) return;
            var constraintNotValid = ((int)spriteField.LocationConstraint & (int)constraint) == 0;
            BGEditorUtility.ExitIf(constraintNotValid, "This field has location constraint, which does not allow following sprite location: "
                                                       + constraint + ". You can change constraints at Configuration -> [YouTableName] -> [YouFieldName]-> Settings(gear) icon"
            );
        }


        public override Sprite Load(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string path)
        {
            var spriteWithAttributes = LoadWithAttributes(loaderManager, loader, path);
            return spriteWithAttributes?.sprite;
        }

        public BGSpriteEditor.BGSpriteWithAttributes LoadWithAttributes(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string path)
        {
            var spriteLocation = new BGFieldUnitySprite.SpriteLocation(path);
            return GetEditorByLocation(spriteLocation).Load(loaderManager, loader, spriteLocation);
        }

        private BGSpriteEditor GetEditorByLocation(BGFieldUnitySprite.SpriteLocation location)
        {
            return editors[(int)location.Location];
        }

        //================================================================================================
        //                                              edit settings
        //================================================================================================
        protected override void OnConfigEdit(BGFieldUnityAssetA<Sprite> typed)
        {
            var spriteField = typed as BGFieldUnitySprite;
            var values = Enum.GetValues(typeof(BGFieldUnitySprite.LocationConstraintEnum));
            var options = new List<string>();
            foreach (var value in values) options.Add(value.ToString());

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Location constraint", 140);

                var constraint = (int)spriteField.LocationConstraint;
                var buttonText = "";
                for (var i = 1; i < options.Count; i++)
                {
                    var option = options[i];
                    if ((constraint & (1 << (i - 1))) > 0) buttonText += ' ' + option;
                }

                if (buttonText.Length == 0) buttonText = "None";

                if (BGEditorUtility.Button(buttonText))
                {
                    var menu = new GenericMenu();
                    for (var i = 0; i < options.Count; i++)
                    {
                        var option = options[i];
                        var @on = i == 0 ? constraint == 0 : (constraint & (1 << (i - 1))) != 0;
                        menu.AddItem(new GUIContent(option), i == 0 ? constraint == 0 : @on, data =>
                        {
                            var index = (int)data;
                            if (index == 0) spriteField.LocationConstraint = 0;
                            else
                            {
                                constraint ^= 1 << (index - 1);
                                spriteField.LocationConstraint = (BGFieldUnitySprite.LocationConstraintEnum)constraint;
                            }
                        }, i);
                    }

                    menu.ShowAsContext();
                }
            });
        }
    }
}