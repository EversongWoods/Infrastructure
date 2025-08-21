/*
<copyright file="BGPluginsManager.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace Origine.BGDatabase.Editor
{
    public static class BGPluginsManager
    {
        private const int PluginTabIndex = 5;
        private static readonly Dictionary<BGId, PluginVersion> id2AvailablePlugins = new Dictionary<BGId, PluginVersion>();
        private static readonly Dictionary<BGId, PluginVersion> id2InstalledPlugins = new Dictionary<BGId, PluginVersion>();


        //url to retrieve actual plugins list
        private const string Url = "https://www.Origine.com/BGDatabase/Downloads/plugins.json";

        //url for downloading
        public const string BrowUrl = "https://www.Origine.com/BGDatabase/Downloads";

        private static PluginsList cachedList;
        private static bool updating;

        private static bool localFileChecked;

        // private static string LocalFilePath => Path.Combine(Application.persistentDataPath, "bgdatabase-plugins.json");
        private static string LocalFilePath => Path.Combine(BGSettingsEditor.SettingsFolder, "bgdatabase-plugins.json");

        private static GUIContent updateContent;

        //====================================================================================================
        //                                Public
        //====================================================================================================
        public static bool Updating => updating;

        public static void DecorateTabView(BGTabbedView tabbedView)
        {
            tabbedView.DecorateTab(UpdateAvailable(), PluginTabIndex, ref updateContent, BGBinaryResources.BGNotValidOnly.Texture);
        }


        private static bool UpdateAvailable()
        {
            if (cachedList?.plugins == null) return false;

            for (var i = 0; i < cachedList.plugins.Count; i++)
            {
                var plugin = cachedList.plugins[i];
                var installed = GetInstalled(plugin);
                if (installed == null) continue;
                var available = GetAvailable(plugin);
                if (available != null && available.UpdateAvailable(installed)) return true;
            }

            return false;
        }

        public static PluginsList List
        {
            get
            {
                var list = cachedList;
                if (list != null) return list;
                ReadLocal();
                return cachedList;
            }
        }

        public static void RemoteUpdate(bool force = false)
        {
            //this is not atomic but probably it does not matter in this particular case
            if (updating) return;
            updating = true;
            var needToUpdate = true;
            try
            {
                if (!force)
                {
                    //check local cache
                    var list = List;
                    if (list != null && list.readTime > 0)
                    {
                        var readTime = new DateTime(list.readTime);
                        var timeSpan = DateTime.Now - readTime;
                        if (timeSpan.TotalHours < 24) needToUpdate = false;
                    }
                }

                if (needToUpdate) ReadRemote();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            finally
            {
                if (!needToUpdate) updating = false;
            }
        }

        public static PluginVersion GetAvailable(PluginModel model)
        {
            if (id2AvailablePlugins.TryGetValue(model.Id, out var result)) return result;
            result = new PluginVersion(model.version);
            id2AvailablePlugins[model.Id] = result;
            return result;
        }

        public static PluginVersion GetInstalled(PluginModel model)
        {
            if (id2InstalledPlugins.TryGetValue(model.Id, out var result)) return result;
            var pluginType = BGUtil.GetType(model.pluginClass);
            if (pluginType != null)
            {
                var attribute = BGUtil.GetAttribute<BGPluginAttribute>(pluginType);
                if (attribute != null) result = new PluginVersion(attribute.Version);
                else if (typeof(BGPlugin).IsAssignableFrom(pluginType))
                    try
                    {
                        var instance = (BGPlugin)Activator.CreateInstance(pluginType);
                        if (instance != null) result = new PluginVersion(instance.Version);
                    }
                    catch
                    {
                    }

                if (result == null) result = new PluginVersion(0, 0);
            }
            else
            {
                if (!string.IsNullOrEmpty(model.packageClass))
                {
                    var packageType = BGUtil.GetType(model.packageClass);
                    if (packageType != null) result = new PluginVersion(0, 0);
                }
            }

            id2InstalledPlugins[model.Id] = result;
            return result;
        }

        //====================================================================================================
        //                                Private
        //====================================================================================================
        private static void ReadLocal()
        {
            if (localFileChecked) return;
            localFileChecked = true;
            var localPath = LocalFilePath;
            if (!File.Exists(localPath)) return;

            var content = File.ReadAllText(localPath, Encoding.UTF8);
            if (content.Length > 0) FromText(content);
        }

        private static void FromText(string content)
        {
            cachedList = JsonUtility.FromJson<PluginsList>(content);
            id2InstalledPlugins.Clear();
            id2AvailablePlugins.Clear();
        }

        private static string ToText() => JsonUtility.ToJson(cachedList);


        private static void ReadRemote()
        {
            var request = UnityWebRequest.Get(Url);
            var op = request.SendWebRequest();
            op.completed += (aop) =>
            {
                try
                {
                    if (request.isHttpError || request.isNetworkError || !string.IsNullOrEmpty(request.error)) return;
                    var content = request.downloadHandler.text;
                    FromText(content);
                    if (cachedList != null)
                    {
                        cachedList.readTime = DateTime.Now.Ticks;
                        if (!Directory.Exists(BGSettingsEditor.SettingsFolder)) Directory.CreateDirectory(BGSettingsEditor.SettingsFolder);
                        File.WriteAllText(LocalFilePath, ToText(), Encoding.UTF8);
                    }
                }
                finally
                {
                    updating = false;
                    request.Dispose();
                }
            };
        }

        //====================================================================================================
        //                                Nested
        //====================================================================================================

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class PluginsList
        {
            public long readTime;
            public List<PluginModel> plugins;
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class PluginModel : BGObjectWithNameI
        {
            private BGId _id = BGId.NewId;

            public BGId Id
            {
                get
                {
                    if (_id.IsEmpty) _id = new BGId(id);
                    return _id;
                }
            }


            public string Name => name;

            public string version;
            public string id;
            public string releaseDate;
            public string pluginClass;
            public string packageClass;
            public string name;
            public string description;
            public string url;
            public string downloadUrl;
            public string requiredVersion;
            public DependencyModel[] dependencies;
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class DependencyModel
        {
            public string classToCheck;
            public string classToCheck2;
            public string asset;
        }

        public class PluginVersion : IComparable<PluginVersion>
        {
            public bool HasValue => MajorVersion != 0 || MinorVersion != 0;

            public bool First => MajorVersion == 1 && MinorVersion == 0;

            public int MajorVersion;
            public int MinorVersion;

            public PluginVersion(int majorVersion, int minorVersion)
            {
                MajorVersion = majorVersion;
                MinorVersion = minorVersion;
            }

            public PluginVersion(string version)
            {
                try
                {
                    if (!string.IsNullOrEmpty(version))
                    {
                        var dotIndex = version.IndexOf('.');
                        MajorVersion = int.Parse(version.Substring(0, dotIndex));
                        MinorVersion = int.Parse(version.Substring(dotIndex + 1, version.Length - (dotIndex + 1)));
                    }
                }
                catch
                {
                    MajorVersion = 0;
                    MinorVersion = 0;
                }
            }

            public int CompareTo(PluginVersion other)
            {
                var major = MajorVersion.CompareTo(other.MajorVersion);
                if (major != 0) return major;
                return MinorVersion.CompareTo(other.MinorVersion);
            }

            protected bool Equals(PluginVersion other) => MajorVersion == other.MajorVersion && MinorVersion == other.MinorVersion;

            public override bool Equals(object obj)
            {
                if (ReferenceEquals(null, obj)) return false;
                if (ReferenceEquals(this, obj)) return true;
                if (obj.GetType() != GetType()) return false;
                return Equals((PluginVersion)obj);
            }

            public override int GetHashCode()
            {
                unchecked { return (MajorVersion * 397) ^ MinorVersion; }
            }

            public static bool operator ==(PluginVersion left, PluginVersion right) => Equals(left, right);

            public static bool operator !=(PluginVersion left, PluginVersion right) => !Equals(left, right);

            public override string ToString()
            {
                if (!HasValue) return "[not known]";
                return MajorVersion + "." + MinorVersion;
            }

            public bool UpdateAvailable(PluginVersion installedVersion)
            {
                if (installedVersion == null) return false;
                return HasValue && !First && CompareTo(installedVersion) > 0;
            }
        }

        public class MainPackageVersion : PluginVersion, IComparable<MainPackageVersion>
        {
            private readonly int branch;

            public MainPackageVersion(int branch, int majorVersion, int minorVersion) : base(majorVersion, minorVersion)
            {
                this.branch = branch;
            }

            public MainPackageVersion(string version) : base(0, 0)
            {
                var betaIndex = version.ToLower(CultureInfo.InvariantCulture).IndexOf("beta", StringComparison.Ordinal);
                if (betaIndex != -1) version = version.Substring(0, betaIndex);

                var tokens = version.Split('.');
                if (tokens.Length == 3)
                {
                    branch = int.Parse(tokens[0]);
                    MajorVersion = int.Parse(tokens[1]);
                    MinorVersion = int.Parse(tokens[2]);
                }
            }

            public int CompareTo(MainPackageVersion other)
            {
                var branchCompare = branch.CompareTo(other.branch);
                if (branchCompare != 0) return branchCompare;
                return base.CompareTo(other);
            }

            protected bool Equals(MainPackageVersion other) => base.Equals(other) && branch == other.branch && base.Equals(other);

            public override bool Equals(object obj)
            {
                if (ReferenceEquals(null, obj)) return false;
                if (ReferenceEquals(this, obj)) return true;
                if (obj.GetType() != GetType()) return false;
                return Equals((MainPackageVersion)obj);
            }

            public override int GetHashCode()
            {
                unchecked { return (base.GetHashCode() * 397) ^ branch; }
            }

            public static bool operator ==(MainPackageVersion left, MainPackageVersion right) => Equals(left, right);

            public static bool operator !=(MainPackageVersion left, MainPackageVersion right) => !Equals(left, right);

            public override string ToString() => branch + "." + base.ToString();
        }
    }
}