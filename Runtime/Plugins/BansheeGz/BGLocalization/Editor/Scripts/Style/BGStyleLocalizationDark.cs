/*
<copyright file="BGStyleLocalizationDark.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGStyleLocalizationDark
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
                return Get(ref translationIn, () => new GUIStyle
                {
                    border = new RectOffset(4, 4, 4, 4),
                    normal =
                    {
                        background = BGLocalizationResources.BGTranslationIn.Texture
                    }
                });
            }
        }

        public static GUIStyle TranslationOut
        {
            get
            {
                return Get(ref translationOut, () => new GUIStyle
                {
                    border = new RectOffset(4, 4, 4, 4),
                    normal =
                    {
                        background = BGLocalizationResources.BGTranslationOut.Texture
                    }
                });
            }
        }
    }
}