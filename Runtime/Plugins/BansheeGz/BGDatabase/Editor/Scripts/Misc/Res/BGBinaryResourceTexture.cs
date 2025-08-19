/*
<copyright file="BGBinaryResourceTexture.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGBinaryResourceTexture : BGBinaryResourceA
    {
        private readonly int width;
        private readonly int height;

        public virtual string PackagePath => "Packages/Infrastructure/Runtime/Plugins";
        public virtual string DarkResPath => "BansheeGz/BGDatabase/Editor/Res/BGDatabaseDarkSkin.dat";

        private Texture2D texture;



        public Texture2D Texture
        {
            get
            {
                if (texture != null) return texture;


                var data = Data;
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

        public BGBinaryResourceTexture(int offset, int length, int width, int height) : base(offset, length)
        {
            this.width = width;
            this.height = height;
        }

        public void ReleaseTexture()
        {
            if (texture == null) return;
            Object.DestroyImmediate(texture, false);
            texture = null;
        }
    }
}