using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public class BGSearchAnywhereWindow : EditorWindow
    {
        private string filter;
        private bool skipIds;
        private bool skipNames;
        private bool skipNonStringFields;
        private bool skipRelationFields;
        private bool caseSensitive;

        //non serializable
        private static readonly BGSearchAnywhereResult result = new BGSearchAnywhereResult();

        public bool HasSettings => skipIds || skipNames || skipNonStringFields || skipRelationFields;

        public static void Open()
        {
            var window = GetWindow<BGSearchAnywhereWindow>();
            window.titleContent = new GUIContent("Search anywhere");
            window.Show();
        }

        private void OnGUI()
        {
            try
            {
                BGEditorUtility.UniformStyle(() =>
                {
                    BGEditorUtility.TabPanel("BGDatabase: Search anywhere", () =>
                    {
                        BGEditorUtility.Horizontal(() =>
                        {
                            using (BGUsingEditor.LabelWidth(40))
                            {
                                BGEditorUtility.TextField(new GUIContent("Filter"), filter, v => filter = v, GUILayout.Width(200));
                            }

                            if (GUILayout.Button("", HasSettings ? BGStyle.SettingsRed : BGStyle.Settings)) OpenSettings();
                            using (BGUsingEditor.DisableGUI(string.IsNullOrEmpty(filter)))
                            {
                                if (BGEditorUtility.Button("Search >>")) 
                                    result.Search(new BGSearchAnywhereResult.SearchRequest(filter,caseSensitive, skipIds, skipNames, skipNonStringFields, skipRelationFields));
                            }

                            GUILayout.FlexibleSpace();
                        });
                    });
                    result.Gui();
                });
            }
            catch (ExitGUIException)
            {
                Repaint();
                throw;
            }
        }

        private void OpenSettings()
        {
            BGPopup.Popup("Filter settings", 400, 200, popup =>
            {
                BGEditorUtility.TabPanel("Fields", () =>
                {

                    BGEditorUtility.EditorToggle("Skip Ids", skipIds, v => skipIds = v);
                    BGEditorUtility.EditorToggle("Skip Names", skipNames, v => skipNames = v);
                    BGEditorUtility.EditorToggle("Skip Non String Fields", skipNonStringFields, v => skipNonStringFields = v);
                    BGEditorUtility.EditorToggle("Skip Relations", skipRelationFields, v => skipRelationFields = v);
                });
                BGEditorUtility.TabPanel("Misc", () =>
                {
                    BGEditorUtility.EditorToggle("Case sensitive", caseSensitive, v => caseSensitive = v);
                });
            });
        }
    }
}