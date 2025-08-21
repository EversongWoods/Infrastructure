/*
<copyright file="BGUiIcon.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using System.IO.Compression;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase
{
    public class BGUiIcon 
    {

        private readonly int offset;
        private readonly int length;

        public int Offset
        {
            get { return offset; }
        }

        public int Length
        {
            get { return length; }
        }

        private static byte[] data;
        private static byte[] unzippedData;

        private readonly int width;
        private readonly int height;

        private Texture2D texture;

        public Texture2D Texture
        {
            get
            {
                if (texture != null) return texture;
                
                
                var data = UnzippedData;
                if (data == null) throw new Exception("Can not access data stream to load resource: stream is null");
                if (data.Length < Offset + Length) throw new Exception("Can not read resource from stream: not enough data: " + data.Length + "<" + (Offset + Length));

                texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
/*
                //this wont compile without unsafe switch for compiler
                unsafe
                {
                    fixed (byte* p = data)
                    {
                        var ptr = new IntPtr(((IntPtr) p).ToInt64() + sizeof(byte) * Offset);
                        texture.LoadRawTextureData(ptr, Length);
                    }
                }
*/

                //this is probably much slower than using  unsafe code above
                var textureData = new byte[Length];
                Buffer.BlockCopy(data, Offset, textureData, 0, Length);
                texture.LoadRawTextureData(textureData);
                    
                texture.Apply();
                    
                Object.DontDestroyOnLoad(texture);
                texture.hideFlags = HideFlags.DontUnloadUnusedAsset;

                return texture;
            }
        }

        public BGUiIcon(int offset, int length)
        {
            this.offset = offset;
            this.length = length;
        }

        public BGUiIcon(int offset, int length, int width, int height) : this(offset, length)
        {
            this.width = width;
            this.height = height;
        }


        public static byte[] Data
        {
            private get => data;
            set => data = value;
        }

        private static byte[] UnzippedData
        {
            get
            {
                if (unzippedData != null) return unzippedData;
                if(data==null) throw new Exception("Resources was not set!");
                unzippedData = Unzip(data);
                return unzippedData;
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
    }
    
}
