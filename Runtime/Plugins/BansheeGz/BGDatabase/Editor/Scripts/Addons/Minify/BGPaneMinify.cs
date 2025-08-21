using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneMinify : BGAddonPane<BGAddonMinify>
    {
        private BGTabbedViewCompact tabbedView;
        private BGAddonMinifySettingsTable table;

        protected override string Description => "Addon removes table/fields from database on player build event and restore the full database after build is complete";
        protected override string HelpUrl => "www.Origine.com/BGDatabase/Addons/Minify/";

        protected override void GuiEnabled(BGAddonMinify addon)
        {
            if (tabbedView == null)
            {
                table = new BGAddonMinifySettingsTable(addon);
                tabbedView = new BGTabbedViewCompact(new[] { "Tables/fields config", "Misc" },
                    new BGView[]
                    {
                        new DefaultView(() =>
                        {
                            BGEditorUtility.Toggle(new GUIContent("Metas are excluded by default", "Toggle on to exclude all metas by default"),
                                addon.Settings.MetasExcludedByDefault, value =>
                                {
                                    addon.Settings.SetMetasExcludedByDefault(value);
                                    addon.FireChange();
                                });

                            table.Gui();
                        }),
                        new DefaultView(() =>
                        {
                            EditorGUILayout.SelectableLabel("Backup folder: " + BGAddonMinifyWorker.TempFolder);
                            BGEditorUtility.Toggle(new GUIContent("Disable temporarily", "Completely disable this add-on without losing settings"), addon.DisableTemporarily, b => addon.DisableTemporarily = b);
                            BGEditorUtility.Toggle(new GUIContent("Emulate build runtime in play mode", "When you run the game in Editor, disabled tables/fields will be removed just like in build"), 
                                addon.EmulateBuild, b => addon.EmulateBuild = b);
                        }),
                    }
                )
                {
                    ExpandHeight = true
                };
            }

            GUILayout.Space(4);
            tabbedView.Gui();
        }
    }
}