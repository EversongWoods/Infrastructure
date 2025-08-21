/*
<copyright file="BGRepoWindow.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGRepoWindow : EditorWindow, ISerializationCallbackReceiver, BGWindowWithAttenuation
    {
        public static BGRepoWindow Instance
        {
            get
            {
                var instance = GetWindow<BGRepoWindow>(null, false);
                instance.wantsMouseEnterLeaveWindow = true;
                return instance;
            }
        }

        private static bool active;

        public static bool Active => active;

        public bool RepoChanged => repoSaver.Changed;

        public bool SettingsChanged => settingsSaver.Changed;

        private static GUIContent TitleContent => new GUIContent("BGDatabase",
            BGStyle.GuiSkin == BGGuiSkin.Light
                ? EditorGUIUtility.isProSkin
                    ? BGBinaryResourcesLight.BGWindowIconDark.Texture
                    : BGBinaryResourcesLight.BGWindowIconLight.Texture
                : EditorGUIUtility.isProSkin
                    ? BGBinaryResourcesDark.BGWindowIconDark.Texture
                    : BGBinaryResourcesDark.BGWindowIconLight.Texture
        );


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

        private BGRepoTabbedView tabbedView;
        [NonSerialized] private bool databaseListenersAttached;
        [NonSerialized] private bool settingsListenersAttached;
        private BGSettingsSaver settingsSaver;
        private BGRepoSaver repoSaver;
        private BGButtonEffect buttonEffect;
        private bool repaintEveryFrameInPlayMode;

        //window state
        [SerializeField] private BGRepoGuiState state = new BGRepoGuiState();
        private BGWindowOverlay overlay;

        private bool restoreStateRequest;
//        private bool checkLiveUpdatePlugin;

        public BGRepoTabbedView TabbedView => tabbedView;

        public BGWindowOverlay Overlay => overlay;

        public static bool HasFocus => focusedWindow == Instance;

        //show semi-transparent overlay
        public bool Attenuate { get; set; }
        private static Texture2D attenuateTexture;

        private static Texture2D AttenuateTexture =>
            BGEditorUtility.Texture1X1(ref attenuateTexture, () => BGEditorPrefs.GuiSkin == (int)BGGuiSkin.Dark ? new Color(1, 1, 1, .3f) : new Color(0, 0, 0, .3f));
        //================================================================================================
        //                                              Serialization
        //================================================================================================

        public void OnBeforeSerialize() => SaveState();

        private void SaveState()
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
                catch (Exception)
                {
                    //ignored
                }
            }
        }

        //================================================================================================
        //                                              Unity Callbacks
        //================================================================================================

        [Obfuscation(Exclude = true)]
        private void OnLostFocus() => Repaint();

        [Obfuscation(Exclude = true)]
        private void OnEnable()
        {
            BGPluginsManager.RemoteUpdate();
            Init();
        }

        // private void OnDisable() => SaveState();

        private void Init()
        {
            active = true;
            if (overlay == null) overlay = new BGWindowOverlay(this);

            if (!BGEditorPrefs.HasGuiSkin) BGEditorPrefs.GuiSkin = (int)(EditorGUIUtility.isProSkin ? BGGuiSkin.Dark : BGGuiSkin.Light);
            ReadEveryFrameParameter();
            // BGStyle.Init();
            InitStyles();

            BGUtil.IsAboutToStartInEditor = !EditorApplication.isPlaying && EditorApplication.isPlayingOrWillChangePlaymode;

            titleContent = TitleContent;

            settingsSaver = new BGSettingsSaver(Repaint);
            repoSaver = new BGRepoSaver(this, Repaint);

            wantsMouseMove = true;

            tabbedView?.Dispose();
            tabbedView = new BGRepoTabbedView();

            minSize = new Vector2(400, 200);

            restoreStateRequest = true;
            AttachListeners();

            BGUtil.IsAboutToStartInEditor = false;
        }


        private bool hackIgnoreNextRepaint;

        [Obfuscation(Exclude = true)]
        private void OnGUI()
        {
            if (hackIgnoreNextRepaint)
            {
                hackIgnoreNextRepaint = false;
                //Unity 2022 LTS ignores ExitGuiException thrown on restoreStateRequest at Layout event and calls Repaint anyway for some reason
                if (BGEditorUtility.EventIsRepaint)
                {
                    Repaint();
                    return;
                }
            }

            //to prevent double  database loading
            if (overlay.BeforeGui()) return;

            if (string.Equals(BGRepo.DefaultRepoErrorOnLoad, "Not loaded")) BGRepo.Load();

            if (restoreStateRequest)
            {
                restoreStateRequest = false;
                var repo = BGRepo.I;
                var settings = BGSettingsEditor.Model;
                BGDeltaManager.OnEnable();
                RestoreState();
                //Unity 2022 LTS ignores ExitGuiException thrown below at Layout event and calls Repaint anyway for some reason
                hackIgnoreNextRepaint = true;
                GUIUtility.ExitGUI();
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

            if (repaintEveryFrameInPlayMode && Application.isPlaying && BGEditorUtility.EventIsRepaint) Repaint();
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
                        if (BGEditorUtility.Button("Reload", 52)) BGEditorUtility.Confirm("Reloading will erase all unsaved changes. Are you sure?", Reload);

                        //validation
                        if (ok) BGValidation.ControlsGui(tabbedView);

                        //search
                        if (BGEditorUtility.Button(new GUIContent("", "Press to open search anywhere window"), 22)) BGSearchAnywhereWindow.Open();
                        if (BGEditorUtility.EventIsRepaint)
                        {
                            var texture = BGBinaryResources.BGSearch.Texture;
                            GUI.DrawTexture(BGEditorUtility.Fit(GUILayoutUtility.GetLastRect(), new Vector2(texture.width, texture.height)), texture);
                        }

                        //help
                        if (BGEditorUtility.Button(new GUIContent("", "Press to open web documentation in your browser"), 22)) Application.OpenURL("https://www.Origine.com/BGDatabase/");
                        if (BGEditorUtility.EventIsRepaint)
                        {
                            var texture = BGBinaryResources.BGHelp.Texture;
                            GUI.DrawTexture(BGEditorUtility.Fit(GUILayoutUtility.GetLastRect(), new Vector2(texture.width, texture.height)), texture);
                        }

                        //user extensions
                        if (userMenuTypes?.Count > 0)
                        {
                            if (BGEditorUtility.Button(new GUIContent("Menu", "Custom user menu"), 48))
                            {
                                var menu = new GenericMenu();
                                BGEditorUtility.AddMenuItems<BGMenuItemRepo, BGRepo>(menu, false, BGRepo.I);
                                menu.ShowAsContext();
                            }
                        }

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
                                var exportAllowed = false;
                                var importAllowed = false;
                                if (BGId.TryParse(activeJob.DataSourceId, out var dsId))
                                {
                                    var ds = BGSettingsEditor.Model.FindDataSource(dsId);
                                    if (ds?.DataSource != null)
                                    {
                                        exportAllowed = ds.DataSource.IsExportAllowed && BGDataSource.ExportAllowed(activeJob.ActionsType);
                                        importAllowed = ds.DataSource.IsImportAllowed && BGDataSource.ImportAllowed(activeJob.ActionsType);
                                    }
                                    else
                                    {
                                        exportAllowed = BGDataSource.ExportAllowed(activeJob.ActionsType);
                                        importAllowed = BGDataSource.ImportAllowed(activeJob.ActionsType);
                                    }
                                }

                                if (BGEditorUtility.Button(new GUIContent("Open", "Open the file/spreadsheet, [" + activeJob.Name + "] job is using, in external editor"), 44)) BGSync.Open(activeJob);
                                if (exportAllowed)
                                {
                                    if (BGEditorUtility.Button(new GUIContent("Export", "Export data using [" + activeJob.Name + "] job"), 54)) RunExportImport(activeJob, true);
                                    buttonEffect?.Process(ref buttonEffect, 0, GUILayoutUtility.GetLastRect());
                                }

                                if (importAllowed)
                                {
                                    if (BGEditorUtility.Button(new GUIContent("Import", "Import data using [" + activeJob.Name + "] job"), 54)) RunExportImport(activeJob, false);
                                    buttonEffect?.Process(ref buttonEffect, 1, GUILayoutUtility.GetLastRect());
                                }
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

                        if (ok && BGEditorUtility.Button("Save settings", 94)) SaveSettings();
                        if (ok && BGEditorUtility.Button("Save Repo", 76)) SaveRepo();

                        //warnings
                        if (ok) ShowWarnings();
                    });

                    BGValidation.ShowTabsErrors(tabbedView);
                    BGPluginsManager.DecorateTabView(tabbedView);


                    BGEditorUtility.Horizontal(() => { tabbedView.Toolbar(); });


                    if (!ShowError() || tabbedView.SelectedTab == tabbedView.Count - 1) tabbedView.View();
                });
            }
            catch (ExitGUIException)
            {
//                Debug.LogException(e);
                Repaint();
                throw;
            }

            overlay.ShowSaveLoadState();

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
            overlay.State = BGWindowOverlay.WindowState.Loading;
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
                           "Please consider creating your own database by removing default database and following Setup guide https://www.Origine.com/BGDatabase/Setup/";

            //liveupdate is called 
            if (LiveUpdatePluginLoadingInEditor)
                warning += "\r\n" + ++warningIndex + ") " + "You have LiveUpdate plugin enabled and configured to autorun at startup, it can slow down startup time significantly! " +
                           "Consider toggling 'In Builds Only' on (at addon's settings ) as soon as you are sure it works correctly";

            //show warnings
            if (warningIndex > 0)
                if (GUILayout.Button(new GUIContent("Attention!!", warning), BGStyle.ButtonError, GUILayout.Width(74), GUILayout.Height(19)))
                    BGPopup.Popup("Warning!", 500, 200, popup => { BGEditorUtility.HelpBox(warning, MessageType.Error); });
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

        [Obfuscation(Exclude = true)]
        private void OnDestroy()
        {
            active = false;
            tabbedView?.Dispose();
            DetachListeners();
            // RemoveAssemblyListeners();

            if (settingsSaver != null && repoSaver != null && (settingsSaver.Changed && !settingsSaver.Autosave || repoSaver.Changed && !repoSaver.Autosave))
                try
                {
                    BGEditorUtility.Confirm("BGDatabase: Save all changes to the file?", () =>
                    {
                        SaveRepo();
                        SaveSettings();
                    });
                }
                catch (ExitGUIException)
                {
                    //ignore
                }

            overlay = null;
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
                overlay.State = BGWindowOverlay.WindowState.None;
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
                tabbedView.OnReload();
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
                BGEditorUtility.ExitIf(partitionAddon?.Enabled == true,
                    "Saving runtime changes with partitions addon enabled is not supported because it may lead to unexpected results" +
                    "You can disable partition addon temporarily in addon's settings after exiting play mode");

                //minify addon
                var minifyAddon = BGRepo.I.Addons.Get<BGAddonMinify>();
                BGEditorUtility.ExitIf(minifyAddon != null && !minifyAddon.DisableTemporarily && minifyAddon.EmulateBuild,
                    "Saving runtime changes with minify addon enabled and 'Emulate build runtime in play mode' parameter on is not supported because it may lead to unexpected results" +
                    "You can disable minify addon temporarily or turn off 'Emulate build runtime in play mode' parameter in addon's settings after exiting play mode");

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
                else BGEditorUtility.Exit("Cannot save the database because the database location is not known!");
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

        private static readonly List<Type> userMenuTypes;

        public static void EnteredEditMode()
        {
            if (Active)
            {
                var instance = Instance;
                instance.overlay.State = BGWindowOverlay.WindowState.None;
                if (!BGRepo.Ok) instance.Load();
                instance.Repaint();
            }

            BGNewFieldManager.EnteredEditMode();
        }

        public static void EnteredPlayMode()
        {
            if (Active)
            {
                var instance = Instance;
                instance.overlay.State = BGWindowOverlay.WindowState.None;
                instance.Repaint();
            }

            BGNewFieldManager.EnteredPlayMode();
        }

        public static void ExitingEditMode()
        {
            if (Active)
            {
                var instance = Instance;
                instance.overlay.State = BGWindowOverlay.WindowState.EnteringPlayMode;

                if (instance.repoSaver.SaveInProgress) BGRepoSaver.SaveRepo();
                if (instance.settingsSaver.SaveInProgress) instance.settingsSaver.Save();

                instance.settingsSaver.Reset();
                instance.repoSaver.Reset();

                instance.DetachListeners();
                instance.databaseListenersAttached = false;
                instance.AttachListeners();
            }

            BGNewFieldManager.ExitingEditMode();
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
                instance.overlay.State = BGWindowOverlay.WindowState.EnteringEditMode;
            }

            BGNewFieldManager.ExitingPlayMode();
            BGAssetBundlesUtil.BundlesLoaded = false;
        }

        //================================================================================================
        //                                              Misc
        //================================================================================================

        static BGRepoWindow()
        {
            try
            {
                //add user extensions
                userMenuTypes = BGUtil.GetAllImplementations(typeof(BGMenuItemRepo));
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        internal void ReadEveryFrameParameter() => repaintEveryFrameInPlayMode = BGEditorPrefs.RepaintWindowInPlayMode;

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

        public void Offset(BGScrollView scrollView, int index, int offSet = 0)
        {
            var viewPortHeight = position.size.y - 74 - offSet;
            var requiredSpace = (index + 1) * BGEditorUtility.MinRowHeight;
            var offset = requiredSpace - viewPortHeight;
            if (offset > 0) scrollView.Position = new Vector2(0, offset);
            else scrollView.Position = new Vector2(0, 0);
        }

        public bool DoNotSyncActiveTable
        {
            set
            {
                if (tabbedView == null) return;
                tabbedView.DoNotSyncActiveTable = value;
            }
        }

        public int SplitPaneHeight => (int)position.size.y - 41;
    }
}