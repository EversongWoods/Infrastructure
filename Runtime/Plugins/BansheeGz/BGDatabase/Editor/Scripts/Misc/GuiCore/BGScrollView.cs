/*
<copyright file="BGScrollView.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGScrollView
    {
        private static GUISkin skin;
        private Vector2 position;
        public event Action OnChange;

        private static GUISkin Skin
        {
            get
            {
                if (skin != null && skin.horizontalScrollbar.normal.background != null) return skin;

                if (skin == null) skin = ScriptableObject.CreateInstance<GUISkin>();

                //===========================   horizontal
                skin.horizontalScrollbar = new GUIStyle
                {
                    fixedHeight = 15,
                    border = new RectOffset(4, 4, 4, 4),
                    margin = new RectOffset(4, 4, 1, 4),
                    normal =
                    {
                        background = BGBinaryResources.BGHScrollBack.Texture
                    }
                };

                skin.horizontalScrollbarThumb = new GUIStyle
                {
                    fixedHeight = 13,
                    border = new RectOffset(6, 6, 6, 6),
                    padding = new RectOffset(6, 6, 0, 0),
                    overflow = new RectOffset(0, 0, -1, 1),
                    normal =
                    {
                        background = BGBinaryResources.BGHScrollThumb.Texture
                    }
                };

                skin.horizontalScrollbarLeftButton = new GUIStyle
                {
                    fixedWidth = 15,
                    normal =
                    {
                        background = BGBinaryResources.BGHScrollLeft.Texture
                    }
                };

                skin.horizontalScrollbarRightButton = new GUIStyle
                {
                    fixedWidth = 15,
                    normal =
                    {
                        background = BGBinaryResources.BGHScrollRight.Texture
                    }
                };

                //===========================   vertical
                skin.verticalScrollbar = new GUIStyle
                {
                    fixedWidth = 15,
                    border = new RectOffset(0, 0, 9, 9),
                    margin = new RectOffset(1, 4, 4, 4),
                    padding = new RectOffset(0, 0, 1, 1),
                    normal =
                    {
                        background = BGBinaryResources.BGVScrollBack.Texture
                    }
                };

                skin.verticalScrollbarThumb = new GUIStyle
                {
                    fixedWidth = 15,
                    border = new RectOffset(6, 6, 6, 6),
                    padding = new RectOffset(0, 0, 6, 6),
                    overflow = new RectOffset(-1, -1, 0, 0),
                    normal =
                    {
                        background = BGBinaryResources.BGVScrollThumb.Texture
                    }
                };

                skin.verticalScrollbarUpButton = new GUIStyle
                {
                    fixedHeight = 15,
                    normal =
                    {
                        background = BGBinaryResources.BGVScrollTop.Texture
                    }
                };

                skin.verticalScrollbarDownButton = new GUIStyle
                {
                    fixedHeight = 15,
                    normal =
                    {
                        background = BGBinaryResources.BGVScrollBottom.Texture
                    }
                };

                return skin;
            }
        }

        public Vector2 Position
        {
            get => position;
            set
            {
                position = value;
                OnChange?.Invoke();
            }
        }


        public void Gui(BGView view, bool alwaysShowHorizontal = true, bool alwaysShowVertical = true)
        {
            BeginScroll(alwaysShowHorizontal, alwaysShowVertical);
            view.Gui();
            GUILayout.EndScrollView();
        }

        public void Gui(Action action, bool alwaysShowHorizontal = true, bool alwaysShowVertical = true, params GUILayoutOption[] options)
        {
            BeginScroll(alwaysShowHorizontal, alwaysShowVertical, options);
            action();
            GUILayout.EndScrollView();
        }

        private void BeginScroll(bool alwaysShowHorizontal, bool alwaysShowVertical, params GUILayoutOption[] options)
        {
            BeginScroll(alwaysShowHorizontal, alwaysShowVertical, ref position, () => OnChange?.Invoke(), options);
        }

        public static void BeginScroll(bool alwaysShowHorizontal, bool alwaysShowVertical, ref Vector2 position, Action OnChange, params GUILayoutOption[] options)
        {
            var oldSkin = GUI.skin;
            try
            {
                GUI.skin = Skin;
                var newPosition = GUILayout.BeginScrollView(position, alwaysShowHorizontal, alwaysShowVertical, options);

                if (OnChange != null && newPosition != position)
                {
                    position = newPosition;
                    OnChange();
                }
                else position = newPosition;
            }
            finally
            {
                GUI.skin = oldSkin;
            }
        }

        public static void EndScroll()
        {
            GUILayout.EndScrollView();
        }

        public class DefaultScrollView : BGView
        {
            private readonly Action onGui;
            private readonly BGScrollView scrollView = new BGScrollView();
            private readonly bool alwaysShowHorizontal;
            private readonly bool alwaysShowVertical;

            public DefaultScrollView(Action onGui, bool alwaysShowHorizontal = true, bool alwaysShowVertical = true)
            {
                this.onGui = onGui;
                this.alwaysShowHorizontal = alwaysShowHorizontal;
                this.alwaysShowVertical = alwaysShowVertical;
            }

            public override void Gui()
            {
                scrollView.Gui(onGui, alwaysShowHorizontal, alwaysShowVertical);
            }
        }
    }
}