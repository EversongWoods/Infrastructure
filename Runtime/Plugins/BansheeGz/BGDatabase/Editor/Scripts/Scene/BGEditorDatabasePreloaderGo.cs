/*
<copyright file="BGEditorDatabasePreloaderGo.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [CustomEditor(typeof(BGDatabasePreloaderGo), true)]
    public class BGEditorDatabasePreloaderGo : UnityEditor.Editor
    {
        private BGDatabasePreloaderGo preloader;

        private MetaSettingsTable metaTable;
        private KeySettingsTable keyTable;
        private IndexSettingsTable indexTable;
        private ReverseRelationSettingsTable reverseRelationsTable;
        private bool showHelp;

        protected virtual void OnEnable()
        {
            preloader = (BGDatabasePreloaderGo)target;
            metaTable = new MetaSettingsTable(preloader);
            keyTable = new KeySettingsTable(preloader);
            indexTable = new IndexSettingsTable(preloader);
            reverseRelationsTable = new ReverseRelationSettingsTable(preloader);
        }

        public override void OnInspectorGUI()
        {
            //the hack starts here
            if (preloader.PrintLoadingTime && !EditorApplication.isPlaying && EditorApplication.isPlayingOrWillChangePlaymode)
            {
                //we need to skip it otherwise database will be loaded before BGDatabasePreloaderGo.Awake is called!
                BGEditorUtility.UniformStyle(() => BGEditorUtility.Label("Entering playmode, please, wait..."));
                return;
            }

            if (!BGRepo.DefaultRepoLoaded) BGRepo.Load();
            BGEditorUtility.UniformStyle(() =>
            {
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.HelpBox("Loads the database and optionally initialize keys/indexes", MessageType.Info);
                    if (GUILayout.Button(showHelp ? "Hide help" : "Show help", BGStyle.Button, GUILayout.ExpandHeight(true))) showHelp = !showHelp;
                });

                if (showHelp)
                {
                    GUILayout.TextArea("1) ID key (system key) - is internal data structure, used for retrieving a row by it's ID. This key is also used by relational fields to retrieve" +
                                       " related row(s)." + Environment.NewLine +
                                       "2) Name key (system key) - is a internal data structure, used for retrieving a row by it's name" + Environment.NewLine +
                                       "3) User-defined keys - are the keys, created by a user (under Configuration->TableName->Keys)" + Environment.NewLine +
                                       "4) User-defined indexes - are the indexes, created by a user (under Configuration->TableName->Indexes)" + Environment.NewLine +
                                       "5) Reverse relation key - is the key, which is used to get the list of entities, referencing particular row, i.e. in reverse relation direction." +
                                       Environment.NewLine + Environment.NewLine +
                                       "All keys, used by database internally are initialized automatically. " +
                                       "Select keys/indexes only if you use them",
                        BGStyle.Editor_textArea, GUILayout.ExpandHeight(true));
                }


                if (!BGRepo.Ok) BGEditorUtility.HelpBox("Database is not loaded properly!", MessageType.Error);
                else
                {
                    BGEditorUtility.EditorToggle(new GUIContent("Do not initialize keys/indexes", "Load database but skip keys and indexes"),
                        preloader.DoNotInitializeKeys, v =>
                        {
                            RecordUndo(preloader, "DoNotInitializeKeys changed");
                            preloader.DoNotInitializeKeys = v;
                        });
                    BGEditorUtility.EditorToggle(
                        new GUIContent("Print loading time",
                            "Measure database loading period and print result to the console." +
                            "To get the accurate result:" + Environment.NewLine +
                            "1) Make sure the database is not accessed before this script Awake method is executed" + Environment.NewLine +
                            "2) Do not select GameObjects with database components (like data binders or MonoBehaviour classes) in the Inspector " + Environment.NewLine +
                            "3) In some rare cases you need to close BGDatabase window- otherwise it may load the database before Awake method is called"),
                        preloader.PrintLoadingTime, v =>
                        {
                            RecordUndo(preloader, "PrintLoadingTime changed");
                            preloader.PrintLoadingTime = v;
                        });

                    BGEditorUtility.TabPanel("Keys and indexes", () =>
                    {
                        using (BGUsingEditor.DisableGUI(preloader.DoNotInitializeKeys))
                        {
                            if (GUILayout.Button("System keys", BGStyle.Button)) BGPopup.Popup("System keys", 400, 340, popup => metaTable.Gui());
                            if (GUILayout.Button("User-defined keys", BGStyle.Button)) BGPopup.Popup("User-defined keys", 600, 340, popup => keyTable.Gui());
                            if (GUILayout.Button("User-defined indexes", BGStyle.Button)) BGPopup.Popup("User-defined indexes", 500, 340, popup => indexTable.Gui());
                            if (GUILayout.Button("Reverse relations keys", BGStyle.Button)) BGPopup.Popup("Reverse relations keys", 500, 340, popup => reverseRelationsTable.Gui());
                        }
                    });
                }
            });
        }

        private static void RecordUndo(BGDatabasePreloaderGo preloader, string reason)
        {
            //cleanup
            var metaSettings = new List<BGDatabasePreloaderGo.PreloaderMetaSetting>(preloader.TableSettings);
            foreach (var setting in metaSettings)
                if (setting.Meta == null && BGId.TryParse(setting.MetaId, out var metaId))
                    preloader.RemoveMetaSetting(metaId);

            var keys = preloader.Keys;
            for (var i = keys.Count - 1; i >= 0; i--)
                if (keys[i].Key == null)
                    keys.RemoveAt(i);

            var indexes = preloader.Indexes;
            for (var i = indexes.Count - 1; i >= 0; i--)
                if (indexes[i].Index == null)
                    indexes.RemoveAt(i);

            var reverseRelations = preloader.ReverseRelations;
            for (var i = reverseRelations.Count - 1; i >= 0; i--)
                if (!(reverseRelations[i].Field is BGAbstractRelationI))
                    reverseRelations.RemoveAt(i);

            Undo.RecordObject(preloader, reason);
        }

        private abstract class TableWithPager<T> : BGTableView<T>
        {
            private readonly BGPager<T> pager;
            protected abstract int Total { get; }
            protected abstract List<T> Data { get; }

            public TableWithPager(string name) : base(name, null)
            {
                UseScrollView = true;

                pager = new BGPager<T>(() => Total) { SizeGetter = () => 10, DisableGoButton = true };
                Provider = () => pager.Filter(Data);
            }

            protected override void AdditionalHeader()
            {
                BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
                {
                    pager.Gui();
                    GUILayout.FlexibleSpace();
                });
            }
        }

        private class MetaSettingsTable : TableWithPager<Tuple<BGMetaEntity, BGDatabasePreloaderGo.PreloaderMetaSetting>>
        {
            private readonly BGDatabasePreloaderGo preloader;
            private readonly List<Tuple<BGMetaEntity, BGDatabasePreloaderGo.PreloaderMetaSetting>> data = new List<Tuple<BGMetaEntity, BGDatabasePreloaderGo.PreloaderMetaSetting>>();

            protected override List<Tuple<BGMetaEntity, BGDatabasePreloaderGo.PreloaderMetaSetting>> Data
            {
                get
                {
                    data.Clear();
                    BGRepo.I.ForEachMeta(meta => data.Add(Tuple.Create(meta, preloader.GetMetaSetting(meta.Id))));
                    return data;
                }
            }

            protected override int Total => BGRepo.I.CountMeta;

            public MetaSettingsTable(BGDatabasePreloaderGo preloader) : base("Meta settings")
            {
                this.preloader = preloader;
                Add(new ColumnString("Meta name", tuple => tuple.Item1.Name)
                {
                    GetWidth = () => 200,
                });
                const float boolWidth = 90;
                Add(new ColumnBool("Init ID key", tuple =>
                {
                    if (preloader.IsUsedByRelations(tuple.Item1)) return true;
                    return tuple.Item2 != null && tuple.Item2.IdIndex;
                }, (tuple, newValue) =>
                {
                    RecordUndo(preloader, "meta settings change");
                    var (meta, setting) = tuple;
                    if (newValue)
                    {
                        if (setting != null) setting.IdIndex = true;
                        else preloader.AddMetaSetting(meta).IdIndex = true;
                    }
                    else
                    {
                        if (setting != null)
                        {
                            setting.IdIndex = false;
                            if (!setting.IdIndex && !setting.NameIndex) preloader.RemoveMetaSetting(meta.Id);
                        }
                    }
                })
                {
                    GetWidth = () => boolWidth,
                    IsDisabled = tuple => preloader.IsUsedByRelations(tuple.Item1)
                });
                Add(new ColumnBool("Init Name key", tuple => tuple.Item2 != null && tuple.Item2.NameIndex, (tuple, newValue) =>
                {
                    RecordUndo(preloader, "meta settings change");
                    var (meta, setting) = tuple;
                    if (newValue)
                    {
                        if (setting != null) setting.NameIndex = true;
                        else preloader.AddMetaSetting(meta).NameIndex = true;
                    }
                    else
                    {
                        if (setting != null)
                        {
                            setting.NameIndex = false;
                            if (!setting.IdIndex && !setting.NameIndex) preloader.RemoveMetaSetting(meta.Id);
                        }
                    }
                })
                {
                    GetWidth = () => boolWidth,
                });
            }
        }

        private class KeySettingsTable : TableWithPager<BGKey>
        {
            private readonly List<BGKey> keys = new List<BGKey>();

            public KeySettingsTable(BGDatabasePreloaderGo preloader) : base("Keys settings")
            {
                BGRepo.I.ForEachMeta(meta => meta.ForEachKey(key => keys.Add(key)));

                Add(new ColumnString("Key name", key => key.FullName)
                {
                    GetWidth = () => 300,
                });
                const float boolWidth = 90;
                Add(new ColumnBool("Do not init", key => preloader.GetKeySetting(key.Id) == null, (key, newValue) =>
                {
                    RecordUndo(preloader, "change key setting");
                    preloader.RemoveKeySetting(key.Id);
                })
                {
                    GetWidth = () => boolWidth,
                });
                Add(new ColumnBool("Init full key", key =>
                {
                    var keySetting = preloader.GetKeySetting(key.Id);
                    return keySetting != null && !keySetting.IncludePartialKeys;
                }, (key, newValue) =>
                {
                    RecordUndo(preloader, "change key setting");
                    var setting = preloader.GetKeySetting(key.Id) ?? preloader.AddKeySetting(key);
                    setting.IncludePartialKeys = false;
                })
                {
                    GetWidth = () => boolWidth,
                });
                Add(new ColumnBool("Init all keys", key =>
                {
                    var keySetting = preloader.GetKeySetting(key.Id);
                    return keySetting != null && keySetting.IncludePartialKeys;
                }, (key, newValue) =>
                {
                    RecordUndo(preloader, "change key setting");
                    var setting = preloader.GetKeySetting(key.Id) ?? preloader.AddKeySetting(key);
                    setting.IncludePartialKeys = true;
                })
                {
                    GetWidth = () => boolWidth,
                });
            }

            protected override int Total => keys.Count;
            protected override List<BGKey> Data => keys;
        }

        private class IndexSettingsTable : TableWithPager<BGIndex>
        {
            private readonly List<BGIndex> indexes = new List<BGIndex>();

            public IndexSettingsTable(BGDatabasePreloaderGo preloader) : base("Indexes settings")
            {
                BGRepo.I.ForEachMeta(meta => meta.ForEachIndex(index => indexes.Add(index)));

                Add(new ColumnString("Index name", index => index.FullName)
                {
                    GetWidth = () => 300,
                });
                const float boolWidth = 90;
                Add(new ColumnBool("Init", index => preloader.GetIndexSetting(index.Id) != null, (index, newValue) =>
                {
                    RecordUndo(preloader, "change index setting");
                    if (newValue) preloader.AddIndexSetting(index);
                    else preloader.RemoveIndexSetting(index.Id);
                })
                {
                    GetWidth = () => boolWidth,
                });
            }

            protected override int Total => indexes.Count;
            protected override List<BGIndex> Data => indexes;
        }

        private class ReverseRelationSettingsTable : TableWithPager<BGField>
        {
            private readonly List<BGField> relations = new List<BGField>();

            public ReverseRelationSettingsTable(BGDatabasePreloaderGo preloader) : base("Reverse relations settings")
            {
                BGRepo.I.ForEachMeta(meta => meta.ForEachField(index => relations.Add(index), field => field is BGAbstractRelationI));

                Add(new ColumnString("Relation name", key => key.FullName)
                {
                    GetWidth = () => 300,
                });
                const float boolWidth = 90;
                Add(new ColumnBool("Init", relation =>
                {
                    if (preloader.IsUsedByNestedMeta(relation)) return true;
                    return preloader.GetReverseRelationSetting(relation.Id) != null;
                }, (relation, newValue) =>
                {
                    RecordUndo(preloader, "change relations setting");
                    if (newValue) preloader.AddReverseRelationSetting(relation);
                    else preloader.RemoveReverseRelationSetting(relation.Id);
                })
                {
                    GetWidth = () => boolWidth,
                    IsDisabled = preloader.IsUsedByNestedMeta
                });
            }

            protected override int Total => relations.Count;
            protected override List<BGField> Data => relations;
        }
    }
}