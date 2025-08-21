/*
<copyright file="BGFoldableToolbar.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFoldableToolbar
    {
        private const double EffectTime = .33;

        private enum State
        {
            Normal,
            FoldInRequested,
            FoldingIn,
            Folded,
            FoldOutRequested,
            FoldingOut
        }

        protected Action gui;
        protected Action<bool> setFolded;
        private State state;
        private float fullWidth;
        private double effectStarted = -1;


        // public bool First;
        private static GUIStyle backStyle;

        private static GUIStyle BackStyle
        {
            get
            {
                if (backStyle != null && backStyle.normal.background != null) return backStyle;
                backStyle = new GUIStyle(BGStyle.TableBack)
                {
                    margin = new RectOffset(0,0,0,0),
                    padding = new RectOffset(1,1,1,1),
                };
                return backStyle;
            }
        }
        

        private GUILayoutOption[] FoldButtonOptions => BGEditorUtility.GetOptions(9, BGEditorUtility.ToolbarHeight);

        public BGFoldableToolbar(bool folded, Action<bool> setFolded, Action gui)
        {
            this.gui = gui;
            this.setFolded = setFolded;
            state = folded ? State.Folded : State.Normal;
        }

        public void Gui()
        {
            switch (state)
            {
                case State.Normal:
                case State.FoldInRequested:
                    Normal();
                    break;
                case State.FoldingIn:
                    FoldingIn();
                    break;
                case State.Folded:
                    Folded();
                    break;
                case State.FoldOutRequested:
                case State.FoldingOut:
                    FoldingOut();
                    break;
                default:
                    throw new ArgumentOutOfRangeException("state");
            }
        }

        private void FoldingOut()
        {
            var effectTime = EditorApplication.timeSinceStartup - effectStarted;
            if (effectTime >= EffectTime && BGEditorUtility.EventIsRepaint) EndEffect(State.Normal);
            else
                switch (state)
                {
                    case State.FoldOutRequested:
                        EditorGUILayout.BeginScrollView(new Vector2(0, 0), GUIStyle.none, GUIStyle.none, GUILayout.Width(100));
                        BGEditorUtility.Horizontal(() =>
                        {
                            gui();
                            if (BGEditorUtility.EventIsRepaint) fullWidth = GUILayoutUtility.GetLastRect().xMax;
                        });
                        EditorGUILayout.EndScrollView();
                        if (BGEditorUtility.EventIsRepaint)
                        {
                            state = State.FoldingOut;
                            GUIUtility.ExitGUI();
                        }

                        break;
                    case State.FoldingOut:
                        var ratio = (float)(effectTime / EffectTime);
                        var currentWidth = fullWidth * ratio;
                        EditorGUILayout.BeginScrollView(new Vector2(fullWidth - currentWidth, 0), GUIStyle.none, GUIStyle.none, GUILayout.Width(currentWidth));
                        BGEditorUtility.Horizontal(gui);
                        EditorGUILayout.EndScrollView();
                        GUILayout.Label("", BGStyle.ButtonFoldOut, FoldButtonOptions);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("state");
                }
        }

        private void Folded()
        {
            BGEditorUtility.Horizontal(BackStyle, () =>
            {
                if (GUILayout.Button(new GUIContent("", "Press to open up toolbar group"), BGStyle.ButtonFoldOut, FoldButtonOptions))
                {
                    setFolded(false);
                    StartEffect(State.FoldOutRequested);
                }
            });
        }

        private void FoldingIn()
        {
            var effectTime = EditorApplication.timeSinceStartup - effectStarted;
            if (effectTime >= EffectTime && BGEditorUtility.EventIsRepaint) EndEffect(State.Folded);
            else
            {
                var ratio = (float)(effectTime / EffectTime);
                var currentWidth = fullWidth * (1 - ratio);
                EditorGUILayout.BeginScrollView(new Vector2(fullWidth - currentWidth, 0), GUIStyle.none, GUIStyle.none, GUILayout.Width(currentWidth));
                BGEditorUtility.Horizontal(gui);
                EditorGUILayout.EndScrollView();
                GUILayout.Label("", BGStyle.ButtonFoldIn, FoldButtonOptions);
            }
        }

        private void Normal()
        {
            var isRepaint = BGEditorUtility.EventIsRepaint;
            var start = 0f;

            BGEditorUtility.Horizontal(BackStyle, () =>
            {
                gui();
                if (GUILayout.Button(new GUIContent("", "Press to fold in toolbar group"), BGStyle.ButtonFoldIn, FoldButtonOptions))
                {
                    setFolded(true);
                    state = State.FoldInRequested;
                }
            });
            if (state == State.FoldInRequested && isRepaint) start = GUILayoutUtility.GetLastRect().x;
            if (state == State.FoldInRequested && isRepaint)
            {
                var lastRect = GUILayoutUtility.GetLastRect();
                fullWidth = lastRect.xMax - start;
                StartEffect(State.FoldingIn);
            }


        }

        private void StartEffect(State newState)
        {
            state = newState;
            effectStarted = EditorApplication.timeSinceStartup;
            EditorApplication.update += Refresh;
            Event.current.Use();
            GUIUtility.ExitGUI();
        }

        private void EndEffect(State newState)
        {
            state = newState;
            effectStarted = -1;
            EditorApplication.update -= Refresh;
            Event.current.Use();
            GUIUtility.ExitGUI();
        }

        private void Refresh()
        {
            if (!BGRepoWindow.Active) EditorApplication.update -= Refresh;
            else BGRepoWindow.RepaintInstance();
        }
    }
}