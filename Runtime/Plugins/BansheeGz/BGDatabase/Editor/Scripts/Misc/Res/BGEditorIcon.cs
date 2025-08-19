/*
<copyright file="BGEditorIcon.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.CodeDom;
using System.IO;
using System.IO.Compression;

using UnityEditor;
using UnityEditor.Experimental;

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEditorIcon : BGBinaryResourceTexture
    {
        private static byte[] data;
        private static bool loadTried;

        public BGEditorIcon(int offset, int length, int width, int height) : base(offset, length, width, height)
        {
        }

        protected override byte[] Data
        {
            get
            {
                if (data != null || loadTried)
                    return data;

                loadTried = true;
                var path = Path.Combine(Directory.GetParent(Application.dataPath).FullName, PackagePath, DarkResPath);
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