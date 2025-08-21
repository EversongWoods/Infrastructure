/*
<copyright file="BGUnityObjectChooser.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGUnityObjectChooser
    {
        private static string filter;
        private static BGScrollView scrollView = new BGScrollView();

        private static Texture2D currentTexture;

        public static Texture2D CurrentTexture => BGEditorUtility.Texture1X1(ref currentTexture, () => new Color32(255, 0, 0, 255));

        public static void Show(List<Object> objects, string path, string currentValue, Action<BGPopup> additionalGui, Action<Object> onSelect)
        {
            var allObjects = Filter(objects);
            var window = BGPopup.GetPopup("Choose a sub-asset from [" + path + "]", popup =>
            {
                BGEditorUtility.Horizontal(BGStyle.Editor_HelpBox, () =>
                {
                    BGEditorUtility.Toggle(new GUIContent("Sort alphabetical", "Sort assets alphabetical"), BGEditorPrefs.SortSpritesAlphabetical, b =>
                    {
                        BGEditorPrefs.SortSpritesAlphabetical = b;
                        allObjects = Filter(objects);
                    });
                    GUILayout.Space(4);

                    BGEditorUtility.Label("Filter");
                    var newFilter = GUILayout.TextField(filter ?? "", BGStyle.Editor_textField, GUILayout.Width(80));
                    if (!string.Equals(newFilter, filter))
                    {
                        filter = newFilter;
                        allObjects = Filter(objects);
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
                            allObjects = Filter(objects);
                        }
                    }

                    GUILayout.FlexibleSpace();
                });

                scrollView.Gui(() =>
                {
                    if (allObjects == null || allObjects.Count == 0)
                    {
                        if (!string.IsNullOrEmpty(filter)) BGEditorUtility.HelpBox("No assets were found with name filter=[" + filter + "]", MessageType.Warning);
                        else BGEditorUtility.HelpBox("No assets were found", MessageType.Warning);
                    }
                    else
                    {
                        var height = 32;
                        for (var i = 0; i < allObjects.Count; i++)
                        {
                            var asset = allObjects[i];
                            BGEditorUtility.Horizontal(BGStyle.TableBack, () =>
                            {
                                var assetName = asset.name;
                                // GUILayout.Label("", BGStyle.TableBack, BGEditorUtility.GetOptions(height, height));
                                // var iconRect = GUILayoutUtility.GetLastRect();
                                var iconRect = GUILayoutUtility.GetRect(height, height, BGEditorUtility.GetOptions(height, height));
                                if (BGEditorUtility.EventIsRepaint)
                                {
                                    var preview = AssetPreview.GetAssetPreview(asset);
                                    if (preview == null) preview = AssetPreview.GetMiniThumbnail(asset);
                                    if (preview != null) GUI.DrawTexture(BGEditorUtility.AddPadding(iconRect, 2), preview);
                                }


                                var buttonPressed = GUILayout.Button(assetName, BGStyle.Button, GUILayout.Height(height), GUILayout.ExpandWidth(true));
                                if (!buttonPressed) return;


                                onSelect(asset);
                                popup.Close();
//                                GUIUtility.ExitGUI();
                            }, GUILayout.Height(height));
                            if (currentValue != null && string.Equals(currentValue, asset.name)) HighlightCurrent();
                        }
                    }
                }, false, false);

                if (additionalGui != null)
                    BGEditorUtility.TabPanel("Current value", () =>
                    {
                        additionalGui(popup);
                    });
            }, null, w => BGEditorUtility.SaveWindowPosition(w, BGEditorPrefs.WindowPositionAssetCKey));
            BGEditorUtility.ShowWindowWithPosition(window, BGEditorPrefs.WindowPositionAssetCKey, 600, additionalGui == null ? 600 : 700);
        }

        private static void HighlightCurrent()
        {
            if (!BGEditorUtility.EventIsRepaint) return;

            var iconRect = GUILayoutUtility.GetLastRect();
            var lineThickness = 2;
            var texture = CurrentTexture;
            GUI.DrawTextureWithTexCoords(new Rect(iconRect) { width = lineThickness }, texture, new Rect(0, 0, 1, 1));
            GUI.DrawTextureWithTexCoords(new Rect(iconRect) { x = iconRect.xMax - lineThickness, width = lineThickness }, texture, new Rect(0, 0, 1, 1));
            GUI.DrawTextureWithTexCoords(new Rect(iconRect) { height = lineThickness }, texture, new Rect(0, 0, 1, 1));
            GUI.DrawTextureWithTexCoords(new Rect(iconRect) { y = iconRect.yMax - lineThickness, height = lineThickness }, texture, new Rect(0, 0, 1, 1));
        }

        private static List<Object> Filter(List<Object> allAssets)
        {
            var list = new List<Object>(allAssets);
            if (!string.IsNullOrEmpty(filter))
                list.RemoveAll(asset =>
                {
                    var assetName = asset.name;
                    if (string.IsNullOrEmpty(assetName)) return true;
                    return assetName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0;
                });

            if (BGEditorPrefs.SortSpritesAlphabetical && list.Count > 1) Sort(list);
            return list;
        }

        protected static void Sort(List<Object> list)
        {
            list.Sort((s1, s2) => string.CompareOrdinal(s1.name, s2.name));
        }
    }
}