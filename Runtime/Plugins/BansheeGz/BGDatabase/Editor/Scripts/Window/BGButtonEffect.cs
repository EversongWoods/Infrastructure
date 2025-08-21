/*
<copyright file="BGButtonEffect.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGButtonEffect : IDisposable
    {
        private enum State : byte
        {
            FadeIn,
            Show,
            FadeOut,
            Disposed,
        }

        private static Texture2D texture;

        private static readonly GUIStyle style = new GUIStyle(BGStyle.Editor_label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold,
            normal = { textColor = Color.white }
        };

        private const float FadeInPeriod = .3f;
        private const float ShowPeriod = 1f;
        private const float FadeOutPeriod = .3f;

        private const float FadeInAndShowPeriod = FadeInPeriod + ShowPeriod;
        private const float DurationPeriod = FadeInAndShowPeriod + FadeOutPeriod;

        private static Texture2D Texture => BGEditorUtility.Texture1X1(ref texture, () => new Color(0f, 0.5f, 0.57f));

        private readonly EditorWindow window;
        private readonly float started;
        private readonly int id;

        private State state = State.FadeIn;

        public BGButtonEffect(EditorWindow window, int id)
        {
            this.window = window;
            this.id = id;
            started = Time.realtimeSinceStartup;
            window.Repaint();
        }

        public void Process(ref BGButtonEffect effect, int id, Rect position)
        {
            if (!BGEditorUtility.EventIsRepaint) return;
            if (this.id != id) return;
            var elapsed = Time.realtimeSinceStartup - started;
            switch (state)
            {
                case State.FadeIn:
                    if (elapsed > FadeInPeriod)
                    {
                        state = State.Show;
                        ModifyTexture(1);
                    }
                    else ModifyTexture(elapsed / FadeInPeriod);

                    break;
                case State.Show:
                    if (elapsed > FadeInAndShowPeriod) state = State.FadeOut;
                    break;
                case State.FadeOut:
                    if (elapsed > DurationPeriod) effect = null;
                    else ModifyTexture(1 - (elapsed - FadeInAndShowPeriod) / FadeOutPeriod);
                    break;
                case State.Disposed:
                    return;
                default:
                    throw new ArgumentOutOfRangeException(nameof(state));
            }

            DrawOverlay(position);
        }

        public void Dispose() => state = State.Disposed;

        private void DrawOverlay(Rect position)
        {
            var indent = BGEditorUtility.AddPadding(position, 1);

            GUI.DrawTextureWithTexCoords(indent, Texture, new Rect(0, 0, 1, 1));
            GUI.Label(indent, "OK", style);
            window.Repaint();
        }


        private static void ModifyTexture(float alpha)
        {
            var text = Texture;
            var pixel = text.GetPixel(0, 0);
            var newPixel = new Color(pixel.r, pixel.g, pixel.b, alpha);
            text.SetPixel(0, 0, newPixel);
            text.Apply(false);

            style.normal.textColor = new Color(1, 1, 1, alpha);
        }
    }
}