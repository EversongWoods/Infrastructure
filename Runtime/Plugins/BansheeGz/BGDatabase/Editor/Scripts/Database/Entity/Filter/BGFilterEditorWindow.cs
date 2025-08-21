/*
<copyright file="BGFilterEditorWindow.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public partial class BGFilterEditorWindow : EditorWindow
    {
        private FilterWindowContext filterContext;
        private BGSplitPaneFilter splitPane;
        private BGEntityFilterPresetsMainGui presetsGui;

        public FilterWindowContext FilterContext
        {
            set
            {
                filterContext = value;
                SetupUi();

                presetsGui = new BGEntityFilterPresetsMainGui(
                    filterContext.Presets ?? new BGEntityFilterPresets(filterContext.Meta.Id),
                    () =>
                    {
                        var current = presetsGui.Presets.Current;
                        filterContext.Root.CopyFrom(current);
                        SetupUi();
                        filterContext.OnApply?.Invoke();
                    }, () =>
                    {
                        var current = presetsGui.Presets.Current;
                        current.CopyFrom(filterContext.Root);
                    }
                );
            }
        }

        private void SetupUi()
        {
            splitPane = new BGSplitPaneFilter(filterContext.Root, () => BGEditorUtility.CalcRestHeightAtPoint(this, 0) - 30) { Window = this };
        }

        public void OnDestroy()
        {
            splitPane?.AssignRight(null);
        }


        public static void Show(FilterWindowContext filterContext)
        {
            var instance = GetWindow<BGFilterEditorWindow>();
            instance.FilterContext = filterContext;
            instance.Show();
        }

        private BGFilterEditorWindow()
        {
            titleContent = new GUIContent("Filter Editor");
        }

        private void OnGUI()
        {
            if (filterContext == null || splitPane == null || filterContext.Root == null)
            {
                BGEditorUtility.UniformStyle(() =>
                {
                    GUILayout.Label("Please re-open this window, because the context was lost.", BGStyle.Attention);
                });
                return;
            }

            BGEditorUtility.UniformStyle(() =>
            {
                try
                {
                    BGEditorUtility.Horizontal(BGStyle.TableBack, () =>
                    {
                        if (filterContext.HeaderRowAction != null) filterContext.HeaderRowAction();
                        else
                        {
                            presetsGui.Gui();

                            GUILayout.FlexibleSpace();

                            if (filterContext.OnClear != null)
                                if (GUILayout.Button("Clear & Close", BGStyle.Button))
                                {
                                    filterContext.OnClear();
                                    Close();
                                }

                            if (filterContext.OnApply != null)
                            {
                                if (GUILayout.Button("Apply", BGStyle.Button)) filterContext.OnApply();
                                if (GUILayout.Button("Apply & Close", BGStyle.Button))
                                {
                                    filterContext.OnApply();
                                    Close();
                                }
                            }
                        }
                    });
                    GUILayout.Space(2);
                    splitPane.Gui();
                }
                catch (ExitGUIException)
                {
                    Repaint();
                    throw;
                }
            });
        }

        public class FilterWindowContext
        {
            public readonly BGMetaEntity Meta;
            public readonly BGFilterFunctionRoot Root;
            public Action HeaderRowAction;

            public Action OnClear;
            public Action OnApply;
            public BGEntityFilterPresets Presets;

            public FilterWindowContext(BGFilterFunctionRoot root, BGMetaEntity meta)
            {
                Root = root;
                Meta = meta;
            }
        }
    }
}