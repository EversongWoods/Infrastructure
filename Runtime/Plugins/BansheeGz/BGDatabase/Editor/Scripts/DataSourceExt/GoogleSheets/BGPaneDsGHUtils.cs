/*
<copyright file="BGPaneDsGHUtils.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGPaneDsGHUtils
    {
        internal static BGSpreadsheetInfo GetInfo(BGDsGoogleSheets ds)
        {
            var service = ds.Service;
            if (service == null) throw new Exception("Can not initialize GoogleSheet service");
            if (!(service is BGGoogleSheetSpreadsheetInfoProvider localeProvider))
                throw new Exception("Google Sheets plugin is outdated, upgrade to version 1.8 or higher");
            var info = localeProvider.GetInfo();
            if (info == null) throw new Exception("Unable to find spreadsheet");
            return info;
        }

        internal static void GetFromUrlButton(Action<string> setter)
        {
            if (BGEditorUtility.Button(new GUIContent("Get from URL", "Click to open utility popup: Copy paste URL from your browser to find spreadsheet ID"),
                    100))
            {
                var url = "";
                BGPopup.Popup("Retrieve Google Sheet ID from URL", 700, 200, popup =>
                {
                    BGEditorUtility.HelpBox(
                        "Open target spreadsheet in your browser, copy/paste URL to field below and press 'Parse' button to retrieve Spreadsheet ID. " +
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
                                "Invalid URL: " + url +
                                ". Correct URL example: https://docs.google.com/spreadsheets/d/pleoEwvFWLiolhgQmoE4B_E2ol59jwS7fblbA6TCrCnw/edit");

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