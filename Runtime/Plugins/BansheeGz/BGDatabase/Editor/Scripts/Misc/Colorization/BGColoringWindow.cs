/*
<copyright file="BGColoringWindow.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public class BGColoringWindow : EditorWindow
    {
        private BGTabbedViewCompact tabbedView;
        private static GUIStyle savedStyle;

        private static GUIStyle SavedStyle
        {
            get
            {
                if (savedStyle != null) return savedStyle;
                savedStyle = new GUIStyle
                {
                    stretchWidth = true,
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = 11,
                    normal = { textColor = BGStyle.GuiSkin == BGGuiSkin.Light ? new Color(0.38f, 0.38f, 0.38f) : new Color(0.68f, 0.68f, 0.68f) }
                };
                return savedStyle;
            }
        }


        public static void Open()
        {
            var window = GetWindow<BGColoringWindow>();
            window.titleContent = new GUIContent("BGColorization");
            window.Show();
        }

        private void OnGUI()
        {
            if (!BGRepo.Ok)
            {
                BGEditorUtility.HelpBox("Database is not loaded. Refer to main BGDatabase window for more details", MessageType.Info);
                return;
            }

            if (!BGSettingsEditor.Ok)
            {
                BGEditorUtility.HelpBox("Settings are not loaded", MessageType.Info);
                return;
            }

            if (!BGColoringSettings.Enabled)
            {
                BGEditorUtility.HelpBox("Colorization is not enabled or not loaded (it can be enabled under Settings->Preferences)", MessageType.Info);
                return;
            }

            try
            {
                BGEditorUtility.UniformStyle(Gui);
            }
            catch (ExitGUIException)
            {
                Repaint();
                throw;
            }
        }

        private void Gui()
        {
            if (tabbedView == null) Init();
            GUILayout.Space(2);
            tabbedView.Gui();
        }

        private void OnEnable() => BGColoringSettings.TryToLoad();
        private void OnDestroy() => tabbedView = null;

        private void Init()
        {
            tabbedView = new BGTabbedViewCompact(new string[]
            {
                "Metas", "Fields", "Entities", "Misc"
            }, new BGView[]
            {
                new BGColoringMetaView(this), new BGColoringFieldView(this), new BGColoringEntityMetaView(this),
                new BGView.DefaultView(() =>
                {
                    BGColoringSettings.Model.ApplyToSelectedMeta = EditorGUILayout.Toggle(
                        new GUIContent("Apply to selected table", 
                            "It affects selected table style only. By default, the selected table is shown with distinct selected style to distinguish it from other tables. " +
                            "If this toggle is on, colorization is also applied to selected table as well"),
                        BGColoringSettings.Model.ApplyToSelectedMeta, BGStyle.Editor_toggle);
                    
                    if (BGEditorUtility.Button(new GUIContent("View documentation", "Open help page in your browser"), 180)) 
                        Application.OpenURL("https://www.Origine.com/BGDatabase/Misc/Colorization");
                    BGEditorUtility.Horizontal(() =>
                    {
                        if (BGEditorUtility.Button("Re-apply config", 180)) InitAll();
                        BGEditorUtility.Label("<-- try it in case of glitches");
                    });
                })
            })
            {
                ExpandHeight = true,
                OnAfterToolbarDraw = () =>
                {
                    
                    if (GUILayout.Button("Reload", BGStyle.Button, GUILayout.Height(19)) && BGEditorUtility.Confirm("All changes will be lost. Continue?"))
                        BGEditorUtility.CatchException(() =>
                        {
                            BGColoringSettings.Load();
                            InitAll();
                            BGRepoWindow.RepaintInstance();
                        });

                    var changed = BGColoringSettings.Dirty ? " Settings are modified." : "";
                    if (!string.IsNullOrEmpty(changed)) GUILayout.Label(changed, BGStyle.Attention, GUILayout.ExpandWidth(true), GUILayout.Height(19));
                    else GUILayout.Label("  Saved. ", SavedStyle, GUILayout.ExpandWidth(true), GUILayout.Height(19));
                    if (GUILayout.Button("Save", BGStyle.Button, GUILayout.Height(19))) 
                        BGEditorUtility.CatchException(BGColoringSettings.Save);
                }
            };
        }

        public static void InitAll()
        {
            InitProviders();
            InitDatabaseTable();
        }
        public  static void InitProviders()
        {
            BGMetaListItemRendererProvider.Init();
            BGEntityCellRendererProvider.Init();
        }
        public static void InitDatabaseTable()
        {
            if (BGRepoWindow.Active)
            {
                var dbPane = BGRepoWindow.Instance.TabbedView.PaneDatabase;
                if (dbPane.RightView?.Delegate is BGTableEntities table) table.AddColumns();
            }
        }

    }
}