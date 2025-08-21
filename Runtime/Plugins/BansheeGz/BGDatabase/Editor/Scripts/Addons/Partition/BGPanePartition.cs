/*
<copyright file="BGPanePartition.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPanePartition : BGAddonPane<BGAddonPartition>
    {
        private BGPartitionedMetaTable enabledMetasTable;
        private BGNotPartitionedMetaTable disabledMetasTable;

        protected override string Description => "This addon allows you to split database into several files. Manage your partitions at Database->DbPartition";

        protected override string HelpUrl => "http://www.Origine.com/BGDatabase/Addons/Partition/";

        private BGTabbedViewCompact tabbedView;
        private BGTabbedViewCompact hTabbedView;

        private BGScrollView.DefaultScrollView scrollView;

        public BGPanePartition() => UseScrollView = false;

        //================================================================================================
        //                                              Disable
        //================================================================================================
        protected override bool Disable()
        {
            var hPartitionMetaExist = Repo.HasMeta(BGAddonPartition.PartitionMetaName);
            var vPartitionMetaExist = Repo.HasMeta(BGAddonPartition.PartitionVerticalMetaName);
            if (hPartitionMetaExist || vPartitionMetaExist)
            {
                var tables = "";
                if (hPartitionMetaExist) tables += BGAddonPartition.PartitionMetaName;
                if (vPartitionMetaExist) tables += " " + BGAddonPartition.PartitionVerticalMetaName;
                if (!BGEditorUtility.Confirm($"Disabling this addon will remove partition table(s) ({tables})! Are you sure??? " +
                                             "Make sure to save database after disabling this addon!")) return false;
            }

            enabledMetasTable = null;
            return true;
        }
        //================================================================================================
        //                                              Gui
        //================================================================================================

        protected override void GuiEnabled(BGAddonPartition addon)
        {
            Init(addon);
            using (BGUsingEditor.DisableGUI(Application.isPlaying))
            {
                BGEditorUtility.Toggle(
                    new GUIContent("Disable temporarily" + (Application.isPlaying ? " (disabled in playmode)" : ""), "Disable addon without deleting partitioning table/fields"),
                    addon.DisableTemporarily, b => addon.DisableTemporarily = b);
            }

            tabbedView.Gui();
        }

        private void Init(BGAddonPartition addon)
        {
            if (tabbedView != null) return;

            //horizontal
            enabledMetasTable = new BGPartitionedMetaTable();
            disabledMetasTable = new BGNotPartitionedMetaTable();

            enabledMetasTable.OnRebuild += () => disabledMetasTable.Rebuild();
            disabledMetasTable.OnRebuild += () => enabledMetasTable.Rebuild();

            scrollView = new BGScrollView.DefaultScrollView(PartitionsTools, false, false);

            hTabbedView = new BGTabbedViewCompact(new[] { "Partitioned metas", "Non partitioned metas", "Tools" }, new BGView[]
            {
                enabledMetasTable,
                disabledMetasTable,
                scrollView
            })
            {
                ExpandHeight = true
            };

            //common
            tabbedView = new BGTabbedViewCompact(new[] { "Horizontal partitioning", "Vertical partitioning" }, new BGView[]
            {
                new DefaultView(() =>
                {
                    if (!ShowStatus(
                        BGAddonPartition.PartitionMetaName,
                        () => BGAddonPartition.CreatePartitionMeta(Repo),
                        () => BGAddonPartition.DeletePartitionMeta(Repo),
                        addon.DisableHorizontalTemporarily,
                        b => addon.DisableHorizontalTemporarily = b,
                        addon.DisableTemporarily
                    )) return;

                    hTabbedView.Gui();
                }),
                new DefaultView(() =>
                {
                    if (!ShowStatus(
                        BGAddonPartition.PartitionVerticalMetaName,
                        () =>
                        {
                            var structure = BGAddonPartition.CreatePartitionVerticalMetas(Repo);
                            //change button text
                            var nestedFieldId = structure.FieldNestedTables.Id;
                            if (!BGSettingsEditor.Model.Id2FieldConfig.TryGetValue(nestedFieldId, out var config))
                            {
                                config = new BGFieldConfigModel();
                                BGSettingsEditor.Model.Id2FieldConfig.Add(nestedFieldId, config);
                            }
                            config.BTMode = BGFieldConfigModel.BTModeEnum.Class;
                            config.BTProviderClass = typeof(BGButtonTextProviderNestedWithMetaReference).FullName;
                        },
                        () => BGAddonPartition.DeletePartitionVerticalMetas(Repo),
                        addon.DisableVerticalTemporarily,
                        b => addon.DisableVerticalTemporarily = b,
                        addon.DisableTemporarily
                    )) return;
                    BGEditorUtility.HelpBox($"Manage your partitions under 'Database->{BGAddonPartition.PartitionVerticalMetaName}'", MessageType.Info);
                }),
            })
            {
                ExpandHeight = true
            };
        }

        private bool ShowStatus(string metaName, Action enableAction, Action disableAction, bool disabledTemp, Action<bool> setDisableTempAction, bool disabledGlobal)
        {
            var status = "Ok.";
            var partitionMeta = BGRepo.I.GetMeta(metaName);
            if (partitionMeta == null) status = "Not enabled ";
            else if (disabledTemp || disabledGlobal) status = "Disabled temporarily ";
            else status += " " + partitionMeta.CountEntities + " partition(s) found";

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Status");
                BGEditorUtility.Label(status);
                if (partitionMeta == null)
                {
                    if (BGEditorUtility.Button("Enable")) enableAction();
                }
                else
                {
                    if (BGEditorUtility.Button("Disable") && BGEditorUtility.Confirm($"Disabling partitioning will remove {metaName} meta. Are you sure?" +
                                                                                     $" Alternatively you can disable partitioning temporarily")) disableAction();
                    if (!disabledGlobal)
                        BGEditorUtility.Toggle(new GUIContent("Disable temporarily", "Disable partitioning without deleting partitioning table/fields"),
                            disabledTemp, setDisableTempAction, null);
                }

                GUILayout.FlexibleSpace();
            });
            return partitionMeta != null;
        }


        private void PartitionsTools()
        {
            BGEditorUtility.TabPanel("Simple fields to nullable ones", () =>
            {
                BGEditorUtility.HelpBox($"This tool will convert all '{BGAddonPartition.PartitionFieldName}' fields types from simple types (int, short, byte)" +
                                        $"to their nullable counterparts (int?, short?, byte?). " +
                                        $"{Environment.NewLine} Data will also be converted (if it's valid, >=0) to keep existing references. " +
                                        $"{Environment.NewLine} Note, the nullable fields have different referencing contract, null means no partition and the value means partition's physical index",
                    MessageType.Info);
                if (BGEditorUtility.Button("Convert simple fields to nullable fields") && BGEditorUtility.Confirm("Are you sure?"))
                {
                    BGPartitionTools.SimpleToNullable();
                    enabledMetasTable.Rebuild();
                    disabledMetasTable.Rebuild();
                }
            });
            BGEditorUtility.TabPanel("Nullable fields to simple ones", () =>
            {
                BGEditorUtility.HelpBox($"This tool will convert all '{BGAddonPartition.PartitionFieldName}' fields types from nullable types (int?, short?, byte?)" +
                                        $"to their simple counterparts (int, short, byte). " +
                                        $"{Environment.NewLine} Data will also be converted (if it's valid, >=0) to keep existing references. " +
                                        $"{Environment.NewLine} Note, the simple fields have different referencing contract, 0 means no partition " +
                                        $"and any value bigger then 0 means partition's physical index - 1 (so value=1 referencing partition with index=0)",
                    MessageType.Info);
                if (BGEditorUtility.Button("Convert nullable fields to simple fields") && BGEditorUtility.Confirm("Are you sure?"))
                {
                    BGPartitionTools.NullableToSimple();
                    enabledMetasTable.Rebuild();
                    disabledMetasTable.Rebuild();
                }
            });
        }
    }
}