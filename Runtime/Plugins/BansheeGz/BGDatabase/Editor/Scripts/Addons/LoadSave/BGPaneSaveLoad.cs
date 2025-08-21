/*
<copyright file="BGPaneSaveLoad.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneSaveLoad : BGAddonPane<BGAddonSaveLoad>
    {
        protected override string Description => "Addon adds support for saving and loading some Repo data at playmode";

        protected override string HelpUrl => "http://www.Origine.com/BGDatabase/Addons/SaveLoad/";


        private SettingsTabbedView tabbedView;

        public BGPaneSaveLoad()
        {
            UseScrollView = false;
        }
        //================================================================================================
        //                                              Enable
        //================================================================================================

        //================================================================================================
        //                                              Disable
        //================================================================================================
        protected override bool Disable()
        {
            tabbedView?.Dispose();
            tabbedView = null;
            return true;
        }

        //================================================================================================
        //                                              Gui
        //================================================================================================

        protected override void GuiEnabled(BGAddonSaveLoad addon)
        {
            tabbedView = tabbedView ?? new SettingsTabbedView(addon);
            tabbedView.Gui();
        }

        //================================================================================================
        //                                              Helper classes
        //================================================================================================
        private class SettingsTabbedView
        {
            private readonly BGTabbedViewCompact tabbedView;
            private readonly BGAddonSaveLoad addon;

            public SettingsTabbedView(BGAddonSaveLoad addon)
            {
                this.addon = addon;
                var optionsList = new List<string> { "Default" };
                var settingsList = new List<BGView> { new SettingsPane(addon, addon.MergeSettings) };
                foreach (var pair in addon.Name2Setting)
                {
                    optionsList.Add(pair.Key);
                    settingsList.Add(new SettingsPane(addon, pair.Value, pair.Key, OnNameChange, OnDelete));
                }

                tabbedView = new BGTabbedViewCompact(optionsList.ToArray(), settingsList.ToArray())
                {
                    ExpandHeight = true
                };
                tabbedView.OnAfterToolbarDraw = AfterToolBarDraw;
            }

            private void OnDelete(string name)
            {
                var index = Array.FindIndex(tabbedView.Options, content => content.text == name);
                tabbedView.Remove(index);
                tabbedView.SelectedTab = index - 1;
            }

            private void OnNameChange(string oldName, string newName)
            {
                var index = Array.FindIndex(tabbedView.Options, content => content.text == oldName);
                tabbedView.Options[index] = new GUIContent(newName);
            }

            private void AfterToolBarDraw()
            {
                var lastRect = GUILayoutUtility.GetLastRect();
                if (GUI.Button(new Rect(lastRect.x + 1, lastRect.y, 19, 19), "", new GUIStyle(BGStyle.ButtonAdd)
                {
                    fixedWidth = 19,
                    fixedHeight = 19
                }))
                {
                    var newName = GenerateNewName();
                    var newSettings = new BGMergeSettingsEntity();
                    addon.Name2Setting.Add(newName, newSettings);
                    tabbedView.Add(newName, new SettingsPane(addon, newSettings, newName, OnNameChange, OnDelete));
                    tabbedView.SelectedTab = tabbedView.Count - 1;
                    addon.FireChange();
                }
            }

            private string GenerateNewName()
            {
                const int maxAttempts = 50;

                var count = -1;
                while (++count < maxAttempts)
                {
                    var newName = "NewSettings" + count;
                    if (!addon.Name2Setting.ContainsKey(newName)) return newName;
                }

                BGEditorUtility.Exit("Can not generate a new name after 50 attempts");
                return null;
            }

            public void Gui() => tabbedView.Gui();

            public void Dispose()
            {
                foreach (var view in tabbedView.Views) ((SettingsPane)view).Dispose();
            }
        }

        private class SettingsPane : BGView
        {
            private readonly BGMergeSettingsEntity settings;
            private BGMergeSettingsEntityEditor mergeSettingsEditor;
            private readonly BGAddonSaveLoad addon;

            private string name;

            public readonly Action<string, string> OnNameChange;
            public readonly Action<string> OnDelete;

            public bool IsDefault => addon.MergeSettings == settings;

            public SettingsPane(BGAddonSaveLoad addon, BGMergeSettingsEntity settings)
            {
                this.addon = addon;
                this.settings = settings;
            }

            public SettingsPane(BGAddonSaveLoad addon, BGMergeSettingsEntity settings, string name, Action<string, string> onNameChange, Action<string> onDelete) : this(addon, settings)
            {
                this.name = name;
                this.OnNameChange = onNameChange;
                this.OnDelete = onDelete;
                settings.ForEachSetting(s => s.OnChange += SettingsChanged);
            }

            private void SettingsChanged() => addon.FireChange();

            public override void Dispose() => settings.ForEachSetting(s => s.OnChange -= SettingsChanged);

            public override void Gui()
            {
                if (mergeSettingsEditor == null) mergeSettingsEditor = new BGMergeSettingsEntityEditor(settings)
                {
                    CheckSaveLoadAddonVersionController = true,
                    HideHeader = true,
                    TypesTree =
                    {
                        HeightProvider = () => BGRepoWindow.Instance.SplitPaneHeight - BGEditorUtility.MinRowHeight * 5,
                        UseScrollView = true
                    }
                };
                if (!IsDefault)
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.DelayedTextField("Config name", name, s =>
                        {
                            s = s?.Trim();
                            BGEditorUtility.ExitIf(string.IsNullOrEmpty(s), "The config name should not be empty!");
                            BGEditorUtility.ExitIf(s == BGAddonSaveLoad.DefaultSettingsName, "The 'Default' name is reserved for main settings, use another name!");
                            BGEditorUtility.ExitIf(addon.Name2Setting.ContainsKey(s), "The config with name $ already exists!", s);
                            BGEditorUtility.ExitIf(!addon.Name2Setting.TryGetValue(name, out var targetSettings) || targetSettings == null, "Unexpected error- can not get setting by name $!", name);
                            OnNameChange?.Invoke(name, s);
                            addon.Name2Setting.Remove(name);
                            addon.Name2Setting[s] = targetSettings;
                            name = s;
                            addon.FireChange();
                        });
                        if (GUILayout.Button("Delete config", BGStyle.Button, GUILayout.Width(130)))
                        {
                            OnDelete?.Invoke(name);
                            addon.Name2Setting.Remove(name);
                            addon.FireChange();
                        }
                    });
                }

                mergeSettingsEditor.Gui();
            }
        }
    }
}