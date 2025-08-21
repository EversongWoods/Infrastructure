/*
<copyright file="BGRuntimeScrollView.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGRuntimeScrollView : BGRuntimeView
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
                        background = BGBinaryRuntimeResources.BGHScrollBack.Texture,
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
                        background = BGBinaryRuntimeResources.BGHScrollThumb.Texture,
                    }
                };

                skin.horizontalScrollbarLeftButton = new GUIStyle
                {
                    fixedWidth = 15,
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGHScrollLeft.Texture,
                    }
                };

                skin.horizontalScrollbarRightButton = new GUIStyle
                {
                    fixedWidth = 15,
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGHScrollRight.Texture,
                    }
                };

                //===========================   vertical
                skin.verticalScrollbar = new GUIStyle
                {
                    fixedWidth = 15,
                    border = new RectOffset(0,0,9,9),
                    margin = new RectOffset(1,4,4,4),
                    padding = new RectOffset(0,0,1,1),
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGVScrollBack.Texture,
                    }
                };

                skin.verticalScrollbarThumb = new GUIStyle
                {
                    fixedWidth = 15,
                    border = new RectOffset(6, 6, 6, 6),
                    padding = new RectOffset(0,0,6,6),
                    overflow = new RectOffset(-1, -1,0,0),
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGVScrollThumb.Texture,
                    }
                };

                skin.verticalScrollbarUpButton = new GUIStyle
                {
                    fixedHeight = 15,
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGVScrollTop.Texture,
                    }
                };

                skin.verticalScrollbarDownButton = new GUIStyle
                {
                    fixedHeight = 15,
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGVScrollBottom.Texture,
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
                if (OnChange != null) OnChange();

            }
        }

        private readonly Action view;
        private readonly bool alwaysShowHorizontal;
        private readonly bool alwaysShowVertical;

        public BGRuntimeScrollView(Action view, bool alwaysShowHorizontal= false, bool alwaysShowVertical = false)
        {
            this.view = view;
            this.alwaysShowHorizontal = alwaysShowHorizontal;
            this.alwaysShowVertical = alwaysShowVertical;
        }

        public override void Gui()
        {
            BeginScroll();
            view();
            GUILayout.EndScrollView();
        }

        private void BeginScroll(params GUILayoutOption[] options)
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

    }
}