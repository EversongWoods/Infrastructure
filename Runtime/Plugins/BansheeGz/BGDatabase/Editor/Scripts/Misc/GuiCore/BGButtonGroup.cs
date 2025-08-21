/*
<copyright file="BGButtonGroup.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGButtonGroup
    {
        private readonly GUIContent[] options;
        private readonly int[] sizes;
        private int current;
        private GUIStyle leftButtonToggled;
        private GUIStyle rightButtonToggled;
        private GUIStyle midButtonToggled;
        private Action stateChanged;
        private readonly GUIContent label;
        private readonly int labelWidth;

        public int Current
        {
            get => current;
            set => current = value;
        }

        public Action StateChanged
        {
            set => stateChanged = value;
        }

        private GUIStyle LeftButtonToggled => GetToggledStyle(ref leftButtonToggled, BGStyle.Editor_miniButtonLeft);

        private GUIStyle RightButtonToggled => GetToggledStyle(ref rightButtonToggled, BGStyle.Editor_miniButtonRight);

        private GUIStyle MidButtonToggled => GetToggledStyle(ref midButtonToggled, BGStyle.Editor_miniButtonMid);

        private static GUIStyle GetToggledStyle(ref GUIStyle guiStyle, GUIStyle style)
        {
            if (guiStyle != null && guiStyle.normal.background != null) return guiStyle;
            guiStyle = new GUIStyle(style)
            {
                normal =
                {
                    textColor = style.active.textColor,
                    background = style.active.background
                }
            };
            return guiStyle;
        }

        public BGButtonGroup(GUIContent[] options, int[] sizes, Action stateChanged)
        {
            this.options = options;
            this.sizes = sizes;
            this.stateChanged = stateChanged;
        }

        public BGButtonGroup(GUIContent label, int labelWidth, GUIContent[] options, int[] sizes, Action stateChanged) : this(options, sizes, stateChanged)
        {
            this.label = label;
            this.labelWidth = labelWidth;
        }

        public void ResetStyles()
        {
            leftButtonToggled = null;
            rightButtonToggled = null;
            midButtonToggled = null;
        }

        public void Gui(int currentOption = -1)
        {
            if (currentOption >= 0) current = currentOption;

            BGEditorUtility.Horizontal(() =>
            {
                if (label != null) BGEditorUtility.Label(label, GUILayout.Width(labelWidth));

                var optionsLengthMinusOne = options.Length - 1;
                for (var i = 0; i < options.Length; i++)
                {
                    var option = options[i];
                    GUIStyle style;
                    if (i == 0) style = current == i ? LeftButtonToggled : BGStyle.Editor_miniButtonLeft;
                    else if (i == optionsLengthMinusOne) style = current == i ? RightButtonToggled : BGStyle.Editor_miniButtonRight;
                    else style = current == i ? MidButtonToggled : BGStyle.Editor_miniButtonMid;

                    if (GUILayout.Button(option, style, GUILayout.Width(sizes[i])))
                    {
                        current = i;
                        BGEditorUtility.ResetHotControl();
                        stateChanged?.Invoke();
                    }
                }
            });
        }
    }
}