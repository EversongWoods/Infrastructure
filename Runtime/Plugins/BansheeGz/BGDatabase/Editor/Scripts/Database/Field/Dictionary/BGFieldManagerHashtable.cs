/*
<copyright file="BGFieldManagerHashtable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerHashtable : BGFieldManagerWithButtonA
    {
        private static bool regularTable = BGEditorPrefs.RegularWindowForHashtable;

        internal static bool RegularWindowForHashtable
        {
            get => regularTable;
            set
            {
                regularTable = value;
                BGEditorPrefs.RegularWindowForHashtable = value;
            }
        }

        private BGFieldHashtableValuesTable table;

        protected override string WindowKey => BGEditorPrefs.WindowPositionListKey;
        protected override Vector2 PopupSize => new Vector2(350, 300);

        public override AddHandler GetAddHandler() => new AddHandlerHashtable();

        public override string SettingsToString(BGField field)
        {
            var fieldTyped = (BGFieldHashtable)field;
            fieldTyped.CreateKeyValueDelegates(out var key, out var value);
            return "Key=" + key.ValueType + ", value=" + value.ValueType;
        }

        protected override string GetButtonText(BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            if (field.CustomStringFormatSupported) return BGUtil.ToString(field, entity.Index);

            var fieldTyped = (BGFieldHashtable)field;
            var value = fieldTyped[entity.Index];
            return GetButtonText(value);
        }

        private static string GetButtonText(Hashtable value)
        {
            if (value == null || value.Count == 0) return "no value";
            var builder = new StringBuilder($"[{value.Count}]: ");
            var counter = 0;
            foreach (DictionaryEntry entry in value)
            {
                if (counter != 0) builder.Append(" | ");
                builder.Append(entry.Key).Append("=").Append(entry.Value);
                if (counter++ >= 10) break;
            }

            if (value.Count > 10) builder.Append("...");
            return builder.ToString();
        }

        protected override bool HasValue(BGField field, BGEntity entity)
        {
            var value = ((BGFieldHashtable)field)[entity.Index];
            return value != null && value.Count > 0;
        }

        public override void Open(BGField field, BGEntity entity)
        {
            // this.field = field;
            base.Open(field, entity);

            if (!regularTable) DisposeTable();
        }

        protected override void Popup(BGField field, BGEntity entity)
        {
            if (!regularTable) base.Popup(field, entity);
            else
            {
                popup = HashtableWindow.Open(this, field, entity);
            }
        }

        protected override void PopupGui(BGEntity entity, BGField field)
        {
            if (table == null) table = new BGFieldHashtableValuesTable(this, entity, (BGFieldHashtable)field);
            table.Gui();
        }

        protected override void OnClose(EditorWindow window)
        {
            base.OnClose(window);
            if (table != null && table.Modified)
            {
                var field = table.Field;
                var entity = table.Entity;
                if (field != null && entity != null && !field.IsDeleted && !entity.IsDeleted)
                {
                    entityContext.SetLastUpdatedFieldId(field.Id);

                    var data = table.Data;
                    if (data == null || data.Count == 0) field.ClearValue(entity.Index);
                    else
                    {
                        var hashtable = new Hashtable();
                        foreach (var val in data)
                        {
                            if (val.Key == null || val.Value == null) continue;
                            hashtable[val.Key] = val.Value;
                        }

                        if (hashtable.Count == 0) field.ClearValue(entity.Index);
                        else field[entity.Index] = hashtable;
                    }
                }
            }

            DisposeTable();
        }

        private void DisposeTable()
        {
            if (table == null) return;
            table.Dispose();
            table = null;
        }

        public void CloseWindowSave()
        {
            if (popup != null)
            {
                popup.Close();
                DisposeTable();
            }
        }

        public void CloseWindowRevert()
        {
            if (popup != null)
            {
                if (popup is HashtableWindow hw) hw.manager = null;
                popup.Close();
                DisposeTable();
            }
        }

        internal void Reopen(BGFieldHashtable field, BGEntity entity)
        {
            if (popup != null) popup.Close();
            DisposeTable();
            Popup(field, entity);
        }

        private class AddHandlerHashtable : AddHandler
        {
            private BGFieldChooser keyChooser;
            private BGFieldChooser valueChooser;

            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                if (keyChooser == null)
                {
                    keyChooser = new BGFieldChooser(meta, BGFieldHashtable.IsFieldSupportedAsKey);
                    valueChooser = new BGFieldChooser(meta, BGFieldHashtable.IsFieldSupportedAsValue);
                }

                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("Key", 60);
                    keyChooser.Gui(null);
                });

                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("Value", 60);
                    valueChooser.Gui(null);
                });
            }

            public override void AddField(BGMetaEntity meta, string name, Type fieldType)
            {
                var repo = new BGRepo();
                var metaTemp = new BGMetaRow(repo, "m");

                new BGFieldHashtable(meta, name, GetField(metaTemp, "key", keyChooser), GetField(metaTemp, "value", valueChooser));
            }

            private static BGField GetField(BGMetaRow meta, string name, BGFieldChooser fieldChooser)
            {
                var keyType = fieldChooser.FieldType;
                if (keyType == null) throw new BGException("Please choose field type for a $!", name);

                if (fieldChooser.OnAddHandler != null) fieldChooser.OnAddHandler.AddField(meta, name, keyType);
                else BGUtil.Create<BGField>(keyType, false, meta, name);

                return meta.GetField(name);
            }
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]

        private class HashtableWindow : EditorWindow
        {
            private static HashtableWindow lastWindow;
            internal BGFieldManagerHashtable manager;
            private BGField field;
            private BGEntity entity;

            public static HashtableWindow Open(BGFieldManagerHashtable manager, BGField field, BGEntity entity)
            {
                if (lastWindow != null && HasOpenInstances<HashtableWindow>()) lastWindow.ReleaseMe();
                lastWindow = GetWindow<HashtableWindow>("BGDatabase: Hashtable");
                lastWindow.manager = manager;
                lastWindow.field = field;
                lastWindow.entity = entity;
                lastWindow.Show();
                return lastWindow;
            }

            private void OnGUI()
            {
                BGEditorUtility.WindowLayout(null, () =>
                {
                    if (manager == null) BGEditorUtility.HelpBox("Please re-open this window because the context was lost", MessageType.Error);
                    else manager.PopupGui(entity, field);
                });
            }

            private void OnDestroy() => ReleaseMe();

            private void ReleaseMe()
            {
                manager?.OnClose(lastWindow);
                manager = null;
                field = null;
                entity = null;
                lastWindow = null;
            }
        }
    }
}