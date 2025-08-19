/*
<copyright file="BGEditorLocalizationIcon.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using UnityEngine;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGEditorLocalizationIcon : BGBinaryResourceTexture
    {
        private static byte[] data;
        private static bool loadTried;

        public override string DarkResPath => $"BansheeGz/BGLocalization/Editor/Res/BGLocalizationDarkSkin.dat";

        public BGEditorLocalizationIcon(int offset, 
            int length,
            int width,
            int height) 
            : base(offset, length, width, height)
        {
        }

        protected override byte[] Data
        {
            get
            {
                if (data != null || loadTried) return data;

                loadTried = true;
                var path = Path.Combine(Directory.GetParent(Application.dataPath).FullName, PackagePath, DarkResPath);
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