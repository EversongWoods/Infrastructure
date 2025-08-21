/*
<copyright file="BGRepoSaver.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGRepoSaver : BGSaverA
    {
        //this window can be null
        private readonly BGRepoWindow window;

        public BGRepoSaver(BGRepoWindow window, Action refresh) : base(refresh) => this.window = window;

        protected override float Delay => BGEditorPrefs.RepoAutosaveDelay;

        public override bool Autosave => BGEditorPrefs.RepoAutosave;

        public void Attach()
        {
            BGRepo.DefaultEvents.On = true;
            BGRepo.DefaultEvents.OnAnyChange += SaveRequestAction;
        }

        public void Detach()
        {
            BGRepo.DefaultEvents.OnAnyChange -= SaveRequestAction;
            if (SaveInProgress) ForceSave();
        }

        private void SaveRequestAction(object sender, EventArgs e)
        {
            //ignore loading events (except addons onload)
            if (BGRepo.IsLoading) return;
            SaveRequest();
        }


        public override void Save()
        {
            SaveRepo(this);
            base.Save();
        }

        public static void SaveAndMarkAsSaved()
        {
            SaveRepo();
            //if BGDatabase window is opened- mark database as saved
            if (BGRepoWindow.Active) BGRepoWindow.Instance.MarkRepoSaved();
        }

        public static void SaveRepo(BGRepoSaver saver = null)
        {
            if (!BGRepo.Ok) return;

            //double check for partition addon
            if (EditorApplication.isPlaying)
            {
                //partition addon
                var partitionAddon = BGRepo.I.Addons.Get<BGAddonPartition>();
                if (partitionAddon?.Enabled == true)
                    throw new Exception("Saving runtime changes with partitions addon enabled is not supported because it may lead to unexpected results. " +
                                        "You may disable partition addon temporarily in addon's settings after exiting play mode");
                //minify addon
                var minifyAddon = BGRepo.I.Addons.Get<BGAddonMinify>();
                BGEditorUtility.ExitIf(minifyAddon != null && !minifyAddon.DisableTemporarily && minifyAddon.EmulateBuild,
                    "Saving runtime changes with minify addon enabled and 'Emulate build runtime in play mode' parameter on is not supported because it may lead to unexpected results" +
                    "You can disable minify addon temporarily or turn off 'Emulate build runtime in play mode' parameter in addon's settings after exiting play mode");

            }

            if (saver != null)
            {
                if (saver.window?.Overlay != null) saver.window.Overlay.State = BGWindowOverlay.WindowState.Saving;
                var changed = saver.Changed;
                //invoke delayed is required to show "Save" overlay
                BGEditorUtility.InvokeDelayed(2, () =>
                {
                    if (saver.window?.Overlay != null) saver.window.Overlay.State = BGWindowOverlay.WindowState.None;
                    try
                    {
                        SaveInternal();
                    }
                    catch
                    {
                        saver.Changed = changed;
                        throw;
                    }
                    finally
                    {
                        if (saver.window != null) saver.window.Repaint();
                    }
                }, null);
            }
            else SaveInternal();
        }

        private static void SaveInternal()
        {
            try
            {
                // save database
                var databaseAssetPath = DatabaseAssetPath;

                if (databaseAssetPath == null)
                {
                    Debug.LogWarning("Can not save database because database location is not known!");
                    return;
                }

                if (BGDeltaManager.Ok)
                    //delta mode
                    BGDeltaManager.OnSave(databaseAssetPath);
                else
                {
                    //common mode
                    BGBackups.BackUpIfNeeded(databaseAssetPath);

                    //fill data
                    var context = GetSavingContext(databaseAssetPath);

                    //commit
                    context.Commit();

                    BGRepo.SetDefaultRepoContentModel(null);
                    // if (BGRepo.DefaultRepoCustomLoaderModel != null) BGRepo.DefaultRepoCustomLoaderModel.MainDatabaseResource.Content = result;

                    //inject SO
                    if (BGSettingsEditor.Ok && BGSettingsEditor.Model.InjectScriptableObjects) BGPaneDataBinding.BindSO();
                }
            }
            catch (Exception e)
            {
                EditorUtility.DisplayDialog("Can not save database!", "Can not save database: " + e.Message, "Ok");
                throw;
            }
        }

        public static BGRepoSavingContext GetSavingContext(string databaseAssetPath)
        {
            if (string.IsNullOrEmpty(databaseAssetPath)) throw new Exception("Can not save database because the database path is null!");

            //get addon managers
            var repoAddons = BGRepo.I.Addons.Addons;
            var addonManagers = new BGAddonManagerA[repoAddons.Count];
            for (var i = 0; i < addonManagers.Length; i++) addonManagers[i] = BGAddonManagerA.GetManager(repoAddons[i].GetType());

            //onBeforeSave addons
            for (var i = 0; i < addonManagers.Length; i++) addonManagers[i].OnBeforeSave();

            //context
            var context = new BGRepoSavingContext();

            //partitioning
            var addonPartitioning = BGRepo.I.Addons.Get<BGAddonPartition>();

            if (addonPartitioning == null || !addonPartitioning.Enabled)
            {
                var result = BGRepo.I.Save();
                context.Add(new BGRepoSavingContext.SavingResource(databaseAssetPath, result));
            }
            else BGAddonManagerPartition.SaveRepo(addonPartitioning, databaseAssetPath, context);

            //onsave addons
            for (var i = 0; i < addonManagers.Length; i++) addonManagers[i].Save(context);
            return context;
        }

        public static string DatabaseAssetPath
        {
            get
            {
                var databaseAssetPath = BGRepoCustomLocation.CustomDatabasePath;

                if (databaseAssetPath == null)
                {
                    if (BGRepo.DefaultRepoAssetId != 0) databaseAssetPath = AssetDatabase.GetAssetPath(BGRepo.DefaultRepoAssetId);
                    if (databaseAssetPath == null && !string.IsNullOrEmpty(BGRepo.DefaultRepoAssetPath))
                    {
                        //this is the slowest method!!
                        var databaseAsset = Resources.Load<TextAsset>(BGRepo.DefaultRepoAssetPath);
                        if (databaseAsset != null) databaseAssetPath = AssetDatabase.GetAssetPath(databaseAsset);

                        if (databaseAssetPath == null)
                        {
                            databaseAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(BGRepo.DefaultRepoAssetPath);
                            if (databaseAsset != null) databaseAssetPath = AssetDatabase.GetAssetPath(databaseAsset);
                        }
                    }
                }

                return databaseAssetPath;
            }
        }

        public new void MarkSaved() => base.MarkSaved();
    }
}