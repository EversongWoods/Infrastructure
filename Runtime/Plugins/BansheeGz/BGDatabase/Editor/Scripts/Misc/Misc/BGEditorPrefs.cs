/*
<copyright file="BGEditorPrefs.cs" company="Origine">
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
    public static partial class BGEditorPrefs
    {
        public const int minSpritePreview = 64;
        public const int maxSpritePreview = 148;


        private static readonly Color DefaultCurrentColor = new Color(0, 0, 1, .1f);
        private static readonly Color DefaultSelectedColor = new Color(0, 1, 0, .1f);

        private static readonly Color DefaultCurrentColorDS = new Color(1f, 1f, 1f, 0.15f);
        private static readonly Color DefaultSelectedColorDS = new Color(0, 1, 0, .1f);

        private static readonly Color DefaultAssetBackColor = Color.white;
        private static readonly Color DefaultAssetBackColorDS = new Color(0.16f, 0.16f, 0.16f, 1f);


        private static Dictionary<string, object> key2Value = new Dictionary<string, object>();

        //Keys
        private const string AssetDirectoryKey = "Origine.BGDatabase.AssetDirectory";

        private const string RepoAutosaveKey = "Origine.BGDatabase.RepoAutosave";
        private const string RepoAutosaveDelayKey = "Origine.BGDatabase.RepoAutosaveDelay";
        private const string SettingsAutosaveKey = "Origine.BGDatabase.SettingsAutosave";
        private const string SettingsAutosaveDelayKey = "Origine.BGDatabase.SettingsAutosaveDelay";
        private const string EntityAutosaveKey = "Origine.BGDatabase.EntityAutosave";
        private const string EntityAutosaveWarningKey = "Origine.BGDatabase.EntityAutosaveWarning";
        public const string SettingsFileKey = "Origine.BGDatabase.SettingsFile";
        private const string SettingsMergeFolderKey = "Origine.BGDatabase.MergeFolder";
        private const string DefaultAssetLoaderKey = "Origine.BGDatabase.DefaultAssetLoader";
        private const string DefaultAssetLoaderConfigKey = "Origine.BGDatabase.DefaultAssetLoaderConfig";

        private const string CurrentRowColorKey = "Origine.BGDatabase.CurrentRowColor";
        private const string SelectedRowColorKey = "Origine.BGDatabase.SelectedRowColor";
        private const string VerticalTabKey = "Origine.BGDatabase.VerticalTab";

        private const string SortSpritesAlphabeticalKey = "Origine.BGDatabase.SortSpritesAlphabetical";
        private const string AutoRepackAtlasKey = "Origine.BGDatabase.AutoRepackAtlas";

        private const string DisableDeleteWarningKey = "Origine.BGDatabase.DisableDeleteWarning";
        private const string SpritePreviewSizeKey = "Origine.BGDatabase.SpritePreviewSize";
        private const string SpritePreviewStretchKey = "Origine.BGDatabase.SpritePreviewStretch";

        private const string DisableCopyPasteModeKey = "Origine.BGDatabase.DisableCopyPasteMode";
        private const string CaseInsensitiveCheckKey = "Origine.BGDatabase.CaseInsensitiveCheck";

        private const string ShowFirstSpriteOnlyKey = "Origine.BGDatabase.ShowFirstSpriteOnly";

        private const string SortNamesAlphabeticalKey = "Origine.BGDatabase.SortNamesAlphabetical";

        private const string RichTextKey = "Origine.BGDatabase.RichText";

        private const string UseTableInEntitySelectorKey = "Origine.BGDatabase.UseTableInES";
        private const string GuiSkinKey = "Origine.BGDatabase.GuiSkin";

        private const string CurrentRowColorDSKey = "Origine.BGDatabase.CurrentRowColorDS";
        private const string SelectedRowColorDSKey = "Origine.BGDatabase.SelectedRowColorDS";

        private const string AssetBackColorKey = "Origine.BGDatabase.AssetBackColor";
        private const string AssetBackColorDSKey = "Origine.BGDatabase.AssetBackColorDS";

        private const string SubAssetsKey = "BGZ.D.SubAssets";
        private const string DisableRuntimeWarningsOnSaveKey = "BGZ.D.DisableRWOS";
        private const string DisableExportImportConfirmationKey = "BGZ.D.DisableEIC";
        private const string IgnoreNavigationHistoryWithoutEntityKey = "BGZ.D.IgnoreNWE";
        private const string DisableNavigationButtonsKey = "BGZ.D.DisableNB";
        private const string DisableRightClickNavigationKey = "BGZ.D.DisableRCN";
        private const string SaveEntitySelectorKey = "BGZ.D.SaveESK";
        
        private const string EnumsMapKey = "BGZ.D.EnumsMap";
        private const string ViewTablesSortAlphaKey = "BGZ.D.ViewTSA";
        private const string SavePopupPositionKey = "BGZ.D.SavePP";
        public const string WindowPositionRelationSingleKey = "BGZ.D.WPRS";
        public const string WindowPositionRelationMultipleKey = "BGZ.D.WPRM";
        public const string WindowPositionAssetKey = "BGZ.D.WPAS";
        public const string WindowPositionAssetCKey = "BGZ.D.WPASC";
        public const string WindowPositionListKey = "BGZ.D.WPLS";
        public const string WindowPositionSimpleKey = "BGZ.D.WPSL";
        public const string DoNotSyncActiveTableKey = "BGZ.D.DNST";
        
        public const string RegularWindowForHashtableKey = "BGZ.D.RTFH";
        public const string ShowFBConvertableKey = "BGZ.D.FBC";
        
        public const string ShowPopupEditorColumnKey = "BGZ.D.SPEC";
        public const string ShowPopupEditorOnAddKey = "BGZ.D.SPEA";
        
        public const string FlattenNestedHierarchyKey = "BGZ.D.FNH";
        
        public const string CustomBackupFolderKey = "BGZ.D.CBF";
        public const string NoBackwardRelationNavigationKey = "BGZ.D.NBN";
        public const string MultilineEditorKey = "BGZ.D.MLE";
        public const string NewFieldInRegularWindowKey = "BGZ.D.NFR";
        public const string NestedPopupInRegularWindowKey = "BGZ.D.NPR";
        public const string RepaintWindowInPlayModeKey = "BGZ.D.RWPM";
        public const string Array2DInRegularWindowKey = "BGZ.D.A2D";
        public const string Array2DCellWidthKey = "BGZ.D.A2W";
        public const string Array2DCellHeightKey = "BGZ.D.A2H";
        
        //================================================================================================
        //                                              Properties
        //================================================================================================

        public static string SettingsMergeFolder
        {
            get => GetString(SettingsMergeFolderKey);
            set => SetString(SettingsMergeFolderKey, value);
        }

        [Obsolete("This shared path location was deprecated in favor of database Guid based locations")]
        public static string SettingsFile => GetString(SettingsFileKey);

        //            set { SetString(SettingsFileKey, value); }
        public static string AssetDirectory
        {
            get => GetString(AssetDirectoryKey);
            set => SetString(AssetDirectoryKey, value);
        }

        public static bool RepoAutosave
        {
            get => GetBool(RepoAutosaveKey);
            set => SetBool(RepoAutosaveKey, value);
        }

        public static bool EntityAutosave
        {
            get => GetBool(EntityAutosaveKey);
            set => SetBool(EntityAutosaveKey, value);
        }

        public static bool EntityAutosaveWarning
        {
            get => GetBool(EntityAutosaveWarningKey);
            set => SetBool(EntityAutosaveWarningKey, value);
        }

        public static float RepoAutosaveDelay
        {
            get
            {
                var result = GetFloat(RepoAutosaveDelayKey);
                return result < .5 ? .5f : result;
            }
            set
            {
                if (value < .5) value = .5f;
                SetFloat(RepoAutosaveDelayKey, value);
            }
        }

        public static bool SettingsAutosave
        {
            get => GetBool(SettingsAutosaveKey);
            set => SetBool(SettingsAutosaveKey, value);
        }

        public static float SettingsAutosaveDelay
        {
            get
            {
                var result = GetFloat(SettingsAutosaveDelayKey);
                return result < .5 ? .5f : result;
            }
            set
            {
                if (value < .5) value = .5f;
                SetFloat(SettingsAutosaveDelayKey, value);
            }
        }

        public static string DefaultAssetLoader
        {
            get => GetString(DefaultAssetLoaderKey);
            set => SetString(DefaultAssetLoaderKey, value);
        }

        public static string DefaultAssetLoaderConfig
        {
            get => GetString(DefaultAssetLoaderConfigKey);
            set => SetString(DefaultAssetLoaderConfigKey, value);
        }

        public static Color CurrentRowColor
        {
            get => GetColor(CurrentRowColorKey, DefaultCurrentColor);
            set => SetColor(CurrentRowColorKey, value);
        }

        public static Color SelectedRowColor
        {
            get => GetColor(SelectedRowColorKey, DefaultSelectedColor);
            set => SetColor(SelectedRowColorKey, value);
        }

        public static Color CurrentRowColorDS
        {
            get => GetColor(CurrentRowColorDSKey, DefaultCurrentColorDS);
            set => SetColor(CurrentRowColorDSKey, value);
        }

        public static Color SelectedRowColorDS
        {
            get => GetColor(SelectedRowColorDSKey, DefaultSelectedColorDS);
            set => SetColor(SelectedRowColorDSKey, value);
        }

        public static Color AssetBackColor
        {
            get => GetColor(AssetBackColorKey, DefaultAssetBackColor);
            set => SetColor(AssetBackColorKey, value);
        }

        public static Color AssetBackColorDS
        {
            get => GetColor(AssetBackColorDSKey, DefaultAssetBackColorDS);
            set => SetColor(AssetBackColorDSKey, value);
        }


        public static bool VerticalTab
        {
            get => GetBool(VerticalTabKey);
            set => SetBool(VerticalTabKey, value);
        }

        public static bool DisableRuntimeWarningsOnSave
        {
            get => GetBool(DisableRuntimeWarningsOnSaveKey);
            set => SetBool(DisableRuntimeWarningsOnSaveKey, value);
        }

        public static bool DisableExportImportConfirmation
        {
            get => GetBool(DisableExportImportConfirmationKey);
            set => SetBool(DisableExportImportConfirmationKey, value);
        }
        public static bool IgnoreNavigationHistoryWithoutEntity
        {
            get => GetBool(IgnoreNavigationHistoryWithoutEntityKey);
            set => SetBool(IgnoreNavigationHistoryWithoutEntityKey, value);
        }
        public static bool DisableNavigationButtons
        {
            get => GetBool(DisableNavigationButtonsKey);
            set => SetBool(DisableNavigationButtonsKey, value);
        }
        public static bool DisableRightClickNavigation
        {
            get => GetBool(DisableRightClickNavigationKey);
            set => SetBool(DisableRightClickNavigationKey, value);
        }

        public static bool SortSpritesAlphabetical
        {
            get => GetBool(SortSpritesAlphabeticalKey);
            set => SetBool(SortSpritesAlphabeticalKey, value);
        }
        public static bool SavePopupPosition
        {
            get => GetBool(SavePopupPositionKey);
            set => SetBool(SavePopupPositionKey, value);
        }

        public static int SubAssets
        {
            get => GetInt(SubAssetsKey);
            set => SetInt(SubAssetsKey, value);
        }

/*
        public static bool AutoRepackAtlas
        {
            get { return GetBool(AutoRepackAtlasKey); }
            set { SetBool(AutoRepackAtlasKey, value); }
        }
*/

        public static Color ResetHighlightColor()
        {
            key2Value.Remove(CurrentRowColorKey);
            EditorPrefs.DeleteKey(CurrentRowColorKey);
            return DefaultCurrentColor;
        }

        public static Color ResetSelectedColor()
        {
            key2Value.Remove(SelectedRowColorKey);
            EditorPrefs.DeleteKey(SelectedRowColorKey);
            return DefaultSelectedColor;
        }

        public static Color ResetHighlightColorDS()
        {
            key2Value.Remove(CurrentRowColorDSKey);
            EditorPrefs.DeleteKey(CurrentRowColorDSKey);
            return DefaultCurrentColorDS;
        }

        public static Color ResetSelectedColorDS()
        {
            key2Value.Remove(SelectedRowColorDSKey);
            EditorPrefs.DeleteKey(SelectedRowColorDSKey);
            return DefaultSelectedColorDS;
        }

        public static Color ResetAssetBackColor()
        {
            key2Value.Remove(AssetBackColorKey);
            EditorPrefs.DeleteKey(AssetBackColorKey);
            return DefaultAssetBackColor;
        }

        public static Color ResetAssetBackColorDS()
        {
            key2Value.Remove(AssetBackColorDSKey);
            EditorPrefs.DeleteKey(AssetBackColorDSKey);
            return DefaultAssetBackColorDS;
        }

        public static bool DisableDeleteWarning
        {
            get => GetBool(DisableDeleteWarningKey);
            set => SetBool(DisableDeleteWarningKey, value);
        }

        public static int GuiSkin
        {
            get => GetInt(GuiSkinKey);
            set
            {
                var oldValue = GuiSkin;
                if (value == oldValue) return;
                BGStyle.GuiSkin = (BGGuiSkin)value;
                SetInt(GuiSkinKey, value);
            }
        }

        public static bool HasGuiSkin => EditorPrefs.HasKey(GuiSkinKey);

        public static bool DisableCopyPasteMode
        {
            get => GetBool(DisableCopyPasteModeKey);
            set => SetBool(DisableCopyPasteModeKey, value);
        }

        public static bool CaseInsensitiveCheck
        {
            get => GetBool(CaseInsensitiveCheckKey);
            set => SetBool(CaseInsensitiveCheckKey, value);
        }

        public static int SpritePreviewSize
        {
            get => Mathf.Clamp(GetInt(SpritePreviewSizeKey), minSpritePreview, maxSpritePreview);
            set => SetInt(SpritePreviewSizeKey, Mathf.Clamp(value, minSpritePreview, maxSpritePreview));
        }

        public static bool SpritePreviewStretch
        {
            get => GetBool(SpritePreviewStretchKey);
            set => SetBool(SpritePreviewStretchKey, value);
        }

        public static bool ShowFirstSpriteOnly
        {
            get => GetBool(ShowFirstSpriteOnlyKey);
            set => SetBool(ShowFirstSpriteOnlyKey, value);
        }

        public static bool SortNamesAlphabetical
        {
            get => GetBool(SortNamesAlphabeticalKey);
            set => SetBool(SortNamesAlphabeticalKey, value);
        }

        public static bool UseTableInEntitySelector
        {
            get => GetBool(UseTableInEntitySelectorKey);
            set => SetBool(UseTableInEntitySelectorKey, value);
        }

        public static bool SaveEntitySelector
        {
            get => GetBool(SaveEntitySelectorKey);
            set => SetBool(SaveEntitySelectorKey, value);
        }

        //we use variable because of performance - "get" is in critical section (to get rid of map lookup)
        private static bool? richText;

        public static bool RichText
        {
            get
            {
                if (richText == null) richText = GetBool(RichTextKey);
                return richText.Value;
            }
            set
            {
                if (richText == value) return;
                richText = value;
                SetBool(RichTextKey, value);
            }
        }
        
        private static bool? doNotSyncActiveTable;
        public static bool DoNotSyncActiveTable
        {
            get
            {
                if (doNotSyncActiveTable == null) doNotSyncActiveTable = GetBool(DoNotSyncActiveTableKey);
                return doNotSyncActiveTable.Value;
            }
            set
            {
                if (doNotSyncActiveTable == value) return;
                doNotSyncActiveTable = value;
                SetBool(DoNotSyncActiveTableKey, value);
            }
        }

        public static string EnumsMap
        {
            get => GetString(EnumsMapKey);
            set => SetString(EnumsMapKey, value);
        }

        public static bool ViewTablesSortAlpha
        {
            get => GetBool(ViewTablesSortAlphaKey);
            set => SetBool(ViewTablesSortAlphaKey, value);
        }
        
        public static bool RegularWindowForHashtable
        {
            get => GetBool(RegularWindowForHashtableKey);
            set => SetBool(RegularWindowForHashtableKey, value);
        }
        public static bool ShowFBConvertable
        {
            get => GetBool(ShowFBConvertableKey);
            set => SetBool(ShowFBConvertableKey, value);
        }
        
        public static bool ShowPopupEditorColumn
        {
            get => GetBool(ShowPopupEditorColumnKey);
            set => SetBool(ShowPopupEditorColumnKey, value);
        }
        public static bool ShowPopupEditorOnAdd
        {
            get => GetBool(ShowPopupEditorOnAddKey);
            set => SetBool(ShowPopupEditorOnAddKey, value);
        }

        public static bool FlattenNestedHierarchy
        {
            get => GetBool(FlattenNestedHierarchyKey);
            set => SetBool(FlattenNestedHierarchyKey, value);
        }

        public static string CustomBackupFolder
        {
            get => GetString(CustomBackupFolderKey);
            set => SetString(CustomBackupFolderKey, value);
        }
        public static bool NoBackwardRelationNavigation
        {
            get => GetBool(NoBackwardRelationNavigationKey);
            set => SetBool(NoBackwardRelationNavigationKey, value);
        }

        public static KeyConfig MultiEditor
        {
            get
            {
                var value = GetString(MultilineEditorKey);
                if (string.IsNullOrWhiteSpace(value))
                    return new KeyConfig
                    {
                        k = KeyCode.Q,
                        c = true,
                    };
                return JsonUtility.FromJson<KeyConfig>(value);
            }
            set => SetString(MultilineEditorKey, JsonUtility.ToJson(value));
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class KeyConfig
        {
            public bool e;
            public KeyCode k;
            public bool s;
            public bool c;
            public bool a;

            public bool IsPressed
            {
                get
                {
                    var currentEvent = Event.current;
                    return currentEvent.type == EventType.KeyDown
                           && currentEvent.keyCode == k
                           && !(c ^ currentEvent.control)
                           && !(s ^ currentEvent.shift)
                           && !(a ^ currentEvent.alt);
                }
            }
        }

        public static bool NewFieldInRegularWindow
        {
            get => GetBool(NewFieldInRegularWindowKey);
            set => SetBool(NewFieldInRegularWindowKey, value);
        }
        public static bool NestedPopupInRegularWindow
        {
            get => GetBool(NestedPopupInRegularWindowKey);
            set => SetBool(NestedPopupInRegularWindowKey, value);
        }

        public static bool RepaintWindowInPlayMode
        {
            get => GetBool(RepaintWindowInPlayModeKey);
            set => SetBool(RepaintWindowInPlayModeKey, value);
        }

        public static bool Array2DInRegularWindow
        {
            get => GetBool(Array2DInRegularWindowKey);
            set => SetBool(Array2DInRegularWindowKey, value);
        }
        public static int Array2DCellWidth
        {
            get => Mathf.Min(Mathf.Max(GetInt(Array2DCellWidthKey), BGEditorUtility.MinRowHeight), 200);
            set => SetInt(Array2DCellWidthKey, Mathf.Min(Mathf.Max(value, BGEditorUtility.MinRowHeight), 200));
        }
        public static int Array2DCellHeight
        {
            get => Mathf.Min(Mathf.Max(GetInt(Array2DCellHeightKey), BGEditorUtility.MinRowHeight), 200);
            set => SetInt(Array2DCellHeightKey, Mathf.Min(Mathf.Max(value, BGEditorUtility.MinRowHeight), 200));
        }
        //================================================================================================
        //                                              Helpers
        //================================================================================================

        public static string GetString(string key) => Get(key, () => EditorPrefs.GetString(key));

        public static void SetString(string key, string value)
        {
            key2Value[key] = value;
            EditorPrefs.SetString(key, value);
        }

        private static bool GetBool(string key) => Get(key, () => EditorPrefs.GetBool(key));

        private static void SetBool(string key, bool value)
        {
            key2Value[key] = value;
            EditorPrefs.SetBool(key, value);
        }

        private static float GetFloat(string key) => Get(key, () => EditorPrefs.GetFloat(key));

        private static void SetFloat(string key, float value)
        {
            key2Value[key] = value;
            EditorPrefs.SetFloat(key, value);
        }

        private static int GetInt(string key) => Get(key, () => EditorPrefs.GetInt(key));

        private static void SetInt(string key, int value)
        {
            key2Value[key] = value;
            EditorPrefs.SetInt(key, value);
        }

        //wtf?
        /*
        private static void SetBool(string key, int value)
        {
            key2Value[key] = value;
            EditorPrefs.SetInt(key, value);
        }
        */

        private static Color GetColor(string key, Color defaultColor)
        {
            return Get(key, () =>
            {
                var value = EditorPrefs.GetString(key);
                if (string.IsNullOrEmpty(value)) return defaultColor;
                var tokens = value.Split('|');
                if (tokens.Length != 4) return defaultColor;
                return new Color(float.Parse(tokens[0]), float.Parse(tokens[1]), float.Parse(tokens[2]), float.Parse(tokens[3]));
            });
        }

        private static void SetColor(string key, Color value)
        {
            key2Value[key] = value;
            EditorPrefs.SetString(key, "" + value.r + '|' + value.g + '|' + value.b + '|' + value.a);
        }

        public static Vector2 GetVector2(string key) => GetVector2(key, Vector2.zero);
        public static Vector2 GetVector2(string key, Vector2 defaultValue)
        {
            return Get(key, () =>
            {
                var value = EditorPrefs.GetString(key);
                if (string.IsNullOrEmpty(value)) return defaultValue;
                var tokens = value.Split('|');
                if (tokens.Length != 2) return defaultValue;
                return new Vector2(float.Parse(tokens[0]), float.Parse(tokens[1]));
            });
        }

        public static void SetVector2(string key, Vector2 value)
        {
            key2Value[key] = value;
            EditorPrefs.SetString(key, "" + value.x + '|' + value.y);
        }

        private static T Get<T>(string key, Func<T> provider)
        {
            if (key2Value.TryGetValue(key, out var value)) return (T)value;
            var val = provider();
            key2Value[key] = val;
            return val;
        }

        public static void DeleteKey(string key)
        {
            key2Value.Remove(key);
            EditorPrefs.DeleteKey(key);
        }
    }
}