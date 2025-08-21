/*
<copyright file="BGPaneMeta.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGPaneMeta : BGVerticalPane
    {
        protected const int LabelWidth = 70;
        protected readonly BGMetaEntity Meta;

        // protected virtual bool DuplicateSupported => true;

        public MetaStructureI MetaStructure;

        public BGPaneMeta(BGMetaEntity meta)
        {
            Meta = meta;
            UseScrollView = true;
            Add(new DefaultView(() =>
            {
                var deltaEnabled = BGDeltaManager.Ok;
                if (deltaEnabled) BGEditorUtility.HelpBox("Database structure can not be changed when delta mode is on", MessageType.Info);
                GUI.enabled = !deltaEnabled;

                ShowId(meta);

                using (BGUsingEditor.DisableGUI(meta.System || !string.IsNullOrEmpty(meta.Addon))) EditMetaName(meta, ShowAfterName);
            }));
        }

        public virtual void ShowAfterName()
        {
        }

        public static void ShowId(BGMetaObject meta)
        {
            using (BGUsingEditor.LabelWidth(LabelWidth))
            {
                EditorGUILayout.TextField("Id", "" + meta.Id, BGStyle.Editor_textField);
            }
        }

        public static void EditMetaName(BGMetaObject meta, Action postNameAction = null)
        {
            var newMetaName = "";
            using (BGUsingEditor.LabelWidth(LabelWidth))
            {
                BGEditorUtility.Horizontal(() =>
                {
                    newMetaName = EditorGUILayout.DelayedTextField("Name", meta.Name, BGStyle.Editor_textField);
                    postNameAction?.Invoke();
                });
            }

            if (!string.Equals(newMetaName, meta.Name))
            {
                //change name
                var error = BGMetaObject.CheckName(newMetaName);
                if (error == null) error = BGUtil.CheckNameForNewMetaObject(newMetaName);
                if (error == null)
                {
                    try
                    {
                        BGRepo.I.ErrorIfMetaNameIsNotUnique(newMetaName);
                    }
                    catch (Exception e)
                    {
                        error = e.Message ?? "Meta/view with name " + newMetaName + " already exists";
                    }
                }

                if (error == null && meta is BGMetaEntity table) error = CheckMetaNameCaseInsensitive(newMetaName, table);

                if (error == null) meta.Name = newMetaName;
                else
                {
                    GUIUtility.keyboardControl = 0; //refresh
                    BGEditorUtility.Exit("Error: $", error);
                }
            }
        }

        public static string CheckMetaNameCaseInsensitive(string name, BGMetaEntity metaToIgnore = null)
        {
            if (!BGEditorPrefs.CaseInsensitiveCheck || string.IsNullOrEmpty(name)) return null;
            var count = BGRepo.I.CountMeta;
            for (var i = 0; i < count; i++)
            {
                var meta = BGRepo.I.GetMeta(i);
                if (metaToIgnore != null && Equals(metaToIgnore, meta)) continue;
                if (string.Equals(name, meta.Name, StringComparison.InvariantCultureIgnoreCase) && !string.Equals(name, meta.Name, StringComparison.InvariantCulture))
                    return "Meta name [" + name + "] collide with existing meta name [" + meta.Name + "] (case-insensitive). You can turn off case-insensitive check at Settings->Preferences";
            }

            return null;
        }

        public interface MetaStructureI
        {
            void UpdateTree();
            BGMetaEntity Current { set; }
        }
    }
}