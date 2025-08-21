using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGAddonMinifyWorker : IPreprocessBuildWithReport
    {
        public static string TempFolder => Path.Combine(Application.temporaryCachePath, "BGDatabaseMinifyAddonBackup");

        private BGRepoSavingContext context;
        public int callbackOrder => 999;

        //----------------------- Pre build
        public void OnPreprocessBuild(BuildReport report)
        {
            context = null;
            if (!BGRepo.DefaultRepoLoaded) BGRepo.Load();
            if (!BGRepo.Ok) Debug.Log("Warning! Can not run minifier addon because the database can not be loaded!");
            else
            {
                var addon = BGRepo.I.Addons.Get<BGAddonMinify>();
                if (addon == null || addon.DisableTemporarily) return;

                //to avoid errors
                if (BGRepoWindow.Active) BGRepoWindow.Instance.Overlay.State = BGWindowOverlay.WindowState.BuildingPlayer;

                //for restoring
                context = BGRepoSaver.GetSavingContext(BGRepoSaver.DatabaseAssetPath);
                var tempFolder = TempFolder;
                if (!Directory.Exists(tempFolder)) Directory.CreateDirectory(tempFolder);
                var backupContext = context.Clone(tempFolder);
                backupContext.FileExport = true;
                backupContext.Commit();
                EditorApplication.update += WaitForBuildCompletion;

                addon.Minify();
                BGRepoSaver.SaveAndMarkAsSaved();
            }
        }

        //----------------------- Post build
        //We need this since IPostprocessBuildWithReport is not fired if the build fails, see: https://discussions.unity.com/t/791031
        private void WaitForBuildCompletion()
        {
            if (BuildPipeline.isBuildingPlayer) return;
            EditorApplication.update -= WaitForBuildCompletion;
            if (!BGRepo.Ok) Debug.Log("ERROR: unexpected error: can not restore database, because database is not loaded!");
            else
            {
                if (BGRepoWindow.Active) BGRepoWindow.Instance.Overlay.State = BGWindowOverlay.WindowState.None;
                context.Commit();
                BGRepo.Load();
                context = null;
            }
        }
    }
}