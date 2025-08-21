/*
<copyright file="BGWizardTransition.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGWizardTransition
    {
        private const double TransitionTime = .4;
        private readonly Action left;
        private readonly Action right;
        private readonly Func<float> widthProvider;
        private readonly bool back;
        private readonly double started;
        private readonly EditorWindow window;
        public Action OnFinished;

        public BGWizardTransition(Action left, Action right, bool back, Func<float> widthProvider, EditorWindow window)
        {
            this.left = left;
            this.right = right;
            this.back = back;
            this.widthProvider = widthProvider;
            this.window = window;
            started = EditorApplication.timeSinceStartup;
            this.window.Repaint();
        }

        public double Elapsed
        {
            get
            {
                var timeSinceStartup = EditorApplication.timeSinceStartup - started;
                return timeSinceStartup;
            }
        }

        public bool Ended => Elapsed > TransitionTime;

        public void Gui()
        {
            var allWidth = widthProvider();
            var ratio = Mathf.Clamp01((float)((EditorApplication.timeSinceStartup - started) / TransitionTime));
            var width = allWidth * ratio;
            if (back) width = allWidth - width;

            EditorGUILayout.BeginScrollView(new Vector2(width, 0), GUIStyle.none, GUIStyle.none);
            using (BGUsingEditor.DisableGUI(true))
            {
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Vertical(left, GUILayout.Width(allWidth));
                    BGEditorUtility.Vertical(right, GUILayout.Width(allWidth));
                });
            }

            EditorGUILayout.EndScrollView();
            window.Repaint();
        }
    }
}