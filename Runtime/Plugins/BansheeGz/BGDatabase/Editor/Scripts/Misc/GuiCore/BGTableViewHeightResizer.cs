/*
<copyright file="BGTableViewHeightResizer.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGTableViewHeightResizer<T> //where T : BGObjectI
    {
        private const float MinHeight = 22;
        private const float MaxHeight = MinHeight * 5;

        private float resizeColumnHeight;
        private readonly BGResizer resizer;
        private float height;

        public BGTableViewHeightResizer()
        {
            resizer = new BGResizer(true, true);
        }

        public void Start(float height)
        {
            this.height = ClampedHeight(height);
        }

        //returns if event was consumed
        public bool Process(Action<float> heightSetter, Rect lastRect, bool forceMouseDown = false)
        {
            resizer.Process(new Rect(lastRect.x, lastRect.yMax - 4, lastRect.width, 8),
                startPos =>
                {
                    resizeColumnHeight = height;
                },
                delta =>
                {
                    var newHeight = ClampedHeight(resizeColumnHeight + delta);
                    heightSetter(newHeight);
                    GUIUtility.ExitGUI();
                }, forceMouseDown);
            return resizer.Active;
        }

        private static float ClampedHeight(float height)
        {
            return Mathf.Clamp(height, MinHeight, MaxHeight);
        }
    }
}