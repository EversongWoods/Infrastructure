/*
<copyright file="BGSplitPane.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGSplitPane<L, R> : BGView where L : BGView where R : BGView
    {
        private const float WidthMin = 80;
        private const float SplitterWidth = 8f;

        public L LeftView;
        public R RightView;

        private GUIStyle leftViewStyle;
        private GUIStyle rightViewStyle;

        private readonly BGResizer resizer;

        private float leftWidth = 300;
        private float startWidth;

        public EditorWindow Window;
        public Func<float> HeightGetter;

        protected BGSplitPane(L leftView, R rightView)
        {
            LeftView = leftView;
            RightView = rightView;
            resizer = new BGResizer();
        }

        public override void Gui()
        {
            var height = HeightGetter?.Invoke() ?? (Window ?? BGRepoWindow.Instance).position.height - GUILayoutUtility.GetLastRect().yMax - 42;
            BGEditorUtility.Horizontal(() =>
            {
                leftViewStyle = new GUIStyle(BGStyle.SplitterPaneLeft) { fixedWidth = GetLeftWidth() };
                if (LeftView != null) BGEditorUtility.Vertical(leftViewStyle, LeftView.Gui, GUILayout.MinHeight(height));

                resizer.Process(2, 4, height, startPos => startWidth = GetLeftWidth(), delta =>
                {
                    var currentWidth = startWidth + delta;
                    if (currentWidth < WidthMin) return;

                    SetLeftWidth(currentWidth);
                    leftViewStyle.fixedWidth = GetLeftWidth();
                    GUIUtility.ExitGUI();
                });

                if (RightView != null) BGEditorUtility.Vertical(BGStyle.SplitterPaneRight, RightView.Gui, GUILayout.MinHeight(height));
            });
        }

        public virtual float GetLeftWidth()
        {
            return leftWidth;
        }

        public virtual void SetLeftWidth(float width)
        {
            leftWidth = width;
        }

        public override void Dispose()
        {
            base.Dispose();
            LeftView?.Dispose();
            RightView?.Dispose();
        }
    }
}