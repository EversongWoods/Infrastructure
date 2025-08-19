/*
<copyright file="BGPanePartition.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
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

        protected override string Description => "This addon allows you to split database into several files.";

        protected override string HelpUrl => "http://www.Origine.com/BGDatabase/Addons/Partition/";

        public BGPanePartition()
        {
            enabledMetasTable = new BGPartitionedMetaTable();
            disabledMetasTable = new BGNotPartitionedMetaTable();

            enabledMetasTable.OnRebuild += () => disabledMetasTable.Rebuild();
            disabledMetasTable.OnRebuild += () => enabledMetasTable.Rebuild();
        }

        //================================================================================================
        //                                              Disable
        //================================================================================================
        protected override bool Disable()
        {
            if (!BGEditorUtility.Confirm("Disabling this addon will remove partition meta '" + BGAddonPartition.PartitionMetaName + "'! Are you sure??? " +
                                         "Make sure to save database after disabling this addon!")) return false;

            enabledMetasTable = null;
            return true;
        }
        //================================================================================================
        //                                              Gui
        //================================================================================================

        protected override void GuiEnabled(BGAddonPartition addon)
        {
            BGEditorUtility.HelpBox("Manage your partitions at Database->DbPartition", MessageType.Info);

            Action fixAction = null;
            var error = false;
            var status = "Ok.";
            var partitionMeta = BGRepo.I.GetMeta(BGAddonPartition.PartitionMetaName);
            if (partitionMeta == null)
            {
                error = true;
                status = "Partition meta not found. The meta name is " + BGAddonPartition.PartitionMetaName;
                fixAction = () =>
                {
                    if (GUILayout.Button("Create (fix)")) BGAddonPartition.CreatePartitionMeta(Repo);
                };
            }
            // else if (partitionMeta.CountEntities == 0) status = "No partition was created. The meta name is " + BGAddonPartition.PartitionMetaName;
            else status += " " + partitionMeta.CountEntities + " partition(s) found";

            using (BGUsingEditor.DisableGUI(Application.isPlaying))
            {
                BGEditorUtility.Toggle(
                    new GUIContent("Disable temporarily" + (Application.isPlaying ? " (disabled in playmode)" : ""), "Disable addon without deleting partitioning table/fields"),
                    addon.DisableTemporarily, b => addon.DisableTemporarily = b);
            }

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Status");
                BGEditorUtility.Label(status);
                fixAction?.Invoke();
                GUILayout.FlexibleSpace();
            });
            if (error) return;
            enabledMetasTable.Gui();
            GUILayout.Space(8);
            disabledMetasTable.Gui();
        }
    }
}