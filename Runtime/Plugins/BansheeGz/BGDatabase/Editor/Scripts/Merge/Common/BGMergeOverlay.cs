/*
<copyright file="BGMergeOverlay.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGMergeOverlay
    {
        public static void Overlay<T>(TextureProviderA<T> textureProvider, T modelOperation)
        {
            if (!BGEditorUtility.EventIsRepaint) return;
            var lastRect = GUILayoutUtility.GetLastRect();
            GUI.DrawTexture(lastRect, textureProvider[modelOperation]);
        }

        public abstract class TextureProviderA<T>
        {
            private readonly Dictionary<T, Texture2D> key2Texture = new Dictionary<T, Texture2D>();

            public TextureProviderA() => Init();

            protected abstract void Init();

            public Texture2D this[T key] => key2Texture[key];

            protected void Add(T key, Texture2D texture2D) => key2Texture.Add(key, texture2D);

            protected static Texture2D New(byte R, byte G, byte B) => BGEditorUtility.Texture1X1(new Color32(R, G, B, 35));
        }

        private static Texture2D redTexture;

        public static Texture2D RedTexture
        {
            get
            {
                if (redTexture != null) return redTexture;
                BGEditorUtility.Texture1X1(ref redTexture, () => new Color(1f, 0f, 0f, 0.1f));
                return redTexture;
            }
        }

        private static Texture2D greenTexture;

        public static Texture2D GreenTexture
        {
            get
            {
                if (greenTexture != null) return greenTexture;
                BGEditorUtility.Texture1X1(ref greenTexture, () => new Color(0f, 1f, 0f, 0.1f));
                return greenTexture;
            }
        }
    }
}