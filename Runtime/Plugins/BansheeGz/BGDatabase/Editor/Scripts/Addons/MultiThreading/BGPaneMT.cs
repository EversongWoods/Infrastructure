/*
<copyright file="BGPaneMT.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneMT : BGAddonPane<BGAddonMT>
    {
        private const string DefaultRepoDnaGenerator = "Origine.BGDatabase.Editor.BGMTGenerator";

        protected override string Description => "Multithreading addon creates data environment, which can be safely accessed from multiple threads simultaneously. " +
                                                 "Some alternatives are available, please read addon's documentation before using it.";

        protected override string HelpUrl => "http://www.Origine.com/BGDatabase/Addons/Multithreading/";

        private BGTabbedView tabbed;
        private BGMergeSettingsEntityEditor mergeSettingsEditor;

        public BGPaneMT()
        {
            UseScrollView = false;
        }

        protected override bool Disable()
        {
            if (mergeSettingsEditor != null)
            {
                var addon = Repo.Addons.Get<BGAddonMT>();
                if (addon?.MergeSettings != null)
                {
                    addon.MergeSettings.ForEachSetting(settings => settings.OnChange -= SettingsChanged);
                    addon.MergeSettings.ForEachSetting(settings => settings.OnChange -= SettingsChanged);
                }
            }

            tabbed = null;
            return true;
        }

        protected override void GuiEnabled(BGAddonMT addon)
        {
            if (tabbed == null)
            {
                var metaTable = new MetaTable(addon);
                // var scrollView = new BGScrollView.DefaultScrollView(() => metaTable.Gui());

                tabbed = new BGTabbedViewCompact(new[] { "General", "Meta List", "Code Generation", "Merge" }, new[]
                {
                    new DefaultView(() =>
                    {
                        addon.MultithreadedUpdates =
                            EditorGUILayout.Toggle(
                                new GUIContent("Multi-threaded updates", "Allow updates to be run on multiple threads. Turning this on will speed up updates but make Lost updates possible"),
                                addon.MultithreadedUpdates, BGStyle.Editor_Toggle);
                    }),
                    new DefaultView(() =>
                    {
                        BGEditorUtility.HelpBox("Mark metas you want to include to multi-threaded environment", MessageType.Info);
                        BGEditorUtility.Vertical(() =>
                        {
                            metaTable.Gui();    
                        }, GUILayout.ExpandHeight(true));
                    }),
                    new DefaultView(CodeGen),
                    new DefaultView(() => Merge(addon))
                })
                {
                    ExpandHeight = true
                };
            }

            tabbed.Gui();
        }

        private void Merge(BGAddonMT addon)
        {
            addon.MergeOnSave =
                EditorGUILayout.Toggle(
                    new GUIContent("Merge on save", "Should the changes from multi-threaded environment be auto-merged to main database before saving the game with SaveLoad add-on"),
                    addon.MergeOnSave, BGStyle.Editor_Toggle);

            if (mergeSettingsEditor == null)
            {
                var mergeSettings = Repo.Addons.Get<BGAddonMT>().MergeSettings;
                mergeSettingsEditor = new BGMergeSettingsEntityEditor(mergeSettings, meta => addon.HasMeta(meta.Id), field => BGMTFieldFactory.IsSupported(BGReplacementUtils.GetFieldType(field)))
                {
                    TypesTree =
                    {
                        UseScrollView = true,
                        HeightProvider = ()=> BGRepoWindow.Instance.SplitPaneHeight - BGEditorUtility.MinRowHeight * 10
                    }
                };
                mergeSettings.ForEachSetting(settings => settings.OnChange += SettingsChanged);
                mergeSettings.ForEachSetting(settings => settings.OnChange += SettingsChanged);
            }

            mergeSettingsEditor.Gui();
        }

        private void CodeGen()
        {
            var model = BGSettingsEditor.Model.CodeGenMT;
            BGPaneSettingsCodeGen.EditSettings("Multi-Threading classes", model, () =>
            {
                BGPaneSettingsCodeGen.EditSourceFile(model.SourceFile, s => model.SourceFile = s);
            }, () =>
            {
                if (string.Equals(model.GeneratorClass, DefaultRepoDnaGenerator)) return;
                model.GeneratorClass = DefaultRepoDnaGenerator;
                BGSettingsEditor.FireChange();
            }, () =>
            {
                if(BGEditorUtility.Button(new GUIContent("Help", "Open add-on docs in your browser "))) 
                    Application.OpenURL("https://www.Origine.com/BGDatabase/Addons/Multithreading");
            });
        }

        private void SettingsChanged()
        {
            Repo.Events.FireAnyChange();
        }

        private class MetaTable : BGTableView<BGMetaEntity>
        {
            public MetaTable(BGAddonMT addon) : base("Meta List", null)
            {
                HeightProvider = () => BGRepoWindow.Instance.SplitPaneHeight - BGEditorUtility.MinRowHeight * 5;
                var list = new List<BGMetaEntity>();
                BGRepo.I.ForEachMeta(metaEntity => list.Add(metaEntity));
                Provider = () => list;

                Add(new ColumnString("Name", meta => meta.Name)
                {
                    GetWidth = () => 300
                });

                Add(new ColumnBool("Include", meta => addon.HasMeta(meta.Id), (meta, value) =>
                {
                    if (value) addon.AddMeta(meta.Id);
                    else addon.RemoveMeta(meta.Id);
                    addon.FireChange();
                })
                {
                    GetWidth = () => 100
                });
            }
        }
    }
}