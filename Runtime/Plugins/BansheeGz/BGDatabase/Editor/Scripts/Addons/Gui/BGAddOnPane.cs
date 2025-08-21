/*
<copyright file="BGAddOnPane.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGAddonPane<T> : BGVerticalPane where T : BGAddon
    {
        protected bool enabled;

        protected Type AddonType => typeof(T);

        protected abstract string Description { get; }
        protected virtual bool IsDisabled => false;

        protected abstract string HelpUrl { get; }

        private BGRepo mainRepo;
        protected BGRepo Repo => mainRepo ?? (mainRepo = BGRepo.I);
        //================================================================================================
        //                                              Constructor
        //================================================================================================

        protected BGAddonPane()
        {
            UseScrollView = true;

            Add(new DefaultView(() =>
            {
                var repo = Repo;
                enabled = repo.Addons.Has(AddonType);

                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.HelpBox(Description, MessageType.Info);
                    var help = HelpUrl;
                    if (help != null && BGEditorUtility.Button(new GUIContent("Help", "Open add-on docs in your browser "), 100)) 
                        Application.OpenURL(help);
                });


                if (IsDisabled) return;

                BGEditorUtility.Toggle("Enabled", enabled, b =>
                {
                    if (b)
                    {
                        var addon = default(T);
                        try
                        {
                            addon = BGUtil.Create<T>(AddonType, false);
                            addon.OnBeforeAdd(repo);
                        }
                        catch (Exception e)
                        {
                            if (e is ExitGUIException) throw;
                            BGEditorUtility.Exit("Addon can not be enabled. Reason: $", e.Message);
                        }

                        repo.Addons.Add(addon);
                    }
                    else
                    {
                        try
                        {
                            AddonCanBeDeleted();
                        }
                        catch (Exception e)
                        {
                            if (e is ExitGUIException) throw;
                            BGEditorUtility.Exit("Addon can not be disabled. Reason: $", e.Message);
                        }

                        if (!Disable()) return;

                        repo.Addons.Remove<T>();
                    }

                    enabled = b;
                    GUIUtility.ExitGUI();
                });

                if (enabled) GuiEnabled(repo.Addons.Get<T>());
            }));
        }

        //================================================================================================
        //                                              Enable
        //================================================================================================

        protected virtual void AddonCanBeAdded(T addon)
        {
        }

        //================================================================================================
        //                                              Disable
        //================================================================================================

        protected virtual void AddonCanBeDeleted()
        {
            var addonType = AddonType;

            //check if other addons depends on this
            foreach (var addon in Repo.Addons.Addons)
            {
                if (addon.GetType() == addonType) continue;
                var requiredAddons = addon.GetRequiredAddons();

                BGEditorUtility.Throw(requiredAddons != null && requiredAddons.Contains(addonType), "Addon $ depends on this addon. Remove it first.", addon.Name);
            }
        }

        protected virtual bool Disable()
        {
            return true;
        }

        //================================================================================================
        //                                              Addon Gui
        //================================================================================================

        protected virtual void GuiEnabled(T addon)
        {
        }
    }
}