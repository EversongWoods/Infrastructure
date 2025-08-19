/*
<copyright file="BGPaneDsGoogleSheets.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [DS(DataSourceType = typeof(BGDsGoogleSheets))]
    public partial class BGPaneDsGoogleSheets : BGPaneDs
    {
        private readonly BGSyncNameMapConfigEditor nameMapConfigEditor = new BGSyncNameMapConfigEditor(true);
        private readonly BGSyncIdConfigEditor idConfigEditor = new BGSyncIdConfigEditor(true);
        private readonly BGSyncRelationsConfigEditor relationsEditor = new BGSyncRelationsConfigEditor(true);
        private BGTabbedViewCompact tabbedView;

        private BGButtonGroup dataSourceTypeButtonGroup;
        private BGSyncDisabledConfigEditor disabledConfigEditor;

        public BGButtonGroup DataSourceTypeButtonGroup
        {
            get
            {
                if (dataSourceTypeButtonGroup != null) return dataSourceTypeButtonGroup;

                dataSourceTypeButtonGroup = new BGButtonGroup(new GUIContent("DataSource Type", "Each type uses it's own parameters to access GoogleSheets API"), 150, new[]
                {
                    new GUIContent("OAuth 2.0", "Read/Write access to public/private spreadsheets"),
                    new GUIContent("Service", "Read/Write access to public/private spreadsheets when permission is given"),
                    new GUIContent("API Key", "Read only access to public spreadsheets"),
                    new GUIContent("Anonymous", "Read only access to public spreadsheets")
                }, new[] { 120, 120, 120, 120 }, () =>
                {
                    var ds = (BGDsGoogleSheets)model.DataSource;
                    ds.DataSourceType = (BGDsGoogleSheets.DataSourceTypeEnum)dataSourceTypeButtonGroup.Current;
                    BGSettingsEditor.FireChange();
                });
                return dataSourceTypeButtonGroup;
            }
        }

        public override void Gui()
        {
            var ds = (BGDsGoogleSheets)model.DataSource;

            if (tabbedView == null)
            {
                disabledConfigEditor = new BGSyncDisabledConfigEditor(ds.DisabledConfig ?? (ds.DisabledConfig = new BGSyncDisabledConfig()), BGSettingsEditor.FireChange);
                tabbedView = new BGTabbedViewCompact(new[] { "Main parameters", "JSON view", "Names mappings", "Rows mappings", "References", "Disabled config" },
                    new BGView[]
                    {
                        new DefaultView(() =>
                        {
                            DataSourceTypeButtonGroup.Gui((int)ds.DataSourceType);

                            switch (ds.DataSourceType)
                            {
                                case BGDsGoogleSheets.DataSourceTypeEnum.OAuth:
                                    BGSettingsEditor.TextField("Client Id", ds.ClientId, s => ds.ClientId = s);
                                    BGSettingsEditor.TextField("Client secret", ds.ClientSecret, s => ds.ClientSecret = s);
                                    BGSettingsEditor.TextField("Application name", ds.ApplicationName, s => ds.ApplicationName = s);
                                    break;
                                case BGDsGoogleSheets.DataSourceTypeEnum.Service:
                                    BGSettingsEditor.TextField("Client email", ds.ClientEmail, s => ds.ClientEmail = s);

                                    BGEditorUtility.Horizontal(() =>
                                    {
                                        GUILayout.Label("Private Key", BGStyle.Editor_label, GUILayout.Width(146));
                                        BGEditorUtility.Vertical(() =>
                                        {
                                            if (BGEditorUtility.Button("Copy", 42))
                                            {
                                                BGEditorUtility.ExitIf(string.IsNullOrEmpty(ds.PrivateKey), "Nothing to copy: your private key is empty!");
                                                BGEditorUtility.CopyToClipboard(ds.PrivateKey);
                                            }

                                            if (BGEditorUtility.Button("Paste", 42))
                                            {
                                                var clipboardValue = BGEditorUtility.GetClipboardValue();
                                                BGEditorUtility.ExitIf(string.IsNullOrEmpty(clipboardValue), "Nothing to paste: your clipboard is empty!");
                                                ds.PrivateKey = clipboardValue;
                                                if (!string.IsNullOrEmpty(ds.PrivateKey)) ds.PrivateKey = ds.PrivateKey.Replace("\\n", "\n");
                                                BGSettingsEditor.FireChange();
                                            }

                                            if (BGEditorUtility.Button("Clear", 42))
                                            {
                                                ds.PrivateKey = "";
                                                BGSettingsEditor.FireChange();
                                            }
                                        }, GUILayout.Width(44));

                                        GUI.enabled = false;
                                        var newPrivateKey = EditorGUILayout.TextArea(ds.PrivateKey, BGStyle.Editor_textArea, GUILayout.Height(60));
                                        GUI.enabled = true;
/*
                        if (string.Equals(newPrivateKey, ds.PrivateKey)) return;
                        
                        ds.PrivateKey = newPrivateKey;
                        BGSettingsEditor.FireChange();
*/
                                    });

                                    break;
                                case BGDsGoogleSheets.DataSourceTypeEnum.APIKey:
                                    BGSettingsEditor.TextField("API Key", ds.APIKey, s => ds.APIKey = s);
                                    break;
                                case BGDsGoogleSheets.DataSourceTypeEnum.Anonymous:
                                    break;
                                default:
                                    throw new ArgumentOutOfRangeException("ds.DataSourceType");
                            }

                            BGEditorUtility.Horizontal(() =>
                            {
                                BGSettingsEditor.TextField("Spreadsheet ID", ds.SpreadSheetId, s => ds.SpreadSheetId = s);
                                GetFromUrlButton(result =>
                                {
                                    ds.SpreadSheetId = result;
                                    BGSettingsEditor.FireChange();
                                });

                                if (BGEditorUtility.Button(new GUIContent("How to get ID value?", "Open help page in your browser"), 130))
                                    Application.OpenURL("https://developers.google.com/sheets/api/guides/concepts#spreadsheet_id");

                                using (BGUsingEditor.DisableGUI(string.IsNullOrEmpty(ds.SpreadSheetId)))
                                {
                                    if (BGEditorUtility.Button(new GUIContent("Open", "Open spreadsheet in your browser"), 40))
                                        Application.OpenURL("https://docs.google.com/spreadsheets/d/" + ds.SpreadSheetId + "/view");
                                }
                            });


                            switch (ds.DataSourceType)
                            {
                                case BGDsGoogleSheets.DataSourceTypeEnum.OAuth:
                                    BGEditorUtility.Horizontal(() =>
                                    {
                                        BGEditorUtility.Label("Tokens", 80);
                                        BGEditorUtility.Vertical(BGStyle.Pane, () =>
                                        {
                                            BGSettingsEditor.TextField("Token", ds.AccessToken, s => ds.AccessToken = s);
                                            BGSettingsEditor.TextField("Refresh Token", ds.RefreshToken, s =>
                                            {
                                                ds.RefreshToken = s;
                                            });
                                        });

                                        if (GUILayout.Button("Get new tokens", BGStyle.Button, GUILayout.Width(100)))
                                        {
                                            BGEditorUtility.ExitIf(string.IsNullOrEmpty(ds.ClientId), "Client Id is a required field");
                                            BGEditorUtility.ExitIf(string.IsNullOrEmpty(ds.ClientSecret), "Client secret is a required field");
                                            BGEditorUtility.ExitIf(string.IsNullOrEmpty(ds.ApplicationName), "Application name is a required field");
                                            BGEditorUtility.ExitIf(string.IsNullOrEmpty(ds.SpreadSheetId), "SpreadSheet id is a required field");

                                            BGGoogleSheetRefreshTokenServiceI refreshTokenService = null;
                                            try
                                            {
                                                refreshTokenService = ds.TryToCreateService(null).CreateRefreshTokenService();
                                            }
                                            catch (Exception e)
                                            {
                                                Debug.LogException(e);
                                                BGEditorUtility.Exit(e.Message);
                                            }

                                            if (refreshTokenService is BGGoogleSheetRefreshTokenServiceIV2 refreshTokenServiceV2)
                                            {
                                                BGOath2WindowRedirect.ShowUp(refreshTokenServiceV2, (token, port) =>
                                                {
                                                    BGEditorUtility.CatchException(() =>
                                                    {
                                                        refreshTokenServiceV2.Exchange(port, token, out ds.AccessToken, out ds.RefreshToken);
                                                        BGSettingsEditor.FireChange();
                                                    });
                                                });
                                            }
                                            else
                                            {
                                                //oob flow to be discontinued by 10/22
                                                Application.OpenURL(refreshTokenService.Url);
                                                BGOath2WindowOOB.ShowUp(token =>
                                                {
                                                    BGEditorUtility.CatchException(() =>
                                                    {
                                                        refreshTokenService.Exchange(token, out ds.AccessToken, out ds.RefreshToken);
                                                        BGSettingsEditor.FireChange();
                                                    });
                                                });
                                            }
                                        }
                                    });

                                    break;
                                case BGDsGoogleSheets.DataSourceTypeEnum.Service:
                                    BGEditorUtility.HelpBox("This DataSource type requires permission to be added to spreadsheet (using email)", MessageType.Info);
                                    break;
                                case BGDsGoogleSheets.DataSourceTypeEnum.APIKey:
                                    BGEditorUtility.HelpBox("This DataSource type is 1) readonly 2) can not access private spreadsheets", MessageType.Info);
                                    break;
                                case BGDsGoogleSheets.DataSourceTypeEnum.Anonymous:
                                    BGEditorUtility.HelpBox("This DataSource type is 1) readonly 2) can not access private spreadsheets 3) do not have access to raw/input values", MessageType.Info);
                                    break;
                                default:
                                    throw new ArgumentOutOfRangeException("ds.DataSourceType");
                            }

                            BGEditorUtility.Horizontal(() =>
                            {
                                BGEditorUtility.Label("Utilities:", (int)EditorGUIUtility.labelWidth);

                                using (BGUsingEditor.DisableGUI(string.IsNullOrEmpty(ds.SpreadSheetId)))
                                {
                                    if (BGEditorUtility.Button("Data structure extraction wizard", 200)) BGImportStructureWizard.Open(null, ds, false);
                                }
                            });
                        }),
                        GetJsonView(ds),
                        new DefaultView(() =>
                        {
                            if (ds.NameMapConfigEnabled && ds.NameMapConfig == null) ds.NameMapConfig = new BGSyncNameMapConfig();
                            nameMapConfigEditor.Gui(ds.NameMapConfig, ds.NameMapConfigEnabled, b =>
                            {
                                ds.NameMapConfigEnabled = b;
                                BGSettingsEditor.FireChange();
                            });
                        }),
                        new DefaultView(() =>
                        {
                            idConfigEditor.Gui(ds.IdConfig, ds.IdConfigEnabled, b =>
                            {
                                ds.IdConfigEnabled = b;
                                BGSettingsEditor.FireChange();
                            });
                        }),
                        new DefaultView(() =>
                        {
                            relationsEditor.Gui(ds.RelationsConfig, ds.IdConfig, ds.RelationsConfigEnabled, b =>
                            {
                                ds.RelationsConfigEnabled = b;
                                BGSettingsEditor.FireChange();
                                BGEditorUtility.ExitGui();
                            });
                        }),
                        new DefaultView(() =>
                        {
                            disabledConfigEditor.Gui();
                        })
                    }
                );
            }

            GUILayout.Space(6);
            tabbedView.Gui();
        }

        public static void GetFromUrlButton(Action<string> setter)
        {
            if (BGEditorUtility.Button(new GUIContent("Get from URL", "Click to open utility popup: Copy paste URL from your browser to find spreadsheet ID"), 90))
            {
                var url = "";
                BGPopup.Popup("Retrieve Google Sheet ID from URL", 700, 200, popup =>
                {
                    BGEditorUtility.HelpBox("Open target spreadsheet in your browser, copy/paste URL to field below and press 'Parse' button to retrieve Spreadsheet ID. " +
                                            "URL example: https://docs.google.com/spreadsheets/d/pleoEwvFWLiolhgQmoE4B_E2ol59jwS7fblbA6TCrCnw/edit", MessageType.Info);
                    BGEditorUtility.Horizontal(() =>
                    {
//                            BGEditorUtility.Label("URL", 60);
//                            url = GUILayout.TextField(url);
                        using (BGUsingEditor.LabelWidth(60))
                        {
                            BGEditorUtility.TextField("URL", url, s => url = s);
                        }

                        if (BGEditorUtility.Button("Parse", 60))
                        {
                            BGEditorUtility.ExitIf(string.IsNullOrEmpty(url), "URL field is empty");
                            var dIndex = url.IndexOf("/d/", StringComparison.Ordinal);
                            BGEditorUtility.ExitIf(dIndex == -1,
                                "Invalid URL: " + url + ". Correct URL example: https://docs.google.com/spreadsheets/d/pleoEwvFWLiolhgQmoE4B_E2ol59jwS7fblbA6TCrCnw/edit");

                            var result = url.Substring(dIndex + 3);
                            var slash = result.IndexOf("/", StringComparison.Ordinal);
                            result = slash == -1 ? result : result.Substring(0, slash);
                            setter(result);
                            popup.Close();
                        }
                    });
                });
            }
        }
    }
}