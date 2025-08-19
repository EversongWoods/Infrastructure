/*
<copyright file="BGStartUp.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [InitializeOnLoad]
    public partial class BGStartUp
    {
        private const int IconSize = 20;

        //reusable lists to get rid of GC
        private static readonly List<BGEntityGo> Entities = new List<BGEntityGo>();
        private static readonly List<BGDataBinderGoA> Binders = new List<BGDataBinderGoA>();

        private static GUIStyle styleEntityGo;
        private static GUIStyle styleEntityGoSelected;
        private static GUIStyle styleEntityGoError;
        private static GUIStyle styleEntityGoErrorSelected;
        private static GUIStyle styleBinder;

        private static GUIStyle styleBinderSelected;
        // private static bool exiting;

        static BGStartUp()
        {
            EditorApplication.hierarchyWindowItemOnGUI -= ShowIcon;
            EditorApplication.hierarchyWindowItemOnGUI += ShowIcon;
            // EditorApplication.playmodeStateChanged += PlaymodeStateChanged;
            EditorApplication.playModeStateChanged -= PlaymodeStateChanged;
            EditorApplication.playModeStateChanged += PlaymodeStateChanged;

            BGRepoCustomLocation.LoadDatabaseFromCustomLocation();
        }

        //================================================================================================
        //                                              playmode
        //================================================================================================
        private static void PlaymodeStateChanged(PlayModeStateChange state)
        {
            switch (state)
            {
                case PlayModeStateChange.EnteredEditMode:
                    //play mode is just stopped
                    ResetRepo();
                    BGRepoCustomLocation.LoadDatabaseFromCustomLocation();
                    BGRepoWindow.EnteredEditMode();
                    break;
                case PlayModeStateChange.ExitingEditMode:
                    //play mode is about to be started
                    BGRepoWindow.ExitingEditMode();
                    ResetRepo();
                    BGRepoCustomLocation.ClearDatabaseFromCustomLocation();
                    break;
                case PlayModeStateChange.EnteredPlayMode:
                    //play mode is just started
                    BGRepoWindow.EnteredPlayMode();
                    break;
                case PlayModeStateChange.ExitingPlayMode:
                    //play mode is about to be stopped
                    BGRepoWindow.ExitingPlayMode();
                    break;
            }
        }

        /*
         //this is for old 5.6/2017 version
         private static void PlaymodeStateChanged()
        {
            var isPlayingOrWillChangePlaymode = EditorApplication.isPlayingOrWillChangePlaymode;
            var isPlaying = EditorApplication.isPlaying;

            
            if (!isPlayingOrWillChangePlaymode)
            {
                if(isPlaying) exiting = true; //play mode is about to be stopped
                else if (exiting)
                {
                    //play mode is just stopped
                    exiting = false;
//                BGAddonLiveUpdate.SkipNextLoading = true;
                    ResetRepo();
                    
                    BGRepoCustomLocation.LoadDatabaseFromCustomLocation();

                    if (BGRepoWindow.Active) BGRepoWindow.Instance.PlaymodeExit();
                }
            }
            else if (!isPlaying)
            {
                //play mode is about to be started
                ResetRepo();
                if (BGRepoWindow.Active) BGRepoWindow.Instance.PlaymodeStart();
                BGRepoCustomLocation.ClearDatabaseFromCustomLocation();
            }
        }*/

        private static void ResetRepo()
        {
            //we need to clear the repo to mark all metas/fields as deleted (obsolete)
            if (BGRepo.Ok)
            {
                BGRepo.DefaultRepoResetEventsOnLoad = true;
                BGRepo.I.Clear();
            }
            BGRepo.DefaultRepoLoaded = false;
            BGRepo.DefaultRepoErrorOnLoad = "Not loaded";
            BGAddonLiveUpdate.Reset();
        }

        //================================================================================================
        //                                              Icons
        //================================================================================================

        private static void ShowIcon(int instanceId, Rect selectionRect)
        {
            if (!BGRepo.Ok || !BGRepo.DefaultRepoLoaded) return;

            var go = EditorUtility.InstanceIDToObject(instanceId) as GameObject;

            if (go == null) return;

            BGAddonLiveUpdate.SuppressLoading = true;
            Entities.Clear();
            go.GetComponents(Entities);
            if (Entities.Count > 0)
            {
                InitStyles();

                var selected = Selection.Contains(instanceId);

                var lazyLoadAddon = BGRepo.I.Addons.Get<BGAddonLazyLoad>();
                var checkForError = true;
                if (lazyLoadAddon != null) checkForError = !lazyLoadAddon.DisconnectEntity || BGRepo.I.LazyLoaded;

                var hasError = false;
                if (checkForError)
                    //do not convert to LINQ
                    for (var i = 0; i < Entities.Count; i++)
                    {
                        if (Entities[i].Entity != null) continue;
                        hasError = true;
                        break;
                    }

                Entities.Clear();

                var style = selected
                    //selected
                    ? hasError
                        ? styleEntityGoErrorSelected
                        : styleEntityGoSelected
                    // Not selected
                    : hasError
                        ? styleEntityGoError
                        : styleEntityGo;

                GUI.Label(new Rect(selectionRect) { x = selectionRect.xMax - IconSize, width = IconSize }, "E", style);
            }
            else
            {
                Binders.Clear();
                go.GetComponents(Binders);
                if (Binders.Count > 0)
                {
                    InitStyles();

                    var selected = Selection.Contains(instanceId);

                    //check for errors is too expensive
/*
                    var checkForError = true;
                    var lazyLoadAddon = BGRepo.I.Addons.Get<BGAddonLazyLoad>();
                    if (lazyLoadAddon != null)
                    {
                        checkForError = !lazyLoadAddon.DisconnectEntity || BGRepo.I.LazyLoaded;
                    }
                    var hasError = false;
                    if (checkForError) hasError = Binders.Any(entity => entity.Error != null);
*/

                    Binders.Clear();

                    var style = selected
                        //selected
                        ? styleBinderSelected
                        // Not selected
                        : styleBinder;

                    GUI.Label(new Rect(selectionRect) { x = selectionRect.xMax - IconSize, width = IconSize }, "B", style);
                }
            }

            BGAddonLiveUpdate.SuppressLoading = false;
        }

        private static void InitStyles()
        {
            BGEditorUtility.Assign(ref styleEntityGo, () => new GUIStyle
            {
                fontStyle = FontStyle.Bold,
                fontSize = 17,
                normal =
                {
                    textColor = new Color32(0, 128, 128, 255)
                }
            });
            BGEditorUtility.Assign(ref styleEntityGoSelected, () => new GUIStyle
            {
                fontStyle = FontStyle.Bold,
                fontSize = 17,
                normal =
                {
                    textColor = new Color32(213, 255, 246, 255)
                }
            });
            BGEditorUtility.Assign(ref styleEntityGoError, () => new GUIStyle
            {
                fontStyle = FontStyle.Bold,
                fontSize = 17,
                normal =
                {
                    textColor = new Color32(255, 42, 42, 255)
                }
            });
            BGEditorUtility.Assign(ref styleEntityGoErrorSelected, () => new GUIStyle
            {
                fontStyle = FontStyle.Bold,
                fontSize = 17,
                normal =
                {
                    textColor = new Color32(255, 128, 128, 255)
                }
            });
            BGEditorUtility.Assign(ref styleBinder, () => new GUIStyle
            {
                fontStyle = FontStyle.Bold,
                fontSize = 17,
                normal =
                {
                    textColor = new Color32(0, 128, 128, 255)
                }
            });
            BGEditorUtility.Assign(ref styleBinderSelected, () => new GUIStyle
            {
                fontStyle = FontStyle.Bold,
                fontSize = 17,
                normal =
                {
                    textColor = new Color32(213, 255, 246, 255)
                }
            });
        }
    }
}