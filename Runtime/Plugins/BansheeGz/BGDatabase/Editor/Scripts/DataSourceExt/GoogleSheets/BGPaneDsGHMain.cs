/*
<copyright file="BGPaneDsGHMain.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneDsGHMain : BGView
    {
        private readonly BGScrollView.DefaultScrollView scrollView;
        private readonly BGDsGoogleSheets ds;
        private BGButtonGroup dataSourceTypeButtonGroup;

        public BGButtonGroup DataSourceTypeButtonGroup
        {
            get
            {
                if (dataSourceTypeButtonGroup != null) return dataSourceTypeButtonGroup;

                dataSourceTypeButtonGroup = new BGButtonGroup(
                    new GUIContent("DataSource Type", "Each type uses it's own parameters to access GoogleSheets API"), 150, new[]
                    {
                        new GUIContent("OAuth 2.0", "Read/Write access to public/private spreadsheets"),
                        new GUIContent("Service", "Read/Write access to public/private spreadsheets when permission is given"),
                        new GUIContent("API Key", "Read only access to public spreadsheets"),
                        new GUIContent("Anonymous", "Read only access to public spreadsheets")
                    }, new[] { 120, 120, 120, 120 }, () =>
                    {
                        ds.DataSourceType = (BGDsGoogleSheets.DataSourceTypeEnum)dataSourceTypeButtonGroup.Current;
                        BGSettingsEditor.FireChange();
                    });
                return dataSourceTypeButtonGroup;
            }
        }

        public BGPaneDsGHMain(BGDsGoogleSheets ds)
        {
            this.ds = ds;
            scrollView = new BGScrollView.DefaultScrollView(RealGui, false, false);
        }

        public override void Gui() => scrollView.Gui();

        private void RealGui()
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
                BGPaneDsGHUtils.GetFromUrlButton(result =>
                {
                    ds.SpreadSheetId = result;
                    BGSettingsEditor.FireChange();
                });

                if (BGEditorUtility.Button(new GUIContent("How to get ID value?", "Open help page in your browser"), 140))
                    Application.OpenURL("https://developers.google.com/sheets/api/guides/concepts#spreadsheet_id");

                using (BGUsingEditor.DisableGUI(string.IsNullOrEmpty(ds.SpreadSheetId)))
                {
                    if (BGEditorUtility.Button(new GUIContent("Open", "Open spreadsheet in your browser"), 50))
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
                            BGSettingsEditor.TextField("Refresh Token", ds.RefreshToken, s => { ds.RefreshToken = s; });
                        });

                        if (GUILayout.Button("Get new tokens", BGStyle.Button, GUILayout.Width(110)))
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
                    BGEditorUtility.HelpBox("This DataSource type requires permission to be added to spreadsheet (using email)",
                        MessageType.Info);
                    break;
                case BGDsGoogleSheets.DataSourceTypeEnum.APIKey:
                    BGEditorUtility.HelpBox("This DataSource type is 1) readonly 2) can not access private spreadsheets", MessageType.Info);
                    break;
                case BGDsGoogleSheets.DataSourceTypeEnum.Anonymous:
                    BGEditorUtility.HelpBox(
                        "This DataSource type is 1) readonly 2) can not access private spreadsheets 3) do not have access to raw/input values",
                        MessageType.Info);
                    break;
                default:
                    throw new ArgumentOutOfRangeException("ds.DataSourceType");
            }

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Utilities:", (int)EditorGUIUtility.labelWidth);

                using (BGUsingEditor.DisableGUI(string.IsNullOrEmpty(ds.SpreadSheetId)))
                {
                    if (BGEditorUtility.Button("Data structure extraction wizard", 220)) BGImportStructureWizard.Open(null, ds, false);
                    if (BGEditorUtility.Button("Check connection", 140))
                    {
                        try
                        {
                            if (ds.DataSourceType == BGDsGoogleSheets.DataSourceTypeEnum.Anonymous)
                                throw new Exception("This utility does not support Anonymous data source type");
                            BGEditorUtility.ShowInfo("Connection ok. Found spreadsheet: " + BGPaneDsGHUtils.GetInfo(ds).name);
                        }
                        catch (Exception e)
                        {
                            BGEditorUtility.ShowInfo("Error: " + e.Message);
                        }
                    }
                }
            });
        }
    }
}