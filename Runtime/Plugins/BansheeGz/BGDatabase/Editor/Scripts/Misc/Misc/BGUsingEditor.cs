/*
<copyright file="BGUsingEditor.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    // We can not replace ALL BGEditorUtility methods with using - cause we can not properly process ExitGUI exception in Dispose method!!!
    public static class BGUsingEditor
    {
        //=================================================================================================================
        //                      Label width
        //=================================================================================================================
        public static IDisposable LabelWidth(int width)
        {
            return new BGWithLabelWidth(width);
        }

        private struct BGWithLabelWidth : IDisposable
        {
            private readonly float oldValue;

            internal BGWithLabelWidth(int width)
            {
                oldValue = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = width;
            }

            public void Dispose()
            {
                EditorGUIUtility.labelWidth = oldValue;
            }
        }

        //=================================================================================================================
        //                      Disable GUI
        //=================================================================================================================
        public static IDisposable DisableGUI(bool condition)
        {
            return new BGDisabledGUI(condition);
        }

        private struct BGDisabledGUI : IDisposable
        {
            private readonly bool oldEnabled;
            private readonly bool condition;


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
                GUI.enabled = oldEnabled;
            }
        }

        //=================================================================================================================
        //                      Swap color
        //=================================================================================================================
        public static IDisposable SwapColor(Color color)
        {
            return new BGSwapColor(color);
        }

        private struct BGSwapColor : IDisposable
        {
            private readonly Color oldColor;

            internal BGSwapColor(Color color)
            {
                oldColor = GUI.color;
                GUI.color = color;
            }

            public void Dispose()
            {
                GUI.color = oldColor;
            }
        }
    }
}