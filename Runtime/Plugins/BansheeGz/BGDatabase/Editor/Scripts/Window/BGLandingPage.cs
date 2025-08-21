/*
<copyright file="BGLandingPage.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGLandingPage
    {
        private enum StateEnum
        {
            LandingPage,
            CreateNewPage
        }

        private const int Width = 650;
        private const int Height = 300;
        private static StateEnum state;
        private static BGWizardTransition transition;
        private static BGPaneSettingsMain createNewPane;
        private static bool enableWizard;
        private static readonly Type wizardType = BGUtil.GetType("Origine.BGDatabase.Editor.BGImportStructureWizard");

        public static void Gui()
        {
            BGEditorUtility.Horizontal(() =>
            {
                GUILayout.FlexibleSpace();
                BGEditorUtility.Vertical("Box", () =>
                {
                    BGEditorUtility.WindowLayout("Welcome to BGDatabase", () =>
                    {
                        BGEditorUtility.Horizontal(() =>
                        {
                            var heightRect = GUILayoutUtility.GetRect(0, 1, new GUIStyle { stretchHeight = true }, GUILayout.Width(1));
                            BGEditorUtility.Vertical(() =>
                            {
                                var widthRect = GUILayoutUtility.GetRect(1, 0, new GUIStyle { stretchWidth = true }, GUILayout.Height(1));
                                if (BGEditorUtility.EventIsRepaint)
                                {
                                    //background
                                    var innerWidth = widthRect.width;
                                    var innerHeight = heightRect.height;
                                    var backgroundTexture = BGBinaryResources.LandingBackground.Texture;
                                    var textureSize = backgroundTexture.width;
                                    GUI.DrawTextureWithTexCoords(
                                        new Rect(widthRect.x, widthRect.y, innerWidth, innerHeight),
                                        backgroundTexture,
                                        new Rect(0, 0, innerWidth / textureSize, innerHeight / textureSize)
                                    );
                                }

                                GuiInternal();
                            });
                        });
                    });
                }, GUILayout.Width(Width), GUILayout.Height(Height));

                GUILayout.FlexibleSpace();
            });
        }

        private static void GuiInternal()
        {
            if (transition != null)
            {
                transition.Gui();
                if (transition.Ended && BGEditorUtility.EventIsRepaint)
                {
                    transition = null;
                    BGEditorUtility.ExitGui();
                }
            }
            else
                switch (state)
                {
                    case StateEnum.LandingPage:
                        StartPage();
                        break;
                    case StateEnum.CreateNewPage:
                        CreateNewPage();
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("state");
                }
        }

        private static void StartPage()
        {
            BGEditorUtility.Vertical(() =>
            {
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.FlexibleSpace();
                    var texture = BGBinaryResources.LandingTitle.Texture;
                    GUILayout.Label(texture);
                    GUILayout.FlexibleSpace();
                });

                GUILayout.Space(5);
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.FlexibleSpace();
                    DownloadButton(BGBinaryResources.Example3D.Texture, "https://www.Origine.com/BGDatabase/Downloads/Example3DBasic");
                    GUILayout.Space(20);
                    DownloadButton(BGBinaryResources.Example2D.Texture, "https://www.Origine.com/BGDatabase/Downloads/Example2DBasic");
                    GUILayout.FlexibleSpace();
                });

                GUILayout.Space(5);
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.FlexibleSpace();
                    DownloadButton(BGBinaryResources.ExampleLocalization.Texture, "https://www.Origine.com/BGDatabase/Downloads/ExampleLocalization");
                    GUILayout.Space(20);
                    DownloadButton(BGBinaryResources.ExampleAll.Texture, "https://www.Origine.com/BGDatabase/Downloads");

                    GUILayout.FlexibleSpace();
                });

                GUILayout.FlexibleSpace();
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.HelpBox("It looks like there is no database file in your project\r\n" +
                                            "1) Press 'Create new database file' button to create new database\r\n" +
                                            "2) If you have a database file, put it under Resources or StreamingAssets folder and press 'Reload' button", MessageType.Info);
                });

                BGEditorUtility.Horizontal(() =>
                {
                    Button("Reload", () =>
                    {
                        BGRepoWindow.Instance.Reload();
                    });
                    Button("Create new database file >>", () =>
                    {
                        BGEditorUtility.ExitIf(Application.isPlaying, "Exit playmode before creating database");
                        transition = new BGWizardTransition(StartPage, CreateNewPage, false, () => Width, BGRepoWindow.Instance);
                        state = StateEnum.CreateNewPage;
                    });
                });
            });
        }

        private static void CreateNewPage()
        {
            var pressed = false;
            BGEditorUtility.Vertical(() =>
            {
                Button("<< Back", () =>
                {
                    transition = new BGWizardTransition(StartPage, CreateNewPage, true, () => Width, BGRepoWindow.Instance);
                    state = StateEnum.LandingPage;
                });

                if (createNewPane == null) createNewPane = new BGPaneSettingsMain();
                createNewPane.CreateNewGui(() =>
                {
                    GUILayout.FlexibleSpace();
                    if (wizardType != null) enableWizard = GUILayout.Toggle(enableWizard, "Import data from Excel/GoogleSheets" +
                                                                                          " (You can run this wizard later from 'Export/Import->Data source')", BGStyle.Editor_Toggle);
                    Button(enableWizard ? "Create and open data wizard >>" : "Create >>", () => pressed = true);
                    return pressed;
                });
            });
            if (pressed && enableWizard) OpenWizard();
        }

        private static void OpenWizard()
        {
            //we use reflection because lite package does not have a wizard class
            // BGImportStructureWizard.Open(null, null);
            BGPrivate.Invoke(wizardType, "Open", new[] { typeof(BGDsExcel), typeof(BGDsGoogleSheets), typeof(bool) }, null, null, true);
        }


        private static void DownloadButton(Texture2D texture, string url)
        {
            var buttonWidth = 250;
            var buttonHeight = 55;
            var rect = GUILayoutUtility.GetRect(buttonWidth, buttonHeight);
            EditorGUIUtility.AddCursorRect(rect, MouseCursor.Link);
            if (!GUI.Button(rect, texture, GUIStyle.none)) return;

            Application.OpenURL(url);
        }

        public static void Button(string message, Action action)
        {
            if (!GUILayout.Button(message, new GUIStyle(BGStyle.Button) { fontSize = 17 }, GUILayout.Height(40))) return;
            action();
        }
    }
}