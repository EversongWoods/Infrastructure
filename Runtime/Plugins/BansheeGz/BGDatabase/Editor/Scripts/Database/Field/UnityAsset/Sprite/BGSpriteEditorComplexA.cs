/*
<copyright file="BGSpriteEditorComplexA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.U2D;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGSpriteEditorComplexA : BGSpriteEditor
    {
        private static Texture2D currentTexture;
        private string filter;

        public static Texture2D CurrentTexture => BGEditorUtility.Texture1X1(ref currentTexture, () => new Color32(255, 0, 0, 255));

        public override bool ManageButtonClick => true;

        protected abstract Sprite[] SpritesGetter(Object parent);

        protected virtual void NoSprites()
        {
        }

        protected abstract void SpriteSetter(Sprite sprite, string atlasPath,
            BGFieldUnityAssetA<Sprite> assetField, BGEntity entity, BGEntityViewContext context, BGAssetLoaderManagerA loaderManager);

        public override void ChoseSpriteByParent(Object parent, Sprite current, BGEntityViewContext context, BGFieldUnityAssetA<Sprite> assetField, BGEntity entity,
            BGAssetLoaderManagerA loaderManager, string parentPath, Action<BGPopup> additionalGui)
        {
            var width = 800;
            var allSprites = SpritesGetter(parent);
            var sprites = Filter(allSprites);

            var size = BGEditorPrefs.SpritePreviewSize;
            var scrollView = new BGScrollView();

            var headerMessage = "";
            switch (parent)
            {
                case SpriteAtlas _:
                    headerMessage = "(SpriteAtlas: " + AssetDatabase.GetAssetPath(parent) + ")";
                    break;
                case Texture2D _:
                    headerMessage = "(SpriteSheet: " + AssetDatabase.GetAssetPath(parent) + ")";
                    break;
                case GameObject _:
                    headerMessage = "(PSB: " + AssetDatabase.GetAssetPath(parent) + ")";
                    break;
            }

            var window = BGPopup.GetPopup("Choose a sprite " + headerMessage, popup =>
            {
                BGEditorUtility.Horizontal(BGStyle.Editor_HelpBox, () =>
                {
                    BGEditorUtility.Toggle(new GUIContent("Sort alphabetical", "Sort sprites alphabetical"), BGEditorPrefs.SortSpritesAlphabetical, b =>
                    {
                        BGEditorPrefs.SortSpritesAlphabetical = b;
                        sprites = Filter(allSprites);
                    });
                    GUILayout.Space(4);
                    // size = EditorGUILayout.IntSlider("Scale", size, 64, 156);
                    BGEditorUtility.Label("Scale", 50);
                    var newSize = (int)GUILayout.HorizontalSlider(size, BGEditorPrefs.minSpritePreview, BGEditorPrefs.maxSpritePreview, GUILayout.Width(80));
                    if (newSize != size)
                    {
                        size = newSize;
                        BGEditorPrefs.SpritePreviewSize = size;
                    }

                    GUILayout.Space(4);
                    // BGEditorUtility.Label("Stretch", 60);
                    var stretch = GUILayout.Toggle(BGEditorPrefs.SpritePreviewStretch, "Stretch", BGStyle.Editor_toggle);
                    if (BGEditorPrefs.SpritePreviewStretch != stretch) BGEditorPrefs.SpritePreviewStretch = stretch;

                    GUILayout.Space(4);

                    BGEditorUtility.Label("Filter");
                    var newFilter = GUILayout.TextField(filter ?? "", BGStyle.Editor_textField, GUILayout.Width(80));
                    if (!string.Equals(newFilter, filter))
                    {
                        filter = newFilter;
                        sprites = Filter(allSprites);
                    }

                    var hasFilterValue = !string.IsNullOrEmpty(filter);
                    using (BGUsingEditor.DisableGUI(!hasFilterValue))
                    {
                        var style = hasFilterValue ? BGStyle.ButtonClearFilterActive : BGStyle.ButtonClearFilter;
                        var buttonSize = 19;
                        style = new GUIStyle(style) { fixedHeight = buttonSize, fixedWidth = buttonSize };
                        if (GUILayout.Button("", style, BGEditorUtility.GetOptions(buttonSize, buttonSize)))
                        {
                            filter = null;
                            sprites = Filter(allSprites);
                        }
                    }

                    var spritesCount = sprites?.Length ?? 0;
                    GUILayout.Label(new GUIContent(spritesCount + "/" + allSprites.Length, "Number of shown sprites/total sprites amount"),
                        spritesCount == allSprites.Length
                            ? BGStyle.Editor_label
                            : new GUIStyle(BGStyle.Editor_label)
                            {
                                normal =
                                {
                                    textColor = Color.red
                                }
                            });

                    if (AdditionalHeader()) sprites = Filter(allSprites);

                    GUILayout.FlexibleSpace();
                });

                scrollView.Gui(() =>
                {
                    if (sprites == null || sprites.Length == 0)
                    {
                        if (!string.IsNullOrEmpty(filter)) BGEditorUtility.HelpBox("No sprites were found with name filter=[" + filter + "]", MessageType.Warning);
                        else NoSprites();
                    }
                    else
                    {
                        var space = 4;
                        var rowColumnsCount = (int)Mathf.Floor((width - 26) / (float)(size + space)) - 1;
                        for (var i = 0; i < sprites.Length; i++)
                        {
                            BGEditorUtility.Horizontal(() =>
                            {
                                var maxColumn = i + rowColumnsCount;
                                if (maxColumn >= sprites.Length) maxColumn = sprites.Length - 1;
                                for (var j = i; j <= maxColumn; j++)
                                {
                                    var sprite = sprites[j];
                                    var spriteName = GetSpriteName(sprite);
                                    var guiLayoutOptions = BGEditorUtility.GetOptions(size, size + BGEditorPrefs.minSpritePreview);
                                    var buttonPressed = GUILayout.Button("", BGStyle.Button, guiLayoutOptions);
                                    var rect = GUILayoutUtility.GetLastRect();
                                    var iconRect = new Rect(rect) { x = rect.x + 2, y = rect.y + 2, width = size - 4, height = size - 4 };
                                    try
                                    {
                                        DrawTexturePreview(iconRect, sprite, BGEditorPrefs.SpritePreviewStretch);
                                    }
                                    catch
                                    {
                                        GUI.DrawTexture(iconRect, sprite.texture);
                                    }

                                    if (IsCurrent(current, sprite.name)) DrawCurrentIndicator(rect);

                                    GUI.Label(new Rect(rect) { height = size, y = rect.y + size }, spriteName, new GUIStyle(BGStyle.Editor_label) { wordWrap = true });
                                    GUILayout.Space(space);

                                    if (!buttonPressed) continue;

                                    // Set value
                                    SpriteSetter(sprite, parentPath, assetField, entity, context, loaderManager);
                                    popup.Close();
//                                GUIUtility.ExitGUI();
                                }

                                i = maxColumn;
                            });

                            GUILayout.Space(4);
                        }
                    }
                }, false, false);

                if (additionalGui != null)
                    BGEditorUtility.TabPanel("Current value", () =>
                    {
                        additionalGui(popup);
                    });
            }, null, w => BGEditorUtility.SaveWindowPosition(w, BGEditorPrefs.WindowPositionAssetCKey));
            BGEditorUtility.ShowWindowWithPosition(window, BGEditorPrefs.WindowPositionAssetCKey, width, additionalGui == null ? 600 : 700);
        }

        protected virtual bool IsCurrent(Sprite current, string spriteName)
        {
            return current != null && current.name == spriteName;
        }

        protected virtual bool AdditionalHeader()
        {
            return false;
        }

        protected virtual void AdditionalFilter(Sprite[] allSprites, List<Sprite> list)
        {
        }

        private Sprite[] Filter(Sprite[] allSprites)
        {
            var list = new List<Sprite>(allSprites);
            if (!string.IsNullOrEmpty(filter))
                list.RemoveAll(sprite =>
                {
                    var spriteName = GetSpriteName(sprite);
                    if (string.IsNullOrEmpty(spriteName)) return true;
                    return spriteName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0;
                });

            AdditionalFilter(allSprites, list);
            if (BGEditorPrefs.SortSpritesAlphabetical && list.Count > 1) Sort(list);
            return list.ToArray();
        }

        protected static void Sort(List<Sprite> list)
        {
            list.Sort((s1, s2) => string.CompareOrdinal(s1.name, s2.name));
        }

        private void DrawCurrentIndicator(Rect iconRect)
        {
            var lineThickness = 2;
            var texture = CurrentTexture;
            GUI.DrawTextureWithTexCoords(new Rect(iconRect) { width = lineThickness }, texture, new Rect(0, 0, 1, 1));
            GUI.DrawTextureWithTexCoords(new Rect(iconRect) { x = iconRect.xMax - lineThickness, width = lineThickness }, texture, new Rect(0, 0, 1, 1));
            GUI.DrawTextureWithTexCoords(new Rect(iconRect) { height = lineThickness }, texture, new Rect(0, 0, 1, 1));
            GUI.DrawTextureWithTexCoords(new Rect(iconRect) { y = iconRect.yMax - lineThickness, height = lineThickness }, texture, new Rect(0, 0, 1, 1));
        }

        private void DrawTexturePreview(Rect position, Sprite sprite, bool stretch)
        {
            var fullSize = new Vector2(sprite.texture.width, sprite.texture.height);
            var size = new Vector2(sprite.textureRect.width, sprite.textureRect.height);

            var coords = sprite.textureRect;
            coords.x /= fullSize.x;
            coords.width /= fullSize.x;
            coords.y /= fullSize.y;
            coords.height /= fullSize.y;
            if (stretch)
            {
            }
            else
            {
                Vector2 ratio;
                ratio.x = position.width / size.x;
                ratio.y = position.height / size.y;
                var minRatio = Mathf.Min(ratio.x, ratio.y);

                var center = position.center;
                position.width = size.x * minRatio;
                position.height = size.y * minRatio;
                position.center = center;
            }

            GUI.DrawTextureWithTexCoords(position, sprite.texture, coords);
        }

        protected class SpritesCache
        {
            private double Period = Random.Range(1.4f, 1.6f);
            private Dictionary<string, SpriteWithParent> path2SpriteResources = new Dictionary<string, SpriteWithParent>();
            private Dictionary<string, SpriteWithParent> path2SpriteAddressables = new Dictionary<string, SpriteWithParent>();
            private Dictionary<string, SpriteWithParent> path2SpriteOther = new Dictionary<string, SpriteWithParent>();

            private double lastUpdated;

            internal SpritesCache()
            {
            }

            internal SpritesCache(double Period) => this.Period = Period;

            internal bool Get(string fullPath, BGAssetLoaderA loader, out SpriteWithParent result)
            {
                if (EditorApplication.timeSinceStartup > lastUpdated + Period) Clear();
                var dict = GetDict(loader);

                return dict.TryGetValue(fullPath, out result) && result?.sprite != null;
            }

            private Dictionary<string, SpriteWithParent> GetDict(BGAssetLoaderA loader)
            {
                Dictionary<string, SpriteWithParent> dict;
                switch (loader)
                {
                    case BGAssetLoaderResources _:
                        dict = path2SpriteResources;
                        break;
                    case BGAssetLoaderAddressables _:
                        dict = path2SpriteAddressables;
                        break;
                    default:
                        dict = path2SpriteOther;
                        break;
                }

                return dict;
            }

            public void Clear()
            {
                lastUpdated = EditorApplication.timeSinceStartup;
                path2SpriteResources.Clear();
                path2SpriteAddressables.Clear();
                path2SpriteOther.Clear();
            }

            public void Add(BGAssetLoaderA loader, string fullPath, Object parent, Sprite sprite)
            {
                var dict = GetDict(loader);
                dict[fullPath] = new SpriteWithParent { parent = parent, sprite = sprite };
            }

            internal class SpriteWithParent
            {
                public Object parent;
                public Sprite sprite;
            }
        }
    }
}