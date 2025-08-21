/*
<copyright file="BGRuntimeDatabaseEditor.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGPlugin(Version = "1.5")]
    public class BGRuntimeDatabaseEditor : MonoBehaviour
    {
        public enum SettingsMode
        {
            Simple,
            EditorFormat
        }

        //static
        public static BGRuntimeDatabaseEditor I;
        private static Vector2 lastMousePosition;
        public static bool Disabled;

        //====================================================================================
        //                        Serializable
        //====================================================================================
        [Tooltip("Required binary resources (default path is Assets/Origine/BGDatabaseRuntimeEditor/Res/BGDatabaseRuntimeResources.bytes)")]
        public TextAsset Resources;

        [Tooltip("Default file path to use for save/load database dialog")]
        public string saveDatabaseToFile;


        public BGRuntimeDatabaseWindow.BGWindowParameters windowParameters;
        public BGGUICustomization guiCustomization;

        public BGRuntimeDatabaseWindow.BGHotKey showHideKey;
        public BGRuntimeDatabaseWindow.BGHotKey minimizeMaximizeKey;


        [Tooltip("Disable GUI buttons")] public BGRuntimeEditorHideGui hideGuiElements;

        [SerializeField] [HideInInspector] private SettingsMode settingMode;
        [SerializeField] [HideInInspector] private string guiSettingsArray;
        [SerializeField] [HideInInspector] private int defaultPageSize = 20;
        [SerializeField] [HideInInspector] private string settingsFilePath;

        [SerializeField] [HideInInspector] [TextArea]
        private string defaultSettings;

        public SettingsMode SettingMode => settingMode;

        public string SettingsFilePath
        {
            get
            {
                if (string.IsNullOrEmpty(settingsFilePath)) return settingsFilePath;
                if (Path.IsPathRooted(settingsFilePath)) return settingsFilePath;
                return Path.Combine(Application.streamingAssetsPath, settingsFilePath);
            }
            set
            {
                settingsFilePath = value;
                EntitiesTable.context.file = value;
                if (context.Mode == SettingsMode.EditorFormat) BGRuntimeEFSettings.Init(value, null);
            }
        }

        public BGRuntimeEntitiesTableContext Context => context;

        public BGGUICustomization GUICustomization => guiCustomization;

        //====================================================================================
        //                        Non serializable
        //====================================================================================
        private BGRuntimeDatabaseWindow window;
        private BGRuntimeEntitiesTable entitiesTable;
        private BGRuntimeEditorTableSettings guiSettings;
        private BGRuntimeEntitiesTableContext context;
        public BGRuntimeEditorTableSettings GuiSettings
        {
            get
            {
                if (guiSettings != null) return guiSettings;
                guiSettings = new BGRuntimeEditorTableSettings();
                guiSettings.From(guiSettingsArray == null ? null : Convert.FromBase64String(guiSettingsArray));
                return guiSettings;
            }
        }

        public BGRuntimeDatabaseWindow Window => window;

        public BGRuntimeEntitiesTable EntitiesTable => entitiesTable;

        //====================================================================================
        //                        Unity callbacks
        //====================================================================================
        private void Awake()
        {
            if (I != null) return;
            DontDestroyOnLoad(gameObject);
            I = this;
            var resourcesBytes = Resources.bytes;
            BGUiIcon.Data = resourcesBytes;
            if (resourcesBytes == null || resourcesBytes.Length == 0) throw new Exception("Required field 'Resources' is not set!");
            context = new BGRuntimeEntitiesTableContext(settingMode, GuiSettings, SettingsFilePath, defaultSettings, hideGuiElements, windowParameters, defaultPageSize, guiCustomization);
            BGGUIPerformanceMonitor.context = context;
            BGGUIPerformanceMonitor.HideGui = hideGuiElements.HideBenchmark;
            entitiesTable = new BGRuntimeEntitiesTable(context);
            GuiSettings.OnChange += entitiesTable.Refresh;
            BGRuntimeEntityToolSaveLoadA.Path = saveDatabaseToFile;
            window = new BGRuntimeDatabaseWindow(entitiesTable.Gui, windowParameters, minimizeMaximizeKey, showHideKey, entitiesTable.OnMouseUp, () =>
            {
                return entitiesTable?.Current == null ? "" : entitiesTable.Current.Name;
            }, guiCustomization);
            BGRuntimeEntitiesTableCustomProcessor.Init();
        }

        private void OnGUI()
        {
            if (I != this) return;
            if (Disabled) return;
            lastMousePosition = Event.current.mousePosition;
            BGGUIPerformanceMonitor.Measure(window.Gui);
        }

        private void OnDestroy()
        {
            if (I != this) return;
            I = null;
            Disabled = false;
            BGRuntimePopup.Reset();
            BGRuntimeEntityTools.Reset();
            BGRuntimeEntitiesTableCustomProcessor.Reset();
            BGRuntimeFieldManager.Reset();
            BGRuntimeEFSettings.Reset();
        }

        //====================================================================================
        //                        Settings
        //====================================================================================
        public void SetMetaState(string metaName, BGRuntimeEditorItemStateEnum state) => context.SetMetaState(metaName, state);

        public void SetFieldState(string metaName, string fieldName, BGRuntimeEditorItemStateEnum state) => context.SetFieldState(metaName, fieldName, state);

        //====================================================================================
        //                        Static
        //====================================================================================
        public static void Popup(int width, int height, string title, Func<bool> action, Action onClose = null)
        {
            float x, y;
            if (lastMousePosition.x < Screen.width * .5) x = lastMousePosition.x;
            else x = lastMousePosition.x - width;
            if (lastMousePosition.y < Screen.height * .5) y = lastMousePosition.y;
            else y = lastMousePosition.y - height;
            BGRuntimePopup.Popup(new Rect(new Vector2(x, y), new Vector2(width, height)), title, action, onClose);
        }

        public static void Push(Action gui)
        {
            I.window.Push(gui);
            BGRuntimeUtility.ResetHotControl();
        }

        public static void Pop()
        {
            I.window.Pop();
            BGRuntimeUtility.ResetHotControl();
        }
    }
}