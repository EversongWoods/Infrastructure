/*
<copyright file="BGPaneSettingsEnums.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneSettingsEnums : BGVerticalPane, BGSettingsViewI
    {
        public const string PaneName = "Enumerations";
        public int Order => 20;
        public string Name => PaneName;

        private bool groupByEnumType;

        public BGPaneSettingsEnums()
        {
            UseScrollView = true;
            Add(new DefaultView(() =>
            {
                BGEditorUtility.HelpBox("This tool provide utility for mapping enum type names to resolve conflicts and overall statistics of using enum fields in database." +
                                        "[WARNING] Once the conflict is resolved- click on 'Clear the mappings' and 'Save repo' buttons.", MessageType.Info);
            }));

            var statTable = new StatisticsTable();
            // var statScroll = new BGScrollView.DefaultScrollView(statTable.Gui, false, false);

            var statEnumTable = new StatisticsTableByEnum();
            // var statEnumScroll = new BGScrollView.DefaultScrollView(statEnumTable.Gui, false, false);

            var mappingTable = new MappingTable();
            // var mappingScroll = new BGScrollView.DefaultScrollView(mappingTable.Gui, false, false);

            var tabbed = new BGTabbedViewCompact(new[] { "Type names mapping", "Statistics" }, new BGView[]
            {
                new DefaultView(() =>
                {
                    BGEditorUtility.Horizontal(BGStyle.TableBack, () =>
                    {
                        if (BGEditorUtility.Button(new GUIContent("Help", "Open help page about changing enum type in your browser"))) 
                            Application.OpenURL("https://www.Origine.com/BGDatabase/SupportedFields/guide_change_enum_type.html");
                        
                        using (BGUsingEditor.DisableGUI(mappingTable.MappingData?.items?.Count==0))
                        {
                            BGEditorUtility.Label("Once the conflict is solved- press on both buttons->");
                            if (BGEditorUtility.Button("Clear the mappings"))
                            {
                                var data = new MappingData();
                                Data = data;
                                mappingTable.MappingData = data;
                            }
                        }

                        if (BGEditorUtility.Button("Save repo")) BGRepoWindow.Instance.SaveRepo();
                        GUILayout.FlexibleSpace();
                    });
                    mappingTable.Gui();
                }),
                new DefaultView(() =>
                {
                    if (!BGRepo.Ok) BGEditorUtility.HelpBox("Database is not loaded", MessageType.Error);
                    else
                    {
                        BGEditorUtility.Toggle("Group by enum type", groupByEnumType, b => groupByEnumType = b);
                        if (groupByEnumType) statEnumTable.Gui();
                        else statTable.Gui();
                    }
                }),
            }) { ExpandHeight = true };

            Add(tabbed);

            Add(new DefaultView(() =>
            {
                //spacer hack
                GUILayout.Space(44);
            }));
        }

        internal static MappingData Data
        {
            get
            {
                var jsonMap = BGEditorPrefs.EnumsMap;
                return string.IsNullOrEmpty(jsonMap) ? new MappingData() : JsonUtility.FromJson<MappingData>(jsonMap);
            }
            private set => BGEditorPrefs.EnumsMap = value == null ? null : JsonUtility.ToJson(value);
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        internal class MappingData
        {
            public List<MappingItem> items = new List<MappingItem>();
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        internal class MappingItem
        {
            public string OldType;
            public string NewType;
        }

        private class MappingTable : BGTableView<MappingItem>
        {
            private float oldWidth = 200;
            private float newWidth = 200;

            public MappingData MappingData { get; set; }

            public MappingTable() : base(null, null)
            {
                MappingData = Data;
                Provider = () => MappingData.items;

                OnAdd = () => MappingData.items.Add(new MappingItem());

                Add(new ColumnString("Old type name", item => item.OldType, (item, s) =>
                {
                    item.OldType = s;
                    Data = MappingData;
                })
                {
                    GetWidth = () => oldWidth,
                    SetWidth = w => oldWidth = w,
                });
                Add(new TypeColumn("Old type", item => item.OldType));
                Add(new ColumnString("New type name", item => item.NewType, (item, s) =>
                {
                    item.NewType = s;
                    Data = MappingData;
                })
                {
                    GetWidth = () => newWidth,
                    SetWidth = w => newWidth = w,
                });
                Add(new TypeColumn("New type", item => item.NewType));

                Add(new ColumnWithButton("D", () => BGStyle.ButtonDelete, item => "", item =>
                {
                    MappingData.items.RemoveAt(CurrentRow);
                    Data = MappingData;
                })
                {
                    IsServiceColumn = true,
                    GetWidth = () => BGEditorUtility.MinRowHeight,
                });
            }
        }

        private class TypeColumn : BGTableView<MappingItem>.Column
        {
            private readonly Func<MappingItem, string> typeNameProvider;

            public TypeColumn(string name, Func<MappingItem, string> typeNameProvider) : base(name)
            {
                UseGuiMethod = true;
                this.typeNameProvider = typeNameProvider;
                GetWidth = () => 80;
            }

            public override void OnGui(MappingItem row, BGFieldViewContext context)
            {
                var typeName = typeNameProvider(row);
                string error = null;
                if (string.IsNullOrEmpty(typeName)) error = "Not set";
                else
                {
                    var type = BGUtil.GetType(typeName);
                    if (type == null) error = "Not found";
                    else if (!type.IsEnum) error = "Not enum";
                }

                if (error == null) GUILayout.Label("Ok!", BGStyle.CellLB, context.Options);
                else GUILayout.Label(error, new GUIStyle(BGStyle.CellLB) { normal = { textColor = Color.red } }, context.Options);
            }
        }

        private class StatisticsTable : BGTableView<Tuple<string, string>>
        {
            private float fieldWidth = 200;
            private float enumWidth = 200;

            public StatisticsTable() : base(null, null)
            {
                Provider = () =>
                {
                    var result = new List<Tuple<string, string>>();
                    BGRepo.I.ForEachMeta(meta =>
                    {
                        meta.ForEachField(field =>
                        {
                            if (!(field is BGFieldEnumI enumField)) return;
                            result.Add(new Tuple<string, string>(field.FullName, enumField.EnumType.FullName));
                        });
                    });
                    return result;
                };

                Add(new ColumnString("Field", tuple => tuple.Item1)
                {
                    GetWidth = () => fieldWidth,
                    SetWidth = w => fieldWidth = w,
                });
                Add(new ColumnString("Enum type", tuple => tuple.Item2)
                {
                    GetWidth = () => enumWidth,
                    SetWidth = w => enumWidth = w,
                });
            }
        }

        private class StatisticsTableByEnum : BGTableView<Tuple<string, string>>
        {
            private float fieldWidth = 200;
            private float enumWidth = 200;

            public StatisticsTableByEnum() : base(null, null)
            {
                Provider = () =>
                {
                    var enumType2Fields = new Dictionary<string, string>();
                    BGRepo.I.ForEachMeta(meta =>
                    {
                        meta.ForEachField(field =>
                        {
                            if (!(field is BGFieldEnumI enumField)) return;
                            if (!enumType2Fields.TryGetValue(enumField.EnumType.FullName, out var fields)) enumType2Fields.Add(enumField.EnumType.FullName, field.FullName);
                            else enumType2Fields[enumField.EnumType.FullName] = fields + ", " + field.FullName;
                        });
                    });
                    var result = new List<Tuple<string, string>>();
                    foreach (var enumType2Field in enumType2Fields) result.Add(new Tuple<string, string>(enumType2Field.Key, enumType2Field.Value));
                    return result;
                };

                Add(new ColumnString("Enum type", tuple => tuple.Item1)
                {
                    GetWidth = () => enumWidth,
                    SetWidth = w => enumWidth = w,
                });
                Add(new ColumnString("Fields", tuple => tuple.Item2)
                {
                    GetWidth = () => fieldWidth,
                    SetWidth = w => fieldWidth = w,
                });
            }
        }
    }
    //DO NOT RENAME IT'S USED BY REFLECTION 
    public class BGEnumTypeNameMapperDefault : BGEnumTypeNameMapper
    {
        public string Map(string oldName)
        {
            var data = BGPaneSettingsEnums.Data;
            if (data?.items == null) return null;

            foreach (var item in data.items)
                if (string.Equals(oldName, item.OldType))
                    return item.NewType;

            return null;
        }
    }

}