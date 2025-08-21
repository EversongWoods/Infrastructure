/*
<copyright file="BGSpriteEditorSpriteAtlas.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGSpriteEditorSpriteAtlas : BGSpriteEditorComplexA
    {
        protected override void DragStart(Rect rect, BGSpriteWithAttributes value)
        {
            if (value.parentObject != null) BGEditorUtility.DragStart(rect, value.parentObject);
        }

        public override FilterMode GetFilterMode(Sprite sprite, Object parentObject = null)
        {
            var result = FilterMode.Bilinear;
            try
            {
                var atlas = parentObject as SpriteAtlas;
                if (atlas != null)
                {
                    var textureSettings = atlas.GetTextureSettings();
                    result = BGEditorUtility.ProperFilterMode((int)textureSettings.filterMode);
                }
            }
            catch
            {
                //ignore
            }

            return result;
        }


        protected override void NoSprites()
        {
            BGEditorUtility.HelpBox(
                "It looks like your SpriteAtlas is empty." + Environment.NewLine +
                " If you are sure it's not, please do the following: " + Environment.NewLine +
                "1) Set 'Sprite packing->mode' to 'Always enabled' in Edit->Project Settings->Editor" + Environment.NewLine +
                "2) Select you sprite atlas asset and press on 'Pack preview' in Inspector"+ Environment.NewLine +
                "3) You may need to install Sprites package (via Package Manager)",
                MessageType.Warning
            );
        }

        protected override void SpriteSetter(Sprite sprite, string atlasPath, BGFieldUnityAssetA<Sprite> assetField, BGEntity entity, BGEntityViewContext context, BGAssetLoaderManagerA loaderManager)
        {
            var spriteLocation = new BGFieldUnitySprite.SpriteLocation(BGFieldUnitySprite.LocationEnum.SpriteAtlas, atlasPath, GetSpriteName(sprite));
            var fullPath = spriteLocation.FullPath;
            assetField.SetStoredValue(entity.Index, fullPath);

            context.SetLastUpdatedFieldId(assetField.Id);
            CheckIfAvailable(loaderManager, assetField.AssetLoader, fullPath);
        }

        protected override string GetSpriteName(Sprite sprite)
        {
            var spriteName = base.GetSpriteName(sprite);
            if (spriteName.EndsWith("(Clone)")) spriteName = spriteName.Replace("(Clone)", "");
            return spriteName;
        }

        protected override Sprite[] SpritesGetter(Object parent)
        {
            //repack atlas 
//            if (autoRepackAtlas) PackAtlas(atlas);

            var atlas = parent as SpriteAtlas;
            //Method 1
            //this works in Unity > 2018
            var packables = atlas.GetPackables();
            // var sprites = packables.OfType<Sprite>().Select(sprite => sprite as Sprite).ToList();
            var sprites = new List<Sprite>();
            foreach (var packable in packables)
                if (packable is Sprite sprite) sprites.Add(sprite);
                else
                {
                    var path = AssetDatabase.GetAssetPath(packable);
                    if (!string.IsNullOrEmpty(path) && AssetDatabase.IsValidFolder(path))
                    {
                        var guids = AssetDatabase.FindAssets("t:texture2D", new[] { path });
                        foreach (var guid in guids)
                        {
                            var texturePath = AssetDatabase.GUIDToAssetPath(guid);
                            var subSprites = AssetDatabase.LoadAllAssetsAtPath(texturePath);
                            foreach (var subSprite in subSprites)
                            {
                                if (!(subSprite is Sprite sprite1)) continue;
                                sprites.Add(sprite1);
                            }
                        }
                    }
                }

            return sprites.ToArray();
            /*
            //Method 3
            var sprites = new Sprite[atlas.spriteCount];
            atlas.GetSprites(sprites);
            return sprites;
        */
        }

        /*
         // not cached version
        public override BGSpriteWithAttributes Load(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, BGFieldUnitySprite.SpriteLocation location)
        {
            Sprite sprite = null;
            SpriteAtlas atlas = null;
            if (location.Location == BGFieldUnitySprite.LocationEnum.SpriteAtlas && !string.IsNullOrEmpty(location.AssetPath))
            {
                atlas = loaderManager.TryToLoad<SpriteAtlas>(location.AssetPath, loader);
                if (atlas != null && !string.IsNullOrEmpty(location.SubAssetPath))
                {
                    sprite = atlas.GetSprite(location.SubAssetPath);
                }
            }
            return new BGSpriteWithAttributes(sprite, this, atlas, location);
        }
        */

        protected override void SelectObjectInEditor(BGSpriteWithAttributes value, string path, BGAssetLoaderManagerA loaderManager, BGAssetLoaderA assetFieldAssetLoader)
        {
            if (value == null || value.parentObject == null || string.IsNullOrEmpty(path)) return;
            EditorGUIUtility.PingObject(value.parentObject);
        }

        public override void OnFileChosen(BGEntityViewContext context, BGFieldUnityAssetA<Sprite> field, BGEntity entity, BGAssetLoaderManagerA loaderManager, Object obj, string assetPath)
        {
            OnDrag(context, field, entity, loaderManager, obj, assetPath);
        }

        public override void OnDrag(BGEntityViewContext context, BGFieldUnityAssetA<Sprite> assetField, BGEntity entity, BGAssetLoaderManagerA loaderManager, Object obj, string assetPath)
        {
            var spriteAtlas = obj as SpriteAtlas;

            BGEditorUtility.ExitIf(spriteAtlas == null, "SpriteAtlas is null ");

            ChoseSpriteByParent(spriteAtlas, null, context, assetField, entity, loaderManager, assetPath, null);
        }

        protected override bool IsCurrent(Sprite current, string spriteName)
        {
            if (current != null && current.name.EndsWith("(Clone)")) spriteName += "(Clone)";
            return base.IsCurrent(current, spriteName);
        }

        protected override bool AdditionalHeader()
        {
            GUILayout.Space(4);
            var firstOnly = GUILayout.Toggle(BGEditorPrefs.ShowFirstSpriteOnly,
                new GUIContent("First only", "If sprite atlas has spritesheets, turning this toggle on will show only the first sprite from each spritesheet"), BGStyle.Editor_toggle);
            if (BGEditorPrefs.ShowFirstSpriteOnly != firstOnly)
            {
                BGEditorPrefs.ShowFirstSpriteOnly = firstOnly;
                return true;
            }

            return false;
        }

        protected override void AdditionalFilter(Sprite[] allSprites, List<Sprite> list)
        {
            if (!BGEditorPrefs.ShowFirstSpriteOnly || list.Count == 0) return;


            //group by path
            var parent2List = new Dictionary<string, List<Sprite>>();
            var noPathList = new List<Sprite>();
            foreach (var sprite in list)
            {
                var path = AssetDatabase.GetAssetPath(sprite);
                if (string.IsNullOrEmpty(path))
                {
                    noPathList.Add(sprite);
                    continue;
                }

                if (!parent2List.TryGetValue(path, out var sprites))
                {
                    sprites = new List<Sprite>();
                    parent2List[path] = sprites;
                }

                sprites.Add(sprite);
            }

            list.Clear();
            list.AddRange(noPathList);
            foreach (var pair in parent2List)
                if (pair.Value.Count <= 1) list.AddRange(pair.Value);
                else
                {
                    Sort(pair.Value);
                    list.Add(pair.Value[0]);
                }
        }

        //=============================================== CACHED
        private static readonly SpritesCache cache = new SpritesCache(double.MaxValue);

        public override BGSpriteWithAttributes Load(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, BGFieldUnitySprite.SpriteLocation location)
        {
            Sprite sprite = null;
            SpriteAtlas atlas = null;

            if (location.Location == BGFieldUnitySprite.LocationEnum.SpriteAtlas && !string.IsNullOrEmpty(location.AssetPath))
            {
                if (!cache.Get(location.FullPath, loader, out var data))
                {
                    atlas = loaderManager.TryToLoad<SpriteAtlas>(location.AssetPath, loader);
                    if (atlas != null && !string.IsNullOrEmpty(location.SubAssetPath)) sprite = atlas.GetSprite(location.SubAssetPath);

                    cache.Add(loader, location.FullPath, atlas, sprite);
                }
                else
                {
                    sprite = data.sprite;
                    atlas = data.parent as SpriteAtlas;
                }
            }

            var result = new BGSpriteWithAttributes(sprite, this, atlas, location);
            return result;
        }

        public static void ClearCache() => cache.Clear();

        private class PostProcessor : AssetPostprocessor
        {
            private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths) => ClearCache();
        }
    }
}