/*
<copyright file="BGColoringFieldTree.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGColoringFieldTree : BGTreeViewMeta
    {
        private Texture2D greyTexture;
        private readonly Dictionary<BGId, Tuple<Color, Texture2D>> fieldId2Texture = new Dictionary<BGId, Tuple<Color, Texture2D>>();

        public BGColoringFieldTree() : base(new TreeConfig
        {
            IncludeFields = true,
        })
        {
        }

        protected override void ItemUi(BGMetaObject obj, GUIStyle guiStyle, bool isCurrent)
        {
            var styleNo = isCurrent ? BGStyle.CellSelected : BGStyle.Cell;

            if (obj is BGMetaEntity meta)
            {
                //================================== meta
                GUILayout.Label("Meta [" + meta.DisplayName + "] " + meta.Name, styleNo, GUILayout.ExpandWidth(true),
                    GUILayout.Height(BGEditorUtility.MinRowHeight));
            }
            else
            {
                //===================================  field
                var field = (BGField)obj;

                GUILayout.Label("Field: [" + field.DisplayName + "] " + obj.Name, styleNo, GUILayout.ExpandWidth(true),
                    GUILayout.Height(BGEditorUtility.MinRowHeight));

                if (BGEditorUtility.EventIsRepaint)
                {
                    var fieldsSettings = BGColoringSettings.Model.GetFieldsSetting(field.MetaId);
                    if (fieldsSettings != null)
                    {
                        var settings = fieldsSettings.GetFieldSetting(field.Id);
                        if (settings != null)
                        {
                            Texture2D overlay;
                            string text = null;
                            if (settings.Mode == BGColoringModelField.BGColoringModeEnum.SolidColor)
                            {
                                if (fieldId2Texture.TryGetValue(field.Id, out var tuple))
                                {
                                    if (tuple.Item1 == settings.Color) overlay = tuple.Item2;
                                    else
                                    {
                                        Object.DestroyImmediate(tuple.Item2);
                                        overlay = Set(settings, field.Id);
                                    }
                                }
                                else overlay = Set(settings, field.Id);
                            }
                            else
                            {
                                overlay = BGEditorUtility.Texture1X1(ref greyTexture, () => new Color(0, 0, 0, .2f));
                                text = " ?";
                            }

                            DrawSquareOverlay(overlay, text);
                        }
                    }
                }
            }
        }

        private Texture2D Set(BGColoringModelField settings, BGId fieldId)
        {
            var t = Tuple.Create(settings.Color, BGEditorUtility.Texture1X1(settings.Color));
            fieldId2Texture[fieldId] = t;
            return t.Item2;
        }

        public override void Gui()
        {

            BGEditorUtility.Horizontal(() =>
            {
                //------------------- header
                if (GUILayout.Button("Expand All", BGStyle.Button))
                {
                    foreach (var root in Roots) root.Collapsed = false;
                    GUIUtility.ExitGUI();
                }

                if (GUILayout.Button("Collapse All", BGStyle.Button))
                {
                    foreach (var root in Roots) root.Collapsed = true;
                    GUIUtility.ExitGUI();
                }

                if (GUILayout.Button("Refresh", BGStyle.Button))
                {
                    Rebuild();
                }
            });


            try
            {
                base.Gui();
            }
            catch (ExitGUIException)
            {
                throw;
            }
            catch
            {
                Rebuild();
                GUIUtility.ExitGUI();
            }
        }

        internal static void DrawSquareOverlay(Texture2D overlay, string text)
        {
            var lastRect = GUILayoutUtility.GetLastRect();
            var rect = new Rect(
                lastRect.xMax - BGEditorUtility.MinRowHeight,
                lastRect.y,
                BGEditorUtility.MinRowHeight,
                BGEditorUtility.MinRowHeight
            );
            GUI.DrawTexture(rect, overlay, ScaleMode.StretchToFill);
            if (text != null)
                GUI.Label(rect, text, new GUIStyle
                {
                    fontSize = 18,
                    normal = { textColor = Color.white }
                });
        }
    }
}