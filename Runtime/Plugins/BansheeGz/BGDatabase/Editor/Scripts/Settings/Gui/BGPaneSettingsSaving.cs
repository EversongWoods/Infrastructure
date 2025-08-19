/*
<copyright file="BGPaneSettingsSaving.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneSettingsSaving : BGVerticalPane, BGSettingsViewI
    {
        public int Order => 1;

        public string Name => "Preferences";

        private Color highlightColor;
        private Color selectedColor;
        private Color assetBackColor;
        private bool verticalTab;
        private bool disableWarning;
        private bool disableCopyPasteMode;
        private bool caseInsensitiveCheck;
        private bool disableRuntimeWarnings;
        private int subAssets;

        private BGButtonGroup guiSkin;
        private bool disableExportImportConfirmation;
        private bool ignoreNavigationHistoryWithoutEntity;
        private bool disableNavigationButtons;
        private bool disableRightClickNavigation;
        private bool savePopupPosition;
        private bool enableRichText;

        public BGPaneSettingsSaving()
        {
            UseScrollView = true;

            guiSkin = new BGButtonGroup(
                new[] { new GUIContent("Light"), new GUIContent("Dark") },
                new[] { 100, 100 },
                () =>
                {
                    Release();
                    BGEditorPrefs.GuiSkin = guiSkin.Current;
                    Init();
                }
            );

            Init();

            Add(new DefaultView(() =>
            {
                BGEditorUtility.TabPanel("Skin", () =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Skin");
                        guiSkin.Gui();
                        GUILayout.FlexibleSpace();
                    });

                    ColorField(() => "Current row highlight color (" + (guiSkin.Current == 1 ? "Dark" : "Light") + " skin)",
                        "The color to use for highlighting current row in the table under 'Database' tab", highlightColor, color =>
                        {
                            highlightColor = color;
                            switch (guiSkin.Current)
                            {
                                case 0:
                                    BGEditorPrefs.CurrentRowColor = color;
                                    break;
                                case 1:
                                    BGEditorPrefs.CurrentRowColorDS = color;
                                    break;
                                default:
                                    throw new ArgumentOutOfRangeException();
                            }
                        }, () =>
                        {
                            switch (guiSkin.Current)
                            {
                                case 0:
                                    highlightColor = BGEditorPrefs.ResetHighlightColor();
                                    break;
                                case 1:
                                    highlightColor = BGEditorPrefs.ResetHighlightColorDS();
                                    break;
                                default:
                                    throw new ArgumentOutOfRangeException();
                            }
                        });
                    ColorField(() => "Selected row highlight color (" + (guiSkin.Current == 1 ? "Dark" : "Light") + " skin)",
                        "The color to use for highlighting selected rows in the table under 'Database' tab", selectedColor, color =>
                        {
                            selectedColor = color;
                            switch (guiSkin.Current)
                            {
                                case 0:
                                    BGEditorPrefs.SelectedRowColor = color;
                                    break;
                                case 1:
                                    BGEditorPrefs.SelectedRowColorDS = color;
                                    break;
                                default:
                                    throw new ArgumentOutOfRangeException();
                            }
                        }, () =>
                        {
                            switch (guiSkin.Current)
                            {
                                case 0:
                                    selectedColor = BGEditorPrefs.ResetSelectedColor();
                                    break;
                                case 1:
                                    selectedColor = BGEditorPrefs.ResetSelectedColorDS();
                                    break;
                                default:
                                    throw new ArgumentOutOfRangeException();
                            }
                        });

                    ColorField(() => "Asset background color (" + (guiSkin.Current == 1 ? "Dark" : "Light") + " skin)",
                        "The color to use as a background color for Unity assets preview (works well for transparent sprites mostly)", assetBackColor, color =>
                        {
                            assetBackColor = color;
                            switch (guiSkin.Current)
                            {
                                case 0:
                                    BGEditorPrefs.AssetBackColor = color;
                                    break;
                                case 1:
                                    BGEditorPrefs.AssetBackColorDS = color;
                                    break;
                                default:
                                    throw new ArgumentOutOfRangeException();
                            }

                            BGSpriteEditor.ResetAssetBackgound();
                        }, () =>
                        {
                            switch (guiSkin.Current)
                            {
                                case 0:
                                    assetBackColor = BGEditorPrefs.ResetAssetBackColor();
                                    break;
                                case 1:
                                    assetBackColor = BGEditorPrefs.ResetAssetBackColorDS();
                                    break;
                                default:
                                    throw new ArgumentOutOfRangeException();
                            }

                            BGSpriteEditor.ResetAssetBackgound();
                        });
                });

                BGEditorUtility.TabPanel("Navigation", () =>
                {
                    BoolField("Disable navigation buttons ", "If set to true, back/forward navigation buttons are hidden", disableNavigationButtons, b =>
                    {
                        disableNavigationButtons = b;
                        BGEditorPrefs.DisableNavigationButtons = b;
                    });
                    BoolField("Disable right-click navigation", "If set to true, right-click navigation is disabled", disableRightClickNavigation, b =>
                    {
                        disableRightClickNavigation = b;
                        BGEditorPrefs.DisableRightClickNavigation = b;
                    });
                    
                    BoolField("Ignore navigation history if current entity is not set", "" +
                                                                           "If set to true, table will not be added to navigation history (back/forward buttons) " +
                                                                           "if the current entity is not selected" +
                                                                           " ", ignoreNavigationHistoryWithoutEntity, b =>
                    {
                        ignoreNavigationHistoryWithoutEntity = b;
                        BGEditorPrefs.IgnoreNavigationHistoryWithoutEntity = b;
                    });
                });

                BGEditorUtility.TabPanel("Misc", () =>
                {
                    BoolField("Vertical tab", "If set to true, Tab key move cursor vertically, not horizontally in the table under 'Database' tab", verticalTab, b =>
                    {
                        verticalTab = b;
                        BGEditorPrefs.VerticalTab = b;
                    });

                    BoolField("Disable warning popup on entity deleting", "If this toggle is on, there will not be deletion warning popup while removing an entity ", disableWarning, b =>
                    {
                        disableWarning = b;
                        BGEditorPrefs.DisableDeleteWarning = b;
                    });
                    BoolField("Disable CopyPaste mode", "CopyPaste mode allows to copy cell values by hovering over the cells and pressing Ctrl+C/V/X", disableCopyPasteMode, b =>
                    {
                        disableCopyPasteMode = b;
                        BGEditorPrefs.DisableCopyPasteMode = b;
                    });
                    BoolField("Enable case-insensitive table name check", "By default you can create tables, whose names are different case-sensitive, but equal case-insensitive " +
                                                                          "(for example, test and Test). However, Excel and GoogleSheets require names to be different case-insensitive." +
                                                                          "You can enable case-insensitive check for better compatibility with Excel/GoogleSheets ", caseInsensitiveCheck, b =>
                    {
                        caseInsensitiveCheck = b;
                        BGEditorPrefs.CaseInsensitiveCheck = b;
                    });

                    BoolField("Disable runtime warnings on database/settings saving", "" +
                                                                                      "By default warnings are shown when you try to save database/settings at runtime (while playing). " +
                                                                                      "This setting allow to disable these warnings" +
                                                                                      " ", disableRuntimeWarnings, b =>
                    {
                        disableRuntimeWarnings = b;
                        BGEditorPrefs.DisableRuntimeWarningsOnSave = b;
                    });

                    BoolField("Disable confirmation dialog on exporting/importing data ", "" +
                                                                                          "By default when you press on export import buttons located on main toolbar, confirmation dialog is shown. " +
                                                                                          "This setting allow to disable these dialogs" +
                                                                                          " ", disableExportImportConfirmation, b =>
                    {
                        disableExportImportConfirmation = b;
                        BGEditorPrefs.DisableExportImportConfirmation = b;
                    });

                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label(new GUIContent("Subassets display mode", "How subassets values are shown in the database table:" +
                                                                                       " 1) the raw database value is shown, 2) Only subasset name is shown"));
                        var newSubAssets = EditorGUILayout.IntPopup(
                            subAssets,
                            new[] { "Full path", "Subasset name only" },
                            new[] { 0, 1 },
                            BGStyle.Editor_MiniPopup
                        );
                        if (newSubAssets != subAssets)
                        {
                            subAssets = newSubAssets;
                            BGEditorPrefs.SubAssets = newSubAssets;
                        }

                        GUILayout.FlexibleSpace();
                    });

                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Single entity chooser popup size- ");
                        BGEditorUtility.Label("width");
                        BGSettingsEditor.Model.SRWidthProp = EditorGUILayout.Slider(BGSettingsEditor.Model.SRWidthProp, BGSettingsEditorModel.SRWidthMin, Screen.currentResolution.width);
                        BGEditorUtility.Label("height");
                        BGSettingsEditor.Model.SRHeightProp = EditorGUILayout.Slider(BGSettingsEditor.Model.SRHeightProp, BGSettingsEditorModel.SRHeightMin, Screen.currentResolution.height);
                        if (BGEditorUtility.Button("Reset", 50))
                        {
                            BGSettingsEditor.Model.SRWidthProp = BGSettingsEditorModel.SRWidthMin;
                            BGSettingsEditor.Model.SRHeightProp = BGSettingsEditorModel.SRHeightMin;
                        }
                    });
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Many entities chooser popup size- ");
                        BGEditorUtility.Label("width");
                        BGSettingsEditor.Model.MRWidthProp = EditorGUILayout.Slider(BGSettingsEditor.Model.MRWidthProp, BGSettingsEditorModel.MRWidthMin, Screen.currentResolution.width);
                        BGEditorUtility.Label("height");
                        BGSettingsEditor.Model.MRHeightProp = EditorGUILayout.Slider(BGSettingsEditor.Model.MRHeightProp, BGSettingsEditorModel.MRHeightMin, Screen.currentResolution.height);
                        if (BGEditorUtility.Button("Reset", 50))
                        {
                            BGSettingsEditor.Model.MRWidthProp = BGSettingsEditorModel.MRWidthMin;
                            BGSettingsEditor.Model.MRHeightProp = BGSettingsEditorModel.MRHeightMin;
                        }
                    });
                    
                    BoolField("Save popup positions", "By default popup windows are opened under mouse position. " +
                                                      "If this setting is on, popup positions will be persisted between sessions. " +
                                                      "There are several window groups, each group has it's own position" +
                                                      " ", savePopupPosition, b =>
                    {
                        savePopupPosition = b;
                        BGEditorPrefs.SavePopupPosition = b;
                        if (!b)
                        {
                            BGEditorPrefs.DeleteKey(BGEditorPrefs.WindowPositionRelationSingleKey);
                            BGEditorPrefs.DeleteKey(BGEditorPrefs.WindowPositionRelationMultipleKey);
                            BGEditorPrefs.DeleteKey(BGEditorPrefs.WindowPositionAssetKey);
                            BGEditorPrefs.DeleteKey(BGEditorPrefs.WindowPositionAssetCKey);
                            BGEditorPrefs.DeleteKey(BGEditorPrefs.WindowPositionListKey);
                            BGEditorPrefs.DeleteKey(BGEditorPrefs.WindowPositionSimpleKey);
                        }
                    });
                    BoolField("Enable rich text", "If set to true, string fields containing rich text tags- will be shown as formatted rich text", enableRichText, b =>
                    {
                        enableRichText = b;
                        BGEditorPrefs.RichText = b;
                    });
                });

                BGEditorUtility.TabPanel("EXPERIMENTAL", () =>
                {
                    BGEditorUtility.HelpBox("Repo auto-saving is an experimental feature!", MessageType.Warning);

                    BGEditorUtility.Toggle("Repo autosave", BGEditorPrefs.RepoAutosave, b => { BGEditorPrefs.RepoAutosave = b; });
                    using (BGUsingEditor.DisableGUI(!BGEditorPrefs.RepoAutosave))
                    {
                        BGEditorUtility.FloatField("Repo autosave delay", BGEditorPrefs.RepoAutosaveDelay, b => { BGEditorPrefs.RepoAutosaveDelay = b; });
                    }

                    BGEditorUtility.Toggle("Settings autosave", BGEditorPrefs.SettingsAutosave, b => { BGEditorPrefs.SettingsAutosave = b; });
                    using (BGUsingEditor.DisableGUI(!BGEditorPrefs.SettingsAutosave))
                    {
                        BGEditorUtility.FloatField("Settings autosave delay", BGEditorPrefs.SettingsAutosaveDelay, b => { BGEditorPrefs.SettingsAutosaveDelay = b; });
                    }
                });
            }));
        }

        private void Init()
        {
            guiSkin.Current = BGEditorPrefs.GuiSkin;
            highlightColor = (BGGuiSkin)guiSkin.Current == BGGuiSkin.Dark ? BGEditorPrefs.CurrentRowColorDS : BGEditorPrefs.CurrentRowColor;
            selectedColor = (BGGuiSkin)guiSkin.Current == BGGuiSkin.Dark ? BGEditorPrefs.SelectedRowColorDS : BGEditorPrefs.SelectedRowColor;
            assetBackColor = (BGGuiSkin)guiSkin.Current == BGGuiSkin.Dark ? BGEditorPrefs.AssetBackColorDS : BGEditorPrefs.AssetBackColor;
            verticalTab = BGEditorPrefs.VerticalTab;
            disableWarning = BGEditorPrefs.DisableDeleteWarning;
            disableCopyPasteMode = BGEditorPrefs.DisableCopyPasteMode;
            caseInsensitiveCheck = BGEditorPrefs.CaseInsensitiveCheck;
            disableRuntimeWarnings = BGEditorPrefs.DisableRuntimeWarningsOnSave;
            disableExportImportConfirmation = BGEditorPrefs.DisableExportImportConfirmation;
            disableNavigationButtons = BGEditorPrefs.DisableNavigationButtons;
            disableRightClickNavigation = BGEditorPrefs.DisableRightClickNavigation;
            ignoreNavigationHistoryWithoutEntity = BGEditorPrefs.IgnoreNavigationHistoryWithoutEntity;
            subAssets = BGEditorPrefs.SubAssets;
            savePopupPosition= BGEditorPrefs.SavePopupPosition;
            enableRichText= BGEditorPrefs.RichText;
            BGRepoWindow.InitStyles();
        }

        private void Release()
        {
            guiSkin.ResetStyles();

            var resourcesTypes = new[] { typeof(BGBinaryResourcesLight), typeof(BGBinaryResourcesDark) };
            var styleTypes = new[] { typeof(BGStyleLight), typeof(BGStyleDark) };

            foreach (var resourcesType in resourcesTypes)
            {
                var fields = resourcesType.GetFields(BindingFlags.Public | BindingFlags.Static);
                foreach (var field in fields)
                {
                    if (field.FieldType != typeof(BGEditorIcon)) continue;
                    var icon = (BGEditorIcon)field.GetValue(null);
                    icon?.ReleaseTexture();
                }
            }

            foreach (var styleType in styleTypes)
            {
                var fields = styleType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                foreach (var field in fields)
                {
                    if (field.FieldType != typeof(GUIStyle)) continue;
                    field.SetValue(null, null);
                }
            }

            BGEditorIcon.ResetStyles();
            BGLocalizationEditorUglyHacks.ResetStyles();
            BGDeltaManager.ResetStyles();
            BGRepoWindow.ResetStyles();
        }

        private void BoolField(string message, string tooltip, bool value, Action<bool> setter)
        {
            BGEditorUtility.Horizontal(() =>
            {
                GUILayout.Label(new GUIContent(message, tooltip), BGStyle.Editor_label);
                var newValue = GUILayout.Toggle(value, "", BGStyle.Editor_toggle);
                if (newValue != value) setter(newValue);
                GUILayout.FlexibleSpace();
            });
        }

        private void ColorField(Func<string> message, string tooltip, Color color, Action<Color> newColorAction, Action resetAction)
        {
            BGEditorUtility.Horizontal(() =>
            {
                GUILayout.Label(new GUIContent(message(), tooltip), BGStyle.Editor_label);
                EditorGUI.BeginChangeCheck();
                var newColor = EditorGUILayout.ColorField(color, GUILayout.Width(80));
                if (EditorGUI.EndChangeCheck()) newColorAction(newColor);

                if (BGEditorUtility.Button("Reset", 60)) resetAction();

                GUILayout.FlexibleSpace();
            });
        }
    }
}