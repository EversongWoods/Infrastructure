/*
<copyright file="BGFieldHashtableValuesTable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldHashtableValuesTable : BGTableView<BGFieldHashtableValuesTable.Entry>, IDisposable
    {
        private readonly BGFieldHashtable field;
        private readonly BGEntity entity;
        private readonly List<Entry> data = new List<Entry>();
        private bool modified;

        private readonly BGHashtableFieldEditorA keyEditor;
        private readonly BGHashtableFieldEditorA valueEditor;

        public bool Modified => modified || keyEditor.Modified || valueEditor.Modified;

        public BGFieldHashtable Field => field;

        public BGEntity Entity => entity;

        private readonly BGPager<Entry> pager;

        public List<Entry> Data => data;

        public BGFieldHashtableValuesTable(BGEntity entity, BGFieldHashtable field) : base("Values", null)
        {
            this.entity = entity;
            this.field = field;
            UseScrollView = true;

            field.CreateKeyValueDelegates(out var keyDelegate, out var valueDelegate);

            keyEditor = GetEditor(keyDelegate, entry => entry.Key, (entry, v) => entry.Key = v);
            valueEditor = GetEditor(valueDelegate, entry => entry.Value, (entry, v) => entry.Value = v);

            pager = new BGPager<Entry>(() => BGUtil.IsEmpty(data) ? 0 : data.Count) { SizeGetter = () => 10, DisableGoButton = true };

            var hashtable = field[entity.Index];
            if (hashtable != null && hashtable.Count > 0)
                foreach (DictionaryEntry entry in hashtable)
                {
                    var entryKey = entry.Key;
                    var entryValue = entry.Value;
                    if (!BGFieldHashtable.IsSupported(keyDelegate, valueDelegate, entryKey, entryValue)) continue;

                    //valid data
                    data.Add(new Entry(entryKey, entryValue));
                }

            Provider = () =>
            {
                var list = pager.Filter(data);
                return list;
            };

            Add(new Column("Key")
            {
                GetWidth = () => 150,
                Gui = (val, context) => keyEditor.Gui(context, val)
            });

            Add(new Column("Value")
            {
                GetWidth = () => 150,
                Gui = (val, context) => valueEditor.Gui(context, val)
            });

            Add(new Column("D")
            {
                IsServiceColumn = true,
                GetWidth = () => BGEditorUtility.MinRowHeight,
                Gui = (val, context) =>
                {
                    if (!GUILayout.Button("", BGStyle.RemoveNullableLB, context.Options)) return;
                    modified = true;
                    data.Remove(val);
                    GUIUtility.ExitGUI();
                }
            });

            OnAdd = () =>
            {
                modified = true;
                var value = new Entry(NewValue(keyDelegate), NewValue(valueDelegate));
                data.Add(value);
            };
        }

        protected override void AdditionalHeader()
        {
            BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
            {
                pager.Gui();
                GUILayout.FlexibleSpace();
            });
        }
        
        private BGHashtableFieldEditorA GetEditor(BGField field, Func<Entry, object> getter, Action<Entry, object> setter)
        {
            var manager = BGFieldManagerA.GetManager(field.GetType(), true);
            return manager is BGFieldManagerA.PopupEditorI
                ? (BGHashtableFieldEditorA)new BGHashtableFieldEditorPopup(field, manager, getter, setter)
                : new BGHashtableFieldEditorInlined(field, manager, getter, setter);
        }


        public override void Dispose()
        {
            keyEditor.Dispose();
            valueEditor.Dispose();
        }

        private object NewValue(BGField field)
        {
            if (field.ValueType.IsValueType) return Activator.CreateInstance(field.ValueType);
            if (field.ValueType == typeof(string)) return "";

            try
            {
                return Activator.CreateInstance(field.ValueType);
            }
            catch
            {
                //no options here
                return null;
            }
        }


        public class Entry //: BGObjectI
        {
            // public BGId Id { get; private set; }

            public object Key;
            public object Value;

            public Entry(object key, object value)
            {
                Key = key;
                Value = value;
                // Id = BGId.NewId;
            }
        }
    }
}