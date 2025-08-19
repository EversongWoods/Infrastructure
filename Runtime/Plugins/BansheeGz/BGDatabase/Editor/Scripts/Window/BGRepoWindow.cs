/*
<copyright file="BGRepoWindow.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

using UnityEditor;

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGRepoWindow : EditorWindow, ISerializationCallbackReceiver
    {
        public enum RequestedOperation
        {
            None,
            Load,
            Save
        }

        private enum WindowState
        {
            None,
            EnteringPlayMode,
            EnteringEditMode,
        }

        [NonSerialized] private RequestedOperation operation = RequestedOperation.None;

        public RequestedOperation Operation
        {
            get => operation;
            set => operation = value;
        }

        public static BGRepoWindow Instance => GetWindow<BGRepoWindow>(null, false);

        private static bool active;

        public static bool Active => active;

        public bool RepoChanged => repoSaver.Changed;

        public bool SettingsChanged => settingsSaver.Changed;

        private static GUIContent TitleContent => new GUIContent("BGDatabase", BGBinaryResourcesDark.BGWindowIconDark.Texture);


        private static GUIStyle savedStyle;

        private static GUIStyle SavedStyle
        {
            get
            {
                if (savedStyle != null) return savedStyle;
                savedStyle = new GUIStyle
                {
                    stretchWidth = true,
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = 11,
                    normal = { textColor = BGStyle.GuiSkin == BGGuiSkin.Light ? new Color(0.38f, 0.38f, 0.38f) : new Color(0.68f, 0.68f, 0.68f) }
                };
                return savedStyle;
            }
        }

        private BGTabbedView tabbedView;
        [NonSerialized] private bool databaseListenersAttached;
        [NonSerialized] private bool settingsListenersAttached;
        private BGSettingsSaver settingsSaver;
        private BGRepoSaver repoSaver;
        private BGButtonEffect buttonEffect;

        //window state
        [SerializeField] private BGRepoGuiState state = new BGRepoGuiState();

        private bool restoreStateRequest;
        //        private bool checkLiveUpdatePlugin;

        public BGTabbedView TabbedView => tabbedView;

        private static Texture2D overlayTexture;

        private static Texture2D OverlayTexture => BGEditorUtility.Texture1X1(ref overlayTexture, () => new Color(0, 0, 0, .5f));

        /*
        private PropertyInfo hasFocusProperty;
        public bool HasFocus
        {
            get
            {
                if (!UnityEditorInternal.InternalEditorUtility.isApplicationActive) return false;
                if (hasFocusProperty == null) hasFocusProperty = BGPrivate.GetProperty(this, "hasFocus");
                var hasFocus = false;
                if (hasFocusProperty != null) hasFocus = (bool) hasFocusProperty.GetValue(this, null);
                if (!hasFocus) return false;
                return Active && focusedWindow == Instance;
            }
        }
        */
        public static bool HasFocus => focusedWindow == Instance;

        //show semi-transparent overlay
        public bool Attenuate { get; set; }
        private static Texture2D attenuateTexture;

        private static Texture2D AttenuateTexture => BGEditorUtility.Texture1X1(ref attenuateTexture, () => BGEditorPrefs.GuiSkin == (int)BGGuiSkin.Dark ? new Color(1, 1, 1, .3f) : new Color(0, 0, 0, .3f));
        //================================================================================================
        //                                              Serialization
        //================================================================================================

        public void OnBeforeSerialize()
        {
            //BGRepo.Ok==false at this point (BGStartUp.ResetRepo)
            if ( /*!BGRepo.Ok || !BGSettingsEditor.Ok || */tabbedView == null) return;

            try
            {
                state.ActiveTab = tabbedView.SelectedTab;
                foreach (var view in tabbedView.Views)
                {
                    if (!(view is BGRepoGuiState.Statable withState)) continue;
                    withState.To(state);
                }
            }
            catch
            {
                //ignore
            }
        }

        public void OnAfterDeserialize()
        {
        }

        private void RestoreState()
        {
            if (!BGRepo.Ok || !BGSettingsEditor.Ok) return;
            tabbedView.SelectedTab = state.ActiveTab;
            foreach (var view in tabbedView.Views)
            {
                if (!(view is BGRepoGuiState.Statable withState)) continue;
                try
                {
                    withState.From(state);
                }
                catch (ExitGUIException)
                {
                    //ignored
                }
            }
        }

        //================================================================================================
        //                                              Unity Callbacks
        //================================================================================================

        private void OnLostFocus() => Repaint();

        private void OnEnable()
        {
            BGPluginsManager.RemoteUpdate();
            Init();
        }

        private void Init()
        {
            active = true;

            if (!BGEditorPrefs.HasGuiSkin) BGEditorPrefs.GuiSkin = (int)(EditorGUIUtility.isProSkin ? BGGuiSkin.Dark : BGGuiSkin.Light);
            BGStyle.Init();
            InitStyles();

            BGUtil.IsAboutToStartInEditor = !EditorApplication.isPlaying && EditorApplication.isPlayingOrWillChangePlaymode;

            titleContent = TitleContent;

            settingsSaver = new BGSettingsSaver(Repaint);
            repoSaver = new BGRepoSaver(this, Repaint);

            wantsMouseMove = true;

            tabbedView?.Dispose();
            tabbedView = new BGTabbedView(new[] { "Database", "Configuration", "Scene Explorer", "Merge Tool", "Export/Import", "Plugins", "Addons", "Settings" },
                new BGView[]
                {
                    new BGSplitPaneDatabase(),
                    new BGSplitPaneMeta(),
                    new BGSplitPaneSceneExplorer(),
                    new BGMergePane(),
                    new BGSplitPaneSync(),
                    new BGSplitPanePlugins(),
                    new BGSplitPaneAddon(),
                    new BGSplitPaneSettings()
                });

            minSize = new Vector2(400, 200);

            restoreStateRequest = true;
            AttachListeners();

            BGUtil.IsAboutToStartInEditor = false;

            // AddAssemblyListeners();
        }

        /*
        private void AddAssemblyListeners()
        {
            RemoveAssemblyListeners();
            AssemblyReloadEvents.beforeAssemblyReload += OnBeforeAssemblyReload;
            AssemblyReloadEvents.afterAssemblyReload += OnAfterAssemblyReload;
        }

        private void RemoveAssemblyListeners()
        {
            AssemblyReloadEvents.beforeAssemblyReload -= OnBeforeAssemblyReload;
            AssemblyReloadEvents.afterAssemblyReload -= OnAfterAssemblyReload;
        }
        private void OnBeforeAssemblyReload() => playmodeState = WindowState.AssemblyReloading;

        private void OnAfterAssemblyReload() => playmodeState = WindowState.None;
        */


        private void OnGUI()
        {
            //to prevent double  database loading
            switch (playmodeState)
            {
                case WindowState.EnteringPlayMode:
                    ShowOverlay("Entering playmode...");
                    return;
                case WindowState.EnteringEditMode:
                    ShowOverlay("Exiting playmode...");
                    return;
                    // case WindowState.AssemblyReloading:
                    // ShowOverlay("Domain reloading...");
                    // return;
            }

            if (string.Equals(BGRepo.DefaultRepoErrorOnLoad, "Not loaded")) BGRepo.Load();

            if (restoreStateRequest)
            {
                restoreStateRequest = false;
                var repo = BGRepo.I;
                var settings = BGSettingsEditor.Model;
                BGDeltaManager.OnEnable();
                RestoreState();
            }

            if (titleContent == null || titleContent.image == null) titleContent = TitleContent;

            var ok = BGRepo.Ok;

            if (!ok && BGUtil.NoDatabaseFoundError.Equals(BGRepo.DefaultRepoErrorOnLoad)) BGLandingPage.Gui();
            /*
            else if (!BGSettingsEditor.Ok && string.Equals(BGSettingsEditor.ErrorOnLoad, BGSettingsEditor.NotLoaded))
            {
            }
*/
            else Gui(ok);

            if (Attenuate && BGEditorUtility.EventIsRepaint) GUI.DrawTextureWithTexCoords(new Rect(Vector2.zero, position.size), AttenuateTexture, new Rect(0, 0, 1, 1));
        }

        private void Gui(bool ok)
        {
            if (tabbedView == null) Init();
            if (!databaseListenersAttached && ok) AttachListeners();

            try
            {
                BGEditorUtility.UniformStyle(() =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        //load
                        if (BGEditorUtility.Button("Reload", 52)) BGEditorUtility.Confirm("Reloading will erase all the changes. Are you sure?", Reload);

                        //validation
                        if (ok) BGValidation.ControlsGui(tabbedView);

                        //help
                        // if (BGEditorUtility.Button("Help", 44)) Application.OpenURL("http://www.Origine.com/BGDatabase/");
                        var helpPressed = BGEditorUtility.Button(new GUIContent("", "Press to open web documentation in your browser"), 22);
                        if (BGEditorUtility.EventIsRepaint)
                        {
                            var texture = BGBinaryResources.BGHelp.Texture;
                            GUI.DrawTexture(BGEditorUtility.Fit(GUILayoutUtility.GetLastRect(), new Vector2(texture.width, texture.height)), texture);
                        }

                        if (helpPressed) Application.OpenURL("https://www.Origine.com/BGDatabase/");

                        //regenerate classes
                        if (ok) new BGRepoWindowCodeGen(this);

                        // export / import
                        BGSyncModel activeJob = null;
                        if (ok && !string.IsNullOrEmpty(BGSettingsEditor.Model.PinnedSync))
                        {
                            var pinnedJobId = BGId.Parse(BGSettingsEditor.Model.PinnedSync);
                            if (!pinnedJobId.IsEmpty) activeJob = BGSettingsEditor.Model.FindJob(pinnedJobId);

                            if (activeJob != null)
                            {
                                if (BGEditorUtility.Button(new GUIContent("Open", "Open the file/spreadsheet, [" + activeJob.Name + "] job is using, in external editor"), 44)) BGSync.Open(activeJob);
                                if (BGEditorUtility.Button(new GUIContent("Export", "Export data using [" + activeJob.Name + "] job"), 54)) RunExportImport(activeJob, true);
                                buttonEffect?.Process(ref buttonEffect, 0, GUILayoutUtility.GetLastRect());
                                if (BGEditorUtility.Button(new GUIContent("Import", "Import data using [" + activeJob.Name + "] job"), 54)) RunExportImport(activeJob, false);
                                buttonEffect?.Process(ref buttonEffect, 1, GUILayoutUtility.GetLastRect());
                            }
                        }

                        //status
                        var changed = repoSaver.Changed ? "Repo is modified." : "";
                        changed += settingsSaver.Changed ? " Settings are modified." : "";
                        if (!string.IsNullOrEmpty(changed)) GUILayout.Label(changed, BGStyle.Attention, GUILayout.ExpandWidth(true), GUILayout.Height(19));
                        else GUILayout.Label("Saved.", SavedStyle, GUILayout.ExpandWidth(true), GUILayout.Height(19));

                        //delta mode
                        if (BGDeltaManager.IndicatorOn)
                            GUILayout.Label(new GUIContent("Delta mode on",
                                    "While delta mode is on, main database is considered to be readonly and all the changes are saved to a 'delta' file. " +
                                    "See modding addon docs for more info. You can disable delta mode here: Settings->Delta mode"),
                                BGStyle.DeltaMode, GUILayout.Width(90), GUILayout.Height(19));


                        //save
                        if (ok && BGEditorUtility.Button("Save All", 60))
                        {
                            SaveSettings();
                            SaveRepo();
                        }

                        if (ok && BGEditorUtility.Button("Save settings", 90)) SaveSettings();
                        if (ok && BGEditorUtility.Button("Save Repo", 74)) SaveRepo();

                        //warnings
                        if (ok) ShowWarnings();
                    });

                    BGValidation.ShowTabsErrors(tabbedView);
                    BGPluginsManager.DecorateTabView(tabbedView);


                    BGEditorUtility.Horizontal(() =>
                    {
                        tabbedView.Toolbar();
                    });


                    if (!ShowError() || tabbedView.SelectedTab == tabbedView.Count - 1) tabbedView.View();
                });
            }
            catch (ExitGUIException)
            {
                //                Debug.LogException(e);
                Repaint();
                throw;
            }

            switch (operation)
            {
                case RequestedOperation.Load:
                    ShowOverlay("Loading...");
                    break;
                case RequestedOperation.Save:
                    ShowOverlay("Saving...");
                    break;
            }

            if (!ok && EditorApplication.isPlaying)
                //this can be needed if database can not be loaded several frames since game start
                Repaint();
        }

        private void RunExportImport(BGSyncModel activeJob, bool isExport)
        {
            if (!BGEditorPrefs.DisableExportImportConfirmation && !BGEditorUtility.Confirm((isExport ? "Export" : "Import") + " data using [" + activeJob.Name +
                                                                                           "] job? You can disable this dialog at 'Settings -> Preferences -> " +
                                                                                           "Disable confirmation dialog on exporting/importing data'")) return;
            BGSync.RunTask(activeJob, isExport, () =>
            {
                buttonEffect?.Dispose();
                buttonEffect = new BGButtonEffect(this, isExport ? 0 : 1);
            });
        }


        public void Reload()
        {
            operation = RequestedOperation.Load;
            //delayed invocation is required for "Loading" caption to be shown 
            BGEditorUtility.InvokeDelayed(2, Load, (e, s) => BGEditorUtility.Exit(s));
            GUIUtility.hotControl = 0;
            GUIUtility.keyboardControl = 0;
            GUIUtility.ExitGUI();
        }

        private void ShowWarnings()
        {
            var warning = "";
            var warningIndex = 0;

            //fallback database is used
            if (BGRepo.IsFallbackRepo)
                warning += "\r\n" + ++warningIndex + ") " + "You use default (fallback) database! There can be some issues because of it. " +
                           "Please, consider creating your own database by removing default database and following Setup guide https://www.Origine.com/BGDatabase/Setup/";

            //liveupdate is called 
            if (LiveUpdatePluginLoadingInEditor)
                warning += "\r\n" + ++warningIndex + ") " + "You have LiveUpdate plugin enabled and configured to autorun at startup, it can slow down startup time significantly! " +
                           "Consider toggling 'In Builds Only' on (at addon's settings ) as soon as you are sure it works correctly";

            //show warnings
            if (warningIndex > 0)
                if (GUILayout.Button(new GUIContent("Attention!!", warning), BGStyle.ButtonError, GUILayout.Width(70), GUILayout.Height(19)))
                    BGPopup.Popup("Warning!", 500, 200, popup =>
                    {
                        BGEditorUtility.HelpBox(warning, MessageType.Error);
                    });
        }

        private void ShowOverlay(string message)
        {
            var pos = position;
            GUI.DrawTexture(new Rect(0, 0, pos.width, pos.height), OverlayTexture);
            var style = new GUIStyle { fontSize = 60, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            var size = style.CalcSize(new GUIContent(message));
            Vector2 origin;
            if (pos.width <= size.x) origin.x = 0;
            else origin.x = (pos.width - size.x) * .5f;
            if (pos.height <= size.y) origin.y = 0;
            else origin.y = (pos.height - size.y) * .5f;
            GUI.Label(new Rect(origin, size), message, style);
        }

        private static bool ShowError()
        {
            if (!BGRepo.Ok)
            {
                BGEditorUtility.MessageField("There was a following error, while loading database: $.", BGRepo.DefaultRepoErrorOnLoad);
                return true;
            }

            if (!BGSettingsEditor.Ok)
            {
                BGEditorUtility.MessageField("There was a following error, while loading editor config: $.", BGSettingsEditor.ErrorOnLoad);
                return true;
            }

            return false;
        }

        private void OnDestroy()
        {
            active = false;
            tabbedView.Dispose();
            DetachListeners();
            // RemoveAssemblyListeners();

            if (settingsSaver != null && repoSaver != null && (settingsSaver.Changed && !settingsSaver.Autosave || repoSaver.Changed && !repoSaver.Autosave))
                try
                {
                    BGEditorUtility.Confirm("BGDatabase: Save all changes?", () =>
                    {
                        SaveRepo();
                        SaveSettings();
                    });
                }
                catch (ExitGUIException)
                {
                    //ignore
                }
        }

        [MenuItem("Window/BGDatabase")]
        public static void Open() => Instance.Show();


        //================================================================================================
        //                                              Listeners
        //================================================================================================

        public bool LiveUpdatePluginLoadingInEditor
        {
            get
            {
                var addon = BGRepo.I.Addons.Get<BGAddonLiveUpdate>();
                return addon != null && addon.IsLoadingOnStartInEditor;
            }
        }

        private void AttachListeners()
        {
            if ( /*BGRepo.Ok && */!databaseListenersAttached)
            {
                databaseListenersAttached = true;
                BGRepo.DefaultEvents.On = true;
                repoSaver.Attach();
                BGRepo.DefaultEvents.OnAnyChange += Repaint;
                BGRepo.OnLoad += OnLoad;
                //                BGRepo.OnBeforeLoad += OnBeforeLoad;
            }

            if ( /*BGSettingsEditor.Ok &&*/ !settingsListenersAttached)
            {
                settingsListenersAttached = true;
                settingsSaver.Attach();
            }
        }

        private void DetachListeners()
        {
            if (BGRepo.Ok && databaseListenersAttached)
            {
                BGRepo.DefaultEvents.OnAnyChange -= Repaint;
                BGRepo.OnLoad -= OnLoad;
                //                BGRepo.OnBeforeLoad -= OnBeforeLoad;
                repoSaver?.Detach();
                databaseListenersAttached = false;
            }

            if (BGSettingsEditor.Ok && settingsListenersAttached)
            {
                settingsSaver?.Detach();
                settingsListenersAttached = false;
            }
        }

        private void OnLoad(bool success)
        {
            if (!success) return;
            BGDeltaManager.OnLoad();

            if (!Active) return;
            foreach (var view in tabbedView.Views)
                try
                {
                    view.Reset();
                }
                catch (ExitGUIException)
                {
                    //ignore
                }
        }

        private void Repaint(object sender, EventArgs e) => Repaint();

        //================================================================================================
        //                                              Load
        //================================================================================================

        private void Load()
        {
            try
            {
                operation = RequestedOperation.None;
                GUIUtility.keyboardControl = 0;
                BGRepoCustomLocation.LoadDatabaseFromCustomLocation();
                BGRepo.Load(new BGRepoLoadingContext
                {
                    OnBeforeFiringOnLoad = BGSettingsEditor.Load
                });
                if (!databaseListenersAttached) OnLoad(BGRepo.DefaultRepoErrorOnLoad == null);
                settingsSaver.Reset();
                repoSaver.Reset();
                AttachListeners();
            }
            finally
            {
                Repaint();
            }
        }

        //================================================================================================
        //                                              Save
        //================================================================================================

        internal void SaveRepo()
        {
            BGEditorUtility.ExitIf(!BGRepo.Ok, "Database is not loaded: $", BGRepo.DefaultRepoErrorOnLoad);

            if (EditorApplication.isPlaying)
            {
                //partition addon
                var partitionAddon = BGRepo.I.Addons.Get<BGAddonPartition>();
                BGEditorUtility.ExitIf(partitionAddon != null && partitionAddon.Enabled,
                    "Saving runtime changes with partitions addon enabled is not supported, cause it may lead to unexpected results");

                if (BGEditorPrefs.DisableRuntimeWarningsOnSave || BGEditorUtility.Confirm("Do you want to save runtime changes to repo?")) SaveRepoInternal();
            }
            else SaveRepoInternal();
        }

        private void SaveRepoInternal()
        {
            if (BGRepo.DefaultRepoAssetId == 0)
            {
                var customDatabasePath = BGRepoCustomLocation.CustomDatabasePath;
                if (customDatabasePath != null)
                {
                    if (BGEditorPrefs.DisableRuntimeWarningsOnSave
                        || BGEditorUtility.Confirm("Database origin is unknown! Do you want to save runtime changes to custom database location (" + customDatabasePath + ")?")) repoSaver.Save();
                }
                else BGEditorUtility.Exit("Cannot save database, cause database location is not known!");
            }
            else repoSaver.Save();
        }

        private void SaveSettings()
        {
            if (!BGSettingsEditor.Ok) throw new BGException("Settings are not loaded: $", BGSettingsEditor.ErrorOnLoad);
            if (EditorApplication.isPlaying)
            {
                if (BGEditorPrefs.DisableRuntimeWarningsOnSave || BGEditorUtility.Confirm("Do you want to save runtime changes to settings?")) SaveSettingsInternal();
            }
            else SaveSettingsInternal();
        }

        private void SaveSettingsInternal()
        {
            try
            {
                // save settings
                settingsSaver.Save();
            }
            catch (Exception e)
            {
                if (e is ExitGUIException) throw;
                Debug.LogError(e);
                BGEditorUtility.Exit(e.Message);
            }
        }

        //================================================================================================
        //                                              Playmode
        //================================================================================================
        private WindowState playmodeState;

        public static void EnteredEditMode()
        {
            if (Active)
            {
                var instance = Instance;
                instance.playmodeState = WindowState.None;
                if (!BGRepo.Ok) instance.Load();
                instance.Repaint();
            }

            /*
            else
            {
                //no need to load if window is closed!!
                if (!BGRepo.DefaultRepoLoaded || !BGRepo.Ok)
                {
                    BGRepoCustomLocation.LoadDatabaseFromCustomLocation();
                    BGRepo.Load();
                    BGSettingsEditor.Load();
                }
            }
        */
        }

        public static void EnteredPlayMode()
        {
            if (Active)
            {
                var instance = Instance;
                instance.playmodeState = WindowState.None;
                instance.Repaint();
            }
        }

        public static void ExitingEditMode()
        {
            if (Active)
            {
                var instance = Instance;
                instance.playmodeState = WindowState.EnteringPlayMode;

                if (instance.repoSaver.SaveInProgress) BGRepoSaver.SaveRepo();
                if (instance.settingsSaver.SaveInProgress) instance.settingsSaver.Save();

                instance.settingsSaver.Reset();
                instance.repoSaver.Reset();

                instance.DetachListeners();
                instance.databaseListenersAttached = false;
                instance.AttachListeners();
            }
        }

        public static void ExitingPlayMode()
        {
            if (Active)
            {
                var instance = Instance;
                instance.DetachListeners();
                instance.databaseListenersAttached = false;

                instance.settingsSaver.Reset();
                instance.repoSaver.Reset();
                instance.playmodeState = WindowState.EnteringEditMode;
            }

            BGAssetBundlesUtil.BundlesLoaded = false;
        }

        //================================================================================================
        //                                              Misc
        //================================================================================================

        public void MarkRepoSaved()
        {
            repoSaver.MarkSaved();
            Repaint();
        }

        public static void RepaintInstance()
        {
            if (Active) Instance.Repaint();
        }

        public static void ResetActiveView()
        {
            if (!Active) return;

            var tabbedView = Instance.tabbedView;
            try
            {
                tabbedView.Views[tabbedView.SelectedTab].Reset();
            }
            catch
            {
                //ignore
            }
        }

        public static void ResetStyles() => savedStyle = null;

        public static void InitStyles() => BGRichText.DefaultColor = BGStyle.GuiSkin == BGGuiSkin.Dark ? "#BBBBFF" : "blue";
    }
}