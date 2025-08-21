/*
<copyright file="BGTabbedViewCompact.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// Tabbed view with compact header like the one under configuration tab
    /// </summary>
    public class BGTabbedViewCompact : BGTabbedView
    {
        private static Texture2D lineTextureLight;
        private static Texture2D lineTextureDark;

        private static Texture2D LineTextureLight => BGEditorUtility.Texture1X1(ref lineTextureLight, () => new Color32(89, 186, 209, 255));

        private static Texture2D LineTextureDark => BGEditorUtility.Texture1X1(ref lineTextureDark, () => new Color32(53, 53, 53, 255));

        public bool ExpandHeight { get; set; }

        public Action OnAfterToolbarDraw;
        public BGTabbedViewCompact(string[] options, BGView[] views) : base(options, views)
        {
        }

        public override void Toolbar()
        {
            var oldValue = SelectedTab;
            var xMin = 0f;
            var xMax = 0f;
            BGEditorUtility.Horizontal(() =>
            {
                var guiDisabled = !GUI.enabled;
                if (guiDisabled) GUI.enabled = true;
                var buttonHeight = 0f;
                for (var i = 0; i < Options.Length; i++)
                {
                    var option = Options[i];
                    if (GUILayout.Button(option, oldValue == i ? BGStyle.TabCompactActive : BGStyle.TabCompact, GUILayout.Height(19))) SelectedTab = i;
                    var rect = GUILayoutUtility.GetLastRect();
                    buttonHeight = rect.height;
                    if (i == 0) xMin = rect.x;

                    GUILayout.Space(1);
                    var lastRect = GUILayoutUtility.GetLastRect();
                    if (BGEditorUtility.EventIsRepaint)
                        GUI.DrawTextureWithTexCoords(
                            new Rect(lastRect) { height = buttonHeight },
                            BGBinaryResources.BGTabCompactUnderline.Texture,
                            new Rect(0, 0, 1, 1)
                        );
                }
                
                GUILayout.FlexibleSpace();
                if (BGEditorUtility.EventIsRepaint)
                {
                    var lastRect = GUILayoutUtility.GetLastRect();
                    xMax = lastRect.xMax;
                    GUI.DrawTextureWithTexCoords(new Rect(lastRect) { height = buttonHeight }, BGBinaryResources.BGTabCompactUnderline.Texture, new Rect(0, 0, 1, 1));
                }
                OnAfterToolbarDraw?.Invoke();                    

                if (guiDisabled) GUI.enabled = false;
            });

            if (oldValue != SelectedTab)
            {
                GUIUtility.hotControl = 0;
                GUIUtility.keyboardControl = 0;
                Views[SelectedTab].Reset();
                FireSelectedChanged();
            }

            GUILayout.Space(3);
            if (BGEditorUtility.EventIsRepaint)
                GUI.DrawTextureWithTexCoords(
                    new Rect(GUILayoutUtility.GetLastRect()) { x = xMin, width = xMax - xMin },
                    BGStyle.GuiSkin == BGGuiSkin.Light ? LineTextureLight : LineTextureDark, new Rect(0, 0, 1, 1)
                );
        }

        public override void View()
        {
            BGEditorUtility.Vertical(BGStyle.TabCompactBack, () =>
            {
                Views[SelectedTab].Gui();
            }, ExpandHeight ? GUILayout.ExpandHeight(true) : GUILayout.MinHeight(40));
        }
    }
}