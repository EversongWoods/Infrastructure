/*
<copyright file="BGEditorIcon.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using System.IO.Compression;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGEditorIcon : BGBinaryResourceTexture
    {
        public const string LightThemeGuid = "ec0bc4e6002f4414ba35a9760c844c8f";
        public const string DarkThemeGuid = "0798f317076bff34dbbfc849eb881b6a";

        private static byte[] data;
        private static bool loadTried;

        public BGEditorIcon(int offset, int length, int width, int height) : base(offset, length, width, height)
        {
        }

        protected override byte[] Data
        {
            get
            {
                if (data != null || loadTried) return data;

                loadTried = true;
//                var guid = BGStyle.IsDark ? DarkThemeGuid : LightThemeGuid;
                var guid = BGEditorPrefs.GuiSkin == 0 ? LightThemeGuid : DarkThemeGuid;
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (path == null) throw new Exception("Can not resolve BGDatabase resource asset with GUID: " + guid);
                data = Unzip(File.ReadAllBytes(path));

                return data;
            }
        }

        public static byte[] Unzip(byte[] input)
        {
            using (var deflateStream = new DeflateStream(new MemoryStream(input), CompressionMode.Decompress))
            {
                using (var outputStream = new MemoryStream())
                {
                    CopyTo(deflateStream, outputStream);
                    return outputStream.ToArray();
                }
            }
        }

        public static void CopyTo(Stream input, Stream output)
        {
            var buffer = new byte[64 * 1024];
            int bytesRead;
            while ((bytesRead = input.Read(buffer, 0, buffer.Length)) > 0) output.Write(buffer, 0, bytesRead);
        }

        public static void ResetStyles()
        {
            data = null;
            loadTried = false;
        }
    }
}