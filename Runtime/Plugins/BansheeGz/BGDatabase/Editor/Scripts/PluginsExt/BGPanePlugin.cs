/*
<copyright file="BGPanePlugin.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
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
        private readonly BGPluginsManager.PluginVersion installedVersion;
        private readonly BGPluginsManager.PluginVersion availableVersion;
        private readonly string pluginLocation;
        private readonly string dependencies;

        private string PluginClassName
        {
            get
            {
                var result = model.pluginClass;
                var dotIndex = model.pluginClass.LastIndexOf('.');
                if (dotIndex > 0) result = result.Substring(dotIndex + 1);
                return result;
            }
        }

        public BGPanePlugin(BGPluginsManager.PluginModel model)
        {
            this.model = model;
            installedVersion = BGPluginsManager.GetInstalled(model);
            availableVersion = BGPluginsManager.GetAvailable(model);
            if (installedVersion != null)
            {
                var scripts = Directory.GetFiles(Application.dataPath, PluginClassName + ".cs", SearchOption.AllDirectories);
                if (scripts.Length == 1)
                {
                    try
                    {
                        var location = scripts[0];
                        var dir = new DirectoryInfo(Path.GetDirectoryName(location));
                        if (dir.Name == "Scripts") dir = dir.Parent;
                        if (dir.Name == "Editor") dir = dir.Parent;
                        pluginLocation = BGEditorUtility.GetRelativePath(dir.FullName);
                    }
                    catch
                    {
                        //ignore
                    }
                }
            }

            if (model.dependencies != null && model.dependencies.Length > 0)
            {
                dependencies = "";
                foreach (var dependency in model.dependencies)
                {
                    if (dependencies.Length != 0) dependencies += ", ";
                    dependencies += dependency.asset;
                    dependencies += IsInstalled(dependency) ? "" : "<color=red>[Not installed]</color>";
                }
            }
        }

        public override void Gui()
        {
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
            if (pluginLocation != null) BGEditorUtility.Label("Location : " + pluginLocation);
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
            if (dependencies != null)  GUILayout.Label("Dependencies : " + dependencies, new GUIStyle(BGStyle.Editor_label){richText = true});
            BGEditorUtility.Horizontal(() =>
            {
                if (BGEditorUtility.Button(new GUIContent("Home page", "Open plugin docs page in your browser"))) Application.OpenURL(model.url);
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
            if (model.dependencies?.Length > 0)
            {
                foreach (var modelDependency in model.dependencies)
                {
                    if (BGEditorUtility.ShowInfo(
                            !IsInstalled(modelDependency),
                            "It looks like the required asset [$] is not installed! Please install this asset before installing this plug-in",
                            modelDependency.asset
                        )
                    ) return;
                }
            }

            BGEditorUtility.CatchException(() =>
            {
                var client = new BGLiveUpdateLoaderWebClient.MyWebClient() { Timeout = 10 * 1000 };
                var data = client.DownloadData(model.downloadUrl);
                var fileName = FileUtil.GetUniqueTempPathInProject();
                File.WriteAllBytes(fileName, data);
                AssetDatabase.ImportPackage(fileName, interactively);
            });
        }

        private static bool IsInstalled(BGPluginsManager.DependencyModel modelDependency)
        {
            var type = BGUtil.GetType(modelDependency.classToCheck);
            if (type == null && !string.IsNullOrEmpty(modelDependency.classToCheck2)) type = BGUtil.GetType(modelDependency.classToCheck2);
            return type != null;
        }
    }
}