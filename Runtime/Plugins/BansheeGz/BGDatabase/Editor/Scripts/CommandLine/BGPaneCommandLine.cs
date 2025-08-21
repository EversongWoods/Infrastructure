/*
<copyright file="BGPaneCommandLine.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneCommandLine : BGSettingsViewA
    {
        public override int Order => 100;

        public override string Name => "CommandLine";

        private string command;
        private string result;
        private bool isError;

        public override void Gui()
        {
            BGEditorUtility.HelpBox("This is an experimental feature currently under development", MessageType.Warning);
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Vertical(() =>
                {
                    BGEditorUtility.Label("Commands (Press 'Save Repo' to commit, press 'Reload' to revert):");
                    command = EditorGUILayout.TextArea(command, BGStyle.Editor_textArea, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

                    BGEditorUtility.Horizontal(() =>
                    {
                        GUILayout.Label("Result (" + (isError ? "<color=#e22626>error</color>" : "<color=#12a81a>ok</color>") + "):", new GUIStyle(EditorStyles.label) { richText = true });
                        if (!string.IsNullOrEmpty(result))
                            if (GUILayout.Button("Clear", EditorStyles.miniButton, GUILayout.Width(80)))
                                SetResult("", false);

                        GUILayout.FlexibleSpace();
                    });

                    EditorGUILayout.TextArea(result, BGStyle.Editor_textArea, GUILayout.ExpandWidth(true), GUILayout.Height(80));
                }, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
                BGEditorUtility.Vertical(() =>
                {
                    if (BGEditorUtility.Button(new GUIContent("Run", "Run commands, entered in the text field"), 100)) Run(command);
                    if (BGEditorUtility.Button(new GUIContent("Run file", "Run commands from a file"), 100))
                        BGEditorUtility.OpenFile("Open script", null, null, path =>
                        {
                            BGEditorUtility.ExitIf(!File.Exists(path), "Can not open file at path $: file does not exist", path);

                            command = "Run " + path;

                            Run(File.ReadAllText(path));
                        });

                    if (BGEditorUtility.Button(new GUIContent("Help", "Open help in your browser"), 100)) 
                        Application.OpenURL("https://www.Origine.com/BGDatabase/Misc/CommandLine");
                }, GUILayout.Width(100));
            });
        }

        private void Run(string command)
        {
            var commandResult = "";
            try
            {
                BGCommandLine.Run(command, val => commandResult += val + Environment.NewLine);
                SetResult(commandResult, false);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                commandResult += "Error: " + e.Message;
                SetResult(commandResult, true);
            }

            GUIUtility.ExitGUI();
        }

        private void SetResult(string commandResult, bool error)
        {
            isError = error;
            result = commandResult;
        }
    }
}