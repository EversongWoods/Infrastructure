/*
<copyright file="BGStyleLocalization.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static partial class BGStyleLocalization
    {
        private static GUIStyle translationIn;
        private static GUIStyle translationOut;

        public static GUIStyle Get(ref GUIStyle style, Func<GUIStyle> getter, bool noTexture = false)
        {
            if (style == null || !noTexture && style.normal.background == null) style = getter();
            return style;
        }

        public static GUIStyle TranslationIn
        {
            get
            {
                switch (BGStyle.GuiSkin)
                {
                    case BGGuiSkin.Light:
                        return BGStyleLocalizationLight.TranslationIn;
                    case BGGuiSkin.Dark:
                        return BGStyleLocalizationDark.TranslationIn;
                    default:
                        throw new ArgumentException("BGStyle.GuiSkin");
                }
            }
        }

        public static GUIStyle TranslationOut
        {
            get
            {
                switch (BGStyle.GuiSkin)
                {
                    case BGGuiSkin.Light:
                        return BGStyleLocalizationLight.TranslationOut;
                    case BGGuiSkin.Dark:
                        return BGStyleLocalizationDark.TranslationOut;
                    default:
                        throw new ArgumentException("BGStyle.GuiSkin");
                }
            }
        }
    }
}