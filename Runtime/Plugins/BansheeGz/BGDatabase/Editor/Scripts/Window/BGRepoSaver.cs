/*
<copyright file="BGRepoSaver.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGRepoSaver : BGSaverA
    {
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

        public static void SaveRepo(BGRepoSaver saver = null)
        {
            if (!BGRepo.Ok) return;

            //double check for partition addon
            if (EditorApplication.isPlaying)
            {
                //partition addon
                var partitionAddon = BGRepo.I.Addons.Get<BGAddonPartition>();
                if (partitionAddon != null && partitionAddon.Enabled)
                    throw new Exception("Saving runtime changes with partitions addon enabled is not supported, cause it may lead to unexpected results");
            }

            if (saver != null)
            {
                saver.window.Operation = BGRepoWindow.RequestedOperation.Save;
                var changed = saver.Changed;
                //invoke delayed is required to show "Save" overlay
                BGEditorUtility.InvokeDelayed(2, () =>
                {
                    saver.window.Operation = BGRepoWindow.RequestedOperation.None;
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
                        saver.window.Repaint();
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
                    Debug.LogWarning("Can not save database, cause database location is not known!");
                    return;
                }

                if (BGDeltaManager.Ok)
                    //delta mode
                    BGDeltaManager.OnSave(databaseAssetPath);
                else
                {
                    var repoAddons = BGRepo.I.Addons.Addons;
                    var addonManagers = new BGAddonManagerA[repoAddons.Count];
                    for (var i = 0; i < addonManagers.Length; i++) addonManagers[i] = BGAddonManagerA.GetManager(repoAddons[i].GetType());

                    //onBeforeSave addons
                    for (var i = 0; i < addonManagers.Length; i++) addonManagers[i].OnBeforeSave();

                    //common mode
                    BGBackups.BackUpIfNeeded(databaseAssetPath);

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