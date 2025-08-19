/*
<copyright file="BGPaneSettingsAssetBundles.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/



//this is obsolete
/*
namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneSettingsAssetBundles : BGSettingsViewA
    {
        public override int Order
        {
            get { return 4; }
        }

        public override string Name
        {
            get { return "Asset Bundles"; }
        }

        
        private readonly AssetBundleList bundlesList;
        private readonly FieldsList fieldsList;
        private readonly BGView pane;
        private readonly List<BGField> fields = new List<BGField>();

        private AssetBundleModel currentModel;
        private readonly BGScrollView scrollView = new BGScrollView();

        public BGPaneSettingsAssetBundles()
        {
            pane = new DefaultView(() =>
            {
                EditorGUILayout.HelpBox("Asset bundles loader was obsolete! Please, use Addressables instead!", MessageType.Warning);
                if (currentModel == null)
                {
                    GUILayout.Label("Chose asset bundle from the list", BGStyle.RedText);
                }
                else
                {
                    EditorGUILayout.TextField("Asset Bundle", currentModel.Name);

                    var found = false;
                    var bundles = AssetDatabase.GetAllAssetBundleNames();
                    if (bundles == null || bundles.Length == 0)
                    {
                        BGEditorUtility.Label("There are no AssetBundles in the project.");
                    }
                    else
                    {
                        foreach (var bundle in bundles)
                        {
                            if (!string.Equals(bundle, currentModel.Name)) continue;

                            var loadedBundles = AssetBundle.GetAllLoadedAssetBundles();
                            if (loadedBundles != null)
                            {
                                foreach (var loadedBundle in loadedBundles)
                                {
                                    if (!string.Equals(loadedBundle.name, currentModel.Name)) continue;
                                    found = true;
                                    break;
                                }
                            }

                            if (!found) found = BGAssetBundlesUtil.LoadBundle(bundle);
                            break;
                        }
                    }

                    BGEditorUtility.HelpBox(found ? "AssetBundle is loaded " : "AssetBundle is not found", MessageType.Info);

                    
                    if (BGEditorUtility.Button(found ? "Rebuild" : "Build new AssetBundle"))
                    {
                        BuildTarget target;
                        switch (Application.platform)
                        {
                            case RuntimePlatform.LinuxEditor:
                                target = BuildTarget.StandaloneLinuxUniversal;
                                break;
                            case RuntimePlatform.WindowsEditor:
                                target = BuildTarget.StandaloneWindows64;
                                break;
                            case RuntimePlatform.OSXEditor:
#if UNITY_2017_3_OR_NEWER
                                target = BuildTarget.StandaloneOSX;
#else
                                target = BuildTarget.StandaloneOSXUniversal;
#endif
                                break;
                            default:
                                BGEditorUtility.ShowError("Unknown Application platform $", Application.platform);
                                return;
                        }

                        BGEditorUtility.SaveFileInProject("Create new asset bundle", currentModel.Name, "unity3d", "Create asset bundle", s =>
                        {
                            var builds = new AssetBundleBuild[1];
                            builds[0] = new AssetBundleBuild
                            {
                                assetBundleName = currentModel.Name,
                                assetNames = AssetDatabase.GetAssetPathsFromAssetBundle(currentModel.Name)
                            };

                            var directoryName = Path.GetDirectoryName(s);
                            BuildPipeline.BuildAssetBundles(directoryName, builds, BuildAssetBundleOptions.None, target);
                            BGAssetBundlesUtil.BundlesLoaded = false;
                        });
                    }
                }
            });

            bundlesList = new AssetBundleList
            {
                OnSelect = model =>
                {
                    currentModel = model;
                    fields.Clear();
                    BGAssetBundlesUtil.ForEachFieldWithBundle((field, loader) =>
                    {
                        if (!string.Equals(loader.AssetBundle, currentModel.Name)) return;
                        fields.Add(field);
                    });
                }
            };

            fieldsList = new FieldsList(() => fields);
        }

        public override void Gui()
        {
            scrollView.Gui(() =>
            {
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Vertical(() => bundlesList.Gui(), GUILayout.Width(200));
                    GUILayout.Space(10);
                    BGEditorUtility.Vertical(() =>
                    {
                        BGEditorUtility.Vertical(BGStyle.Pane, () => pane.Gui() /*, GUILayout.Width(200)#1#);

                        BGEditorUtility.Vertical(() => fieldsList.Gui() /*, GUILayout.Width(200)#1#);
                    });
                });
            });
        }

        private class FieldsList : BGListView<BGField>
        {
            public FieldsList(Func<List<BGField>> provider) : base("Fields", provider)
            {
            }

            protected override void ItemUi(BGField item, GUIStyle guiStyle, bool isCurrent)
            {
                GUILayout.Label(item.FullName, guiStyle);
            }
        }

        private class AssetBundleList : BGListView<AssetBundleModel>
        {
            private readonly List<AssetBundleModel> bundles = new List<AssetBundleModel>();

            public AssetBundleList() : base("Asset Bundles", null)
            {
                Provider = () =>
                {
                    bundles.Clear();
                    BGAssetBundlesUtil.ForEachFieldWithBundle((field, loader) =>
                    {
                        if (bundles.Any(bundle => string.Equals(bundle.Name, loader.AssetBundle))) return;
                        bundles.Add(new AssetBundleModel(loader.AssetBundle));
                    });
                    return bundles;
                };
            }
        }

        private class AssetBundleModel : BGObjectWithNameI
        {
            private static MD5 md5Hasher;
        
            private readonly string name;
            private readonly BGId id;

            public string Name
            {
                get { return name; }
            }

            public BGId Id
            {
                get { return id; }
            }

            public AssetBundleModel(string name)
            {
                this.name = name;

                if (md5Hasher == null) md5Hasher = MD5.Create();
                var data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(name));
                id = new BGId(data);
            }

            protected bool Equals(AssetBundleModel other)
            {
                if (other == null) return false;

                return Equals(name, other.name);
            }

            public override bool Equals(object obj)
            {
                if (ReferenceEquals(null, obj)) return false;
                if (ReferenceEquals(this, obj)) return true;
                if (obj.GetType() != GetType()) return false;
                return Equals((AssetBundleModel) obj);
            }

            public override int GetHashCode()
            {
                return name.GetHashCode();
            }

            public override string ToString()
            {
                return name + ":" + Id;
            }
        }
    }
}
*/