/*
<copyright file="BGUsingEditor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    // We can not replace ALL BGEditorUtility methods with using  because we can not properly process ExitGUI exception in Dispose method!!!
    public static class BGUsingEditor
    {
        //=================================================================================================================
        //                      Label width
        //=================================================================================================================
        public static IDisposable LabelWidth(int width) => new BGWithLabelWidth(width);

        private struct BGWithLabelWidth : IDisposable
        {
            private readonly float oldValue;
            private bool used;

            internal BGWithLabelWidth(int width)
            {
                oldValue = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = width;
                used = false;
            }

            public void Dispose()
            {
                if (used) return;
                used = true;
                EditorGUIUtility.labelWidth = oldValue;
            }
        }

        //=================================================================================================================
        //                      Disable GUI
        //=================================================================================================================
        public static IDisposable DisableGUI(bool condition) => new BGDisabledGUI(condition);

        private struct BGDisabledGUI : IDisposable
        {
            private readonly bool oldEnabled;
            private bool condition;

            internal BGDisabledGUI(bool condition)
            {
                this.condition = condition;
                if (condition)
                {
                    oldEnabled = GUI.enabled;
                    GUI.enabled = false;
                }
                else oldEnabled = true;
            }

            public void Dispose()
            {
                if (!condition) return;
                condition = false;
                GUI.enabled = oldEnabled;
            }
        }

        //=================================================================================================================
        //                      Swap color
        //=================================================================================================================
        public static IDisposable SwapColor(Color color) => new BGSwapColor(color);

        private struct BGSwapColor : IDisposable
        {
            private readonly Color oldColor;
            private bool used;
            internal BGSwapColor(Color color)
            {
                oldColor = GUI.color;
                GUI.color = color;
                used = false;
            }

            public void Dispose()
            {
                if (used) return;
                used = true;
                GUI.color = oldColor;
            }
        }
    }
}