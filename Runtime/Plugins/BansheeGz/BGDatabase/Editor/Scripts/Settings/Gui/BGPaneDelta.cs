/*
<copyright file="BGPaneDelta.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneDelta : BGSettingsViewA
    {
        public override int Order => 120;

        public override string Name => "Delta Mode";

        public override void Gui()
        {
            BGEditorUtility.HelpBox("Delta mode allows to create 'delta'(difference) files, which can be used by Modding addon. See modding addon docs for more info", MessageType.Info);

            EditorGUILayout.LabelField("Status", BGDeltaManager.Ok ? "Enabled" : BGDeltaManager.Error, BGDeltaManager.Ok ? BGStyle.Editor_label : new GUIStyle(BGStyle.Editor_label)
            {
                normal =
                {
                    textColor = Color.red
                }
            });

            if (BGDeltaManager.Ok)
            {
                if (BGEditorUtility.Button("Disable", 80))
                {
                    ExitIfNotSaved();
                    BGSettingsEditor.Model.DeltaMode = false;
                    BGDeltaManager.Unload();
                    BGSettingsEditor.Save();
                }
            }
            else
            {
                if (BGEditorUtility.Button("Enable", 80))
                {
                    ExitIfNotSaved();
                    BGEditorUtility.ExitIf(!BGLocalizationUglyHacks.CanEnableDelta, "Localization addon is not supported.");

                    var settingsEditorModel = BGSettingsEditor.Model;
                    BGEditorUtility.ExitIf(string.IsNullOrEmpty(settingsEditorModel.DeltaPath), "Delta file is not set");
                    BGEditorUtility.ExitIf(!File.Exists(settingsEditorModel.DeltaPath), "Delta file does not exist. path=" + BGSettingsEditor.Model.DeltaPath);

                    BGSettingsEditor.Model.DeltaMode = true;
                    BGDeltaManager.Load();
                    BGSettingsEditor.Save();
                }
            }

            using (BGUsingEditor.DisableGUI(BGDeltaManager.Ok))
            {
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.DelayedTextField("Delta file path", BGSettingsEditor.Model.DeltaPath, s =>
                    {
                        BGSettingsEditor.Model.DeltaPath = ConvertPath(s);
                        BGSettingsEditor.FireChange();
                    });

                    if (!string.IsNullOrEmpty(BGSettingsEditor.Model.DeltaPath) && !File.Exists(BGSettingsEditor.Model.DeltaPath))
                        //file is set but not exists
                        if (BGEditorUtility.Button("Create new file at current location", 220))
                            File.Create(BGSettingsEditor.Model.DeltaPath).Dispose();

                    if (BGEditorUtility.Button("Choose", 60))
                        BGEditorUtility.SaveFile("Delta file", Application.dataPath, "bgdatabase_delta", "bytes", path =>
                        {
                            BGSettingsEditor.Model.DeltaPath = ConvertPath(path);
                            BGSettingsEditor.FireChange();
                        });
                });
            }
        }

        private string ConvertPath(string path)
        {
            if (string.IsNullOrEmpty(path)) return path;
            if (BGEditorUtility.PathUnderProject(path)) path = BGEditorUtility.GetRelativePath(path);
            return path;
        }

        private void ExitIfNotSaved()
        {
            BGEditorUtility.ExitIf(BGRepoWindow.Instance.RepoChanged, "Please, save database before changing delta mode");
            BGEditorUtility.ExitIf(BGRepoWindow.Instance.SettingsChanged, "Please, save settings before changing delta mode");
        }
    }
}