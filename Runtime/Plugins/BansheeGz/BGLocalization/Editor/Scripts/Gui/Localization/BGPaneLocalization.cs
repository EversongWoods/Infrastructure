/*
<copyright file="BGPaneLocalization.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneLocalization : BGAddonPane<BGAddonLocalization>
    {
        protected override string Description => "Addon adds support for localizable data";

        protected override string HelpUrl => "http://www.Origine.com/BGLocalization/";
        //================================================================================================
        //                                              Enable
        //================================================================================================


        //================================================================================================
        //                                              Disable
        //================================================================================================
        protected override bool Disable()
        {
            if (!BGEditorUtility.Confirm("Disabling this addon will remove ALL localization related data!! Are you sure???")) return false;

            return true;
        }

        //================================================================================================
        //                                              Gui
        //================================================================================================

        protected override void GuiEnabled(BGAddonLocalization addon)
        {
            BGEditorUtility.HelpBox("You can manage your locales at Database->Localization", MessageType.Info);


            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("If you use data binders and target Mobile OS (Android/IOS), please read ");
                var buttonClicked = BGEditorUtility.Button(new GUIContent("this", "Open help page in your browser"), 80);
                GUILayout.FlexibleSpace();
                if (buttonClicked) Application.OpenURL("www.Origine.com/BGDatabase/DataBinding/index.html#codeStripping");
            });
/*
            BGEditorUtility.Vertical(() =>
            {
                if (addon == null || addon.LocaleCount == 0)
                {
                    EditorGUILayout.LabelField("Press plus icon to add locale.");
                }
                else
                {
                    var locale = addon.CurrentLocale;

                    EditorGUILayout.SelectableLabel("Current locale is: " + (string.IsNullOrEmpty(locale) ? "not defined" : locale));
                }
            });

            BGEditorUtility.Horizontal(BGStyle.Get(BGStyle.Name.Pane), () => { BGEditorUtility.Vertical(() => list.Gui()); }, GUILayout.Width(280), GUILayout.Height(400));
*/
        }

/*

        private class LocaleList : BGListView<BGObjectSerializable>
        {
            private string newLocaleName;

            public LocaleList(BGRepo repo, BGObjectSerializable current) : base("Locales", null, current)
            {
                Provider = () =>
                {
                    var localization = repo.Addons.Get<BGAddonLocalization>();
                    return localization == null ? null : localization.Locales;
                };

                OnSelect = locale =>
                {
                    if (locale == null) return;
                    var localization = repo.Addons.Get<BGAddonLocalization>();
                    localization.CurrentLocale = locale.Name;
                    GUIUtility.ExitGUI();
                };

                OnAdd = () =>
                {
                    BGPopup.Popup(400, 100, popup =>
                    {
                        newLocaleName = EditorGUILayout.TextField("Name", newLocaleName);
                        if (!GUILayout.Button("Add")) return;

                        if (BGEditorUtility.ShowError(string.IsNullOrEmpty(newLocaleName), "Name can not be null")) return;

                        var localization = repo.Addons.Get<BGAddonLocalization>();

                        if (BGEditorUtility.ShowError(localization.Find(newLocaleName) != null, BGUtil.Format("Locale with name $ already exists", newLocaleName))) return;

                        localization.Add(newLocaleName);
                        BGMetaLocalization.ForEachMeta(repo, meta => new BGLocaleField(meta, newLocaleName) {System = true});

                        var localizationFilePath = BGAddonLocalization.GetLocalizationFilePath(newLocaleName);
                        var databaseAsset = Resources.Load<TextAsset>(localizationFilePath);
                        if (databaseAsset == null)
                        {
                            var path = AssetDatabase.GetAssetPath(BGRepo.DefaultRepoAssetId);
                            var absolutePath = BGEditorUtility.CombinePath(path, localizationFilePath, ".bytes");
//                            Debug.Log(absolutePath);
                            using (File.Create(absolutePath))
                            {
                            }

                            AssetDatabase.Refresh();
                        }

                        popup.Close();
                    });
                };
                OnDelete = locale =>
                {
                    if (!BGEditorUtility.Confirm("Are you sure you want to delete locale? All existing data will be lost!")) return;
                    var localization = repo.Addons.Get<BGAddonLocalization>();
                    localization.Delete(locale.Name);
                    BGMetaLocalization.ForEachMeta(repo, meta =>
                    {
                        var field = meta.GetField(locale.Name);
                        field.System = false;
                        field.Delete();
                    });
                };
            }
        }
*/
    }
}