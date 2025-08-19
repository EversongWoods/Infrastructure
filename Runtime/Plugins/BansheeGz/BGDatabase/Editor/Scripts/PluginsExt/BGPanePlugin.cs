/*
<copyright file="BGPanePlugin.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.IO;
using System.Net;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPanePlugin : BGView
    {
        private readonly BGPluginsManager.PluginModel model;

        public BGPanePlugin(BGPluginsManager.PluginModel model)
        {
            this.model = model;
        }

        public override void Gui()
        {
            var installedVersion = BGPluginsManager.GetInstalled(model);
            var availableVersion = BGPluginsManager.GetAvailable(model);
            if (availableVersion != null && availableVersion.UpdateAvailable(installedVersion)) GUILayout.Label("Update available!", BGStyle.Attention);

            BGEditorUtility.HelpBox(model.description, MessageType.Info);
            BGEditorUtility.Horizontal(() =>
            {
                string status;
                GUIStyle style;
                if (installedVersion == null)
                {
                    style = new GUIStyle(BGStyle.Editor_label) { normal = { textColor = new Color(1f, 0f, 0.09f) } };
                    status = "Not installed";
                }
                else
                {
                    style = new GUIStyle(BGStyle.Editor_label) { normal = { textColor = new Color(0f, 0.61f, 0.13f) } };
                    status = "Installed (version " + installedVersion.ToString() + ")";
                }

                BGEditorUtility.Label("Status: ");
                GUILayout.Label(status, style);
                GUILayout.FlexibleSpace();
            });
            BGEditorUtility.Label("Last plugin version : " + model.version);
            BGEditorUtility.Label("Release date : " + model.releaseDate);
            if (!string.IsNullOrEmpty(model.requiredVersion))
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("Required BGDatabase version : " + model.requiredVersion);
                    BGEditorUtility.Label(" (installed " + BGRepo.Version + ")");
                    if (MainPackageRequireUpdate) GUILayout.Label("BGDatabase needs to be updated!", BGStyle.Attention);

                    GUILayout.FlexibleSpace();
                });

            BGEditorUtility.Horizontal(() =>
            {
                if (BGEditorUtility.Button("Home page")) Application.OpenURL(model.url);
                GUILayout.Space(8);
                if (!string.IsNullOrEmpty(model.downloadUrl))
                {
                    if (BGEditorUtility.Button("Import silently")) Import(false);
                    if (BGEditorUtility.Button("Import interactively")) Import(true);
                }

                GUILayout.FlexibleSpace();
            });
        }

        private bool MainPackageRequireUpdate
        {
            get
            {
                try
                {
                    return new BGPluginsManager.MainPackageVersion(BGRepo.Version).CompareTo(new BGPluginsManager.MainPackageVersion(model.requiredVersion)) < 0;
                }
                catch
                {
                    //ignore
                    return false;
                }
            }
        }

        private void Import(bool interactively)
        {
            if (BGEditorUtility.ShowInfo(MainPackageRequireUpdate, "BGDatabase needs to be updated before importing this plug-in!")) return;
            BGEditorUtility.CatchException(() =>
            {
                var client = new BGLiveUpdateLoaderWebClient.MyWebClient() { Timeout = 10 * 1000 };
                var data = client.DownloadData(model.downloadUrl);
                var fileName = FileUtil.GetUniqueTempPathInProject();
                File.WriteAllBytes(fileName, data);
                AssetDatabase.ImportPackage(fileName, interactively);
            });
        }
    }
}