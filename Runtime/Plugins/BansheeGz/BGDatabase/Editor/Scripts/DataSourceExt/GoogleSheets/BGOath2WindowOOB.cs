/*
<copyright file="BGOath2WindowOOB.cs" company="Origine">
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
    //this flow will be deprecated since Oct 2022
    internal class BGOath2WindowOOB : EditorWindow
    {
        private string token;
        private Action<string> tokenAction;

        public BGOath2WindowOOB() => titleContent.text = "Oath token Request";

        public static void ShowUp(Action<string> tokenAction)
        {
            var instance = GetWindow<BGOath2WindowOOB>();
            instance.tokenAction = tokenAction;
            instance.ShowPopup();
        }

        private void OnGUI()
        {
            BGEditorUtility.WindowLayout("Google token", () =>
            {
                // EditorGUILayout.LabelField("Please input token from your browser");
                BGEditorUtility.HelpBox("Copy and paste the token from your browser to the input field below and press on 'Go!' button. " +
                                        "[WARNING] you are using OOB deprecated flow to be discontinued on 10/22. " +
                                        "Please upgrade to the latest versions of BGDatabase asset and GoogleSheets plugin", MessageType.Warning);
                token = EditorGUILayout.TextField("Request Token (copy from browser)", token, BGStyle.Editor_textField);
                if (!GUILayout.Button("Go!", BGStyle.Button)) return;

                BGEditorUtility.ExitIf(string.IsNullOrEmpty(token), "Please copy the value from the browser and paste here");

                Close();
                tokenAction(token);
            });
        }
    }
}