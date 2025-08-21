/*
<copyright file="BGPaneDsGHLocale.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Globalization;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneDsGHLocale : BGView
    {
        private readonly BGDsGoogleSheets ds;

        public BGPaneDsGHLocale(BGDsGoogleSheets ds) => this.ds = ds;

        public override void Gui()
        {
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label(new GUIContent("Number format for import", "It affects how numbers are parsed while data importing"));
                var newFormat = (BGDsGoogleSheets.ReadFormatEnum)EditorGUILayout.EnumPopup(ds.ReadFormat, BGStyle.Editor_MiniPopup,
                    GUILayout.Width(180));
                if (newFormat != ds.ReadFormat)
                {
                    ds.ReadFormat = newFormat;
                    BGSettingsEditor.FireChange();
                }

                switch (ds.ReadFormat)
                {
                    case BGDsGoogleSheets.ReadFormatEnum.CurrentLocalCulture:
                    {
                        ShowCulture(CultureInfo.CurrentCulture);
                        break;
                    }
                    case BGDsGoogleSheets.ReadFormatEnum.InvariantCulture:
                    {
                        ShowCulture(CultureInfo.InvariantCulture);
                        break;
                    }
                    case BGDsGoogleSheets.ReadFormatEnum.CultureBased:
                    {
                        BGEditorUtility.Label(new GUIContent("Culture", "Valid C# CultureInfo identifier"), GUILayout.Width(60));
                        var newCountry = EditorGUILayout.TextField(ds.ReadFormatCountry, BGStyle.Editor_textField, GUILayout.Width(60));
                        if (newCountry != ds.ReadFormatCountry)
                        {
                            ds.ReadFormatCountry = newCountry;
                            BGSettingsEditor.FireChange();
                        }

                        if (BGEditorUtility.Button(new GUIContent("Help", "Open help page in your browser"), 40))
                            Application.OpenURL(
                                "https://learn.microsoft.com/en-us/dotnet/api/system.globalization.cultureinfo?view=net-7.0#CultureNames");
                        try
                        {
                            ShowCulture(new CultureInfo(ds.ReadFormatCountry));
                        }
                        catch (Exception e)
                        {
                            GUILayout.Label($"[{ds.ReadFormatCountry}] code is not a valid CultureInfo identifier",
                                new GUIStyle(BGStyle.Editor_label) { normal = { textColor = Color.red } });
                        }

                        break;
                    }
                    case BGDsGoogleSheets.ReadFormatEnum.UseSpreadsheetCulture:
                    {
                        ShowRequestLocale();
                        break;
                    }
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                GUILayout.FlexibleSpace();
            });
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label(new GUIContent("Number format for export",
                    "It affects how numbers are constructed while data exporting"));
                var newFormat = (BGDsGoogleSheets.WriteFormatEnum)EditorGUILayout.EnumPopup(ds.WriteFormat, BGStyle.Editor_MiniPopup,
                    GUILayout.Width(180));
                if (newFormat != ds.WriteFormat)
                {
                    ds.WriteFormat = newFormat;
                    BGSettingsEditor.FireChange();
                }

                switch (ds.WriteFormat)
                {
                    case BGDsGoogleSheets.WriteFormatEnum.CurrentLocalCulture:
                    {
                        ShowCulture(CultureInfo.CurrentCulture);
                        break;
                    }
                    case BGDsGoogleSheets.WriteFormatEnum.InvariantCulture:
                    {
                        ShowCulture(CultureInfo.InvariantCulture);
                        break;
                    }
                    case BGDsGoogleSheets.WriteFormatEnum.CultureBased:
                    {
                        BGEditorUtility.Label(new GUIContent("Country", "Valid C# CultureInfo identifier"), GUILayout.Width(60));
                        var newCountry = EditorGUILayout.TextField(ds.WriteFormatCountry, BGStyle.Editor_textField, GUILayout.Width(60));
                        if (newCountry != ds.WriteFormatCountry)
                        {
                            ds.WriteFormatCountry = newCountry;
                            BGSettingsEditor.FireChange();
                        }

                        if (BGEditorUtility.Button(new GUIContent("Help", "Open help page in your browser"), 40))
                            Application.OpenURL(
                                "https://learn.microsoft.com/en-us/dotnet/api/system.globalization.cultureinfo?view=net-7.0#CultureNames");
                        try
                        {
                            ShowCulture(new CultureInfo(ds.WriteFormatCountry));
                        }
                        catch (Exception e)
                        {
                            GUILayout.Label($"[{ds.ReadFormatCountry}] code is not a valid CultureInfo identifier",
                                new GUIStyle(BGStyle.Editor_label) { normal = { textColor = Color.red } });
                        }

                        break;
                    }
                    case BGDsGoogleSheets.WriteFormatEnum.UseSpreadsheetCulture:
                    {
                        ShowRequestLocale();
                        break;
                    }
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                GUILayout.FlexibleSpace();
            });
        }
        private static void ShowCulture(CultureInfo culture) => BGEditorUtility.Label(culture.DisplayName + ", 1000.12=" + (1000.12f.ToString(culture)));
        private void ShowRequestLocale()
        {
            if (!BGEditorUtility.Button(new GUIContent("Request",
                    "If data source is set up properly, you can request GoogleSheet to learn which locale is currently used." +
                    "Alternatively, you can learn which locale is used using Google Sheets GUI File->Settings->Locale"))) return;
            try
            {
                BGEditorUtility.ShowInfo("Current locale is : " + BGPaneDsGHUtils.GetInfo(ds).locale);
            }
            catch (Exception e)
            {
                BGEditorUtility.ShowInfo("Error: " + e.Message);
            }
        }
    }
}