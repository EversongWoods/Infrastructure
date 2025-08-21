/*
<copyright file="BGEditorLocalizationIcon.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGEditorLocalizationIcon : BGBinaryResourceTexture
    {
        public const string LightThemeGuid = "a2f115c08cce77c47a8a46892e4adc29";
        public const string DarkThemeGuid = "84c806cd00fe2fa4caffe81d56fc7542";

        private static byte[] data;
        private static bool loadTried;

        public BGEditorLocalizationIcon(int offset, int length, int width, int height) : base(offset, length, width, height)
        {
        }

        protected override byte[] Data
        {
            get
            {
                if (data != null || loadTried) return data;

                loadTried = true;
                var guid = BGEditorPrefs.GuiSkin == 0 ? LightThemeGuid : DarkThemeGuid;
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (path == null) throw new Exception("Can not resolve BGLocalization resource asset with GUID: " + guid);
                data = BGEditorIcon.Unzip(File.ReadAllBytes(path));

                return data;
            }
        }

        public static void Reset()
        {
            data = null;
            loadTried = false;
        }
    }
}