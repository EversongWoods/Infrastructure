/*
<copyright file="BGMergeSettingsMetaEditor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGMergeSettingsMetaEditor
    {
        private readonly BGMergeSettingsMeta settings;
        private readonly TreeViewSettings typesTree;

        public BGMergeSettingsMetaEditor(BGMergeSettingsMeta settings)
        {
            this.settings = settings;

            typesTree = new TreeViewSettings(settings, new BGTreeViewMeta.TreeConfig
            {
                IncludeFields = true
            })
            {
                UseScrollView = false
            };
        }

        public void Gui()
        {
            BGEditorUtility.Vertical(BGStyle.Pane, () =>
            {
                using (BGUsingEditor.LabelWidth(200))
                {
                    settings.Mode = (BGMergeModeEnum)EditorGUILayout.EnumPopup("Merge Mode", settings.Mode, BGStyle.Editor_MiniPopup);
                    using (BGUsingEditor.DisableGUI(settings.Mode == BGMergeModeEnum.Transfer))
                    {
                        settings.AddMissing = EditorGUILayout.Toggle("Add missing metas", settings.AddMissing, BGStyle.Editor_Toggle);
                        settings.RemoveOrphaned = EditorGUILayout.Toggle("Remove orphaned metas", settings.RemoveOrphaned, BGStyle.Editor_Toggle);
                        settings.UpdateMatching = EditorGUILayout.Toggle("Update matching metas", settings.UpdateMatching, BGStyle.Editor_Toggle);

                        BGEditorUtility.HelpBox("Merging metas is experimental feature and it can break the database.", MessageType.Warning);
                        using (BGUsingEditor.DisableGUI(!settings.HasAny))
                        {
                            typesTree.Gui();
                        }
                    }
                }
            });
        }


        private class TreeViewSettings : BGTreeViewMeta
        {
            private readonly BGMergeSettingsMeta settings;

            private GUIContent addCustomContent;
            private GUIContent removeCustomContent;
            private GUIContent includeFieldContent;
            private GUIContent includeMetaContent;

            public TreeViewSettings(BGMergeSettingsMeta settings, TreeConfig config) : base(config)
            {
                this.settings = settings;
            }

            protected override void ItemUi(BGMetaObject obj, GUIStyle guiStyle, bool isCurrent)
            {
                BGEditorUtility.Assign(ref addCustomContent,
                    () => new GUIContent("Create custom settings", "Create custom settings for this particular meta, which will override common settings"));

                BGEditorUtility.Assign(ref removeCustomContent,
                    () => new GUIContent("Remove custom settings", "Remove custom settings for this particular meta"));

                BGEditorUtility.Assign(ref includeFieldContent,
                    () => new GUIContent("Include", "Include or exclude this particular field to/from merging"));

                BGEditorUtility.Assign(ref includeMetaContent,
                    () => new GUIContent("Include", "Should this meta be included or not"));


                var styleNo = BGStyle.Cell;
                var styleIncluded = BGStyle.CellIncluded;
                if (obj is BGMetaEntity meta)
                {
                    //================================== meta
                    var style = settings.IsMetaIncluded(meta.Id) ? styleIncluded : styleNo;

                    GUILayout.Label("Meta [" + meta.DisplayName + "] " + meta.Name, style, GUILayout.ExpandWidth(true));

                    if (settings.Has(meta.Id))
                    {
                        var metaSettings = settings.GetSettings(meta.Id);

                        //custom settings
                        metaSettings.Included = GUILayout.Toggle(metaSettings.Included, includeMetaContent, BGStyle.CellToggle, GUILayout.Height(21));

                        if (GUILayout.Button(removeCustomContent, BGStyle.CellButton, GUILayout.Width(160)))
                        {
                            settings.Remove(meta.Id);
                            GUIUtility.ExitGUI();
                        }
                    }
                    else
                    {
                        //no settings
                        if (GUILayout.Button(addCustomContent, BGStyle.CellButton, GUILayout.Width(160)))
                        {
                            settings.Ensure(meta.Id);
                            GUIUtility.ExitGUI();
                        }
                    }
                }
                else
                {
                    //===================================  field
                    var field = (BGField)obj;
                    var style = settings.IsFieldIncluded(field) ? styleIncluded : styleNo;

                    GUILayout.Label("Field: [" + field.DisplayName + "] " + obj.Name, style, GUILayout.ExpandWidth(true));
                    if (settings.Has(field.MetaId))
                    {
                        var customSettings = settings.GetSettings(field.Meta.Id);

                        var value = customSettings.HasField(field.Id);
                        var newValue = GUILayout.Toggle(value, includeFieldContent, BGStyle.CellToggle, GUILayout.Width(100), GUILayout.Height(21));
                        if (newValue != value)
                        {
                            if (newValue) customSettings.AddField(field.Id);
                            else customSettings.RemoveField(field.Id);
                            GUIUtility.ExitGUI();
                        }
                    }
                }
            }
        }
    }
}