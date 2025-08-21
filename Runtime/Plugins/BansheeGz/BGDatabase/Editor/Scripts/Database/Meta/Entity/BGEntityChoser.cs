/*
<copyright file="BGEntityChoser.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGEntityChoser : BGMetaManagerA.EntityChoser
    {
        private static BGEntityChoserState state;

        private static Texture2D greenTexture;
        private static Texture2D redTexture;

        public static Texture2D GreenTexture => BGEditorUtility.Texture1X1(ref greenTexture, () => new Color(0.02f, 0.71f, 0.12f));

        public static Texture2D RedTexture => BGEditorUtility.Texture1X1(ref redTexture, () => new Color(1f, 0.0f, 0.0f, 1f));

        private readonly List<BGEntity> entities = new List<BGEntity>();
        private readonly BGEntityList list;
        private readonly BGPager<BGEntity> pager;
        private readonly BGMetaEntity meta;
        private readonly BGEntityByNameFilter byNameFilter;
        private bool advanced;

        private Predicate<BGEntity> filter;
        private bool sortAlphabetically;
        private bool useTable;
        private bool save;
        private readonly Func<BGEntity, string> nameProvider;

        private readonly BGEntityListTable table;
        private readonly BGFilterFunctionRoot root;
        private BGEntityFilterPresetsTableGui presetGui;

        public override Action<BGEntity> OnSelect
        {
            set
            {
                list.OnSelect = value;
                table.OnSelect = value;
            }
        }

        public override BGEntity Selected
        {
            set
            {
                list.Selected = value;
                table.Selected = value;
                pager.Sync(value, meta.EntitiesToList(entities));
            }
        }

        private bool Advanced
        {
            set
            {
                advanced = value;
                BGSettingsEditor.Model.SetEntityChooserAdvanced(meta.Id, advanced);
                BGEditorUtility.ExitGui();
            }
        }


        public override Predicate<BGEntity> Filter
        {
            set => filter = value;
        }

        public BGEntityChoser(BGMetaEntity meta)
        {
            this.meta = meta;

            advanced = BGSettingsEditor.Model.GetEntityChooserAdvanced(meta.Id);

            //name provider
            if (BGEditorUtility.IsMetaHasCustomNameField(meta)) nameProvider = entity => entity.Get<string>(BGSettingsEditor.Model.GetNameFieldId(meta.Id));

            //sort
            sortAlphabetically = BGEditorPrefs.SortNamesAlphabetical;

            //list
            list = new BGEntityList(meta, null) { ExitGuiOnSelect = false, CustomNameProvider = nameProvider };
            pager = new BGPager<BGEntity>(() => meta.CountEntities);
            byNameFilter = new BGEntityByNameFilter(meta);

            list.Provider = Provider;

            //table
            root = new BGFilterFunctionRoot(meta.Id);
            table = new BGEntityListTable(meta, false) { Provider = Provider };


            //table or list
            useTable = BGEditorPrefs.UseTableInEntitySelector;

            //save
            save = BGEditorPrefs.SaveEntitySelector;
            Restore();

            Provider();
        }

        private List<BGEntity> Provider()
        {
            var result = advanced ? meta.EntitiesToList() : byNameFilter.Entities;
            if (filter != null) result = result.Where(entity => filter(entity)).ToList();
            if (advanced && root.Error == null) result = root.Filter(result);
            if (useTable) result = table.Sorter.Sort(result);
            else
            {
                if (sortAlphabetically)
                    result.Sort((e1, e2) =>
                    {
                        var n1 = nameProvider == null ? e1.Name : nameProvider(e1);
                        var n2 = nameProvider == null ? e2.Name : nameProvider(e2);
                        return string.CompareOrdinal(n1, n2);
                    });
            }

            return pager.Filter(result);
        }

        public override void Gui()
        {
            if (!ClearValueDisabled)
            {
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.FlexibleSpace();
                    if(BGEditorUtility.Button("Clear value")) list.OnSelect(null);
                });
            }
            BGEditorUtility.Horizontal(() =>
            {
                using (BGUsingEditor.DisableGUI(useTable))
                {
                    BGEditorUtility.Toggle("Sort by name", sortAlphabetically, b =>
                    {
                        sortAlphabetically = b;
                        BGEditorPrefs.SortNamesAlphabetical = b;
                        BGEditorUtility.ExitGui();
                    });
                }

                BGEditorUtility.Toggle(new GUIContent("All fields", "Show all fields or Index+Name only"), useTable, b =>
                {
                    useTable = b;
                    BGEditorPrefs.UseTableInEntitySelector = b;
                    BGEditorUtility.ExitGui();
                });

                BGEditorUtility.Toggle(new GUIContent("Save", "If save is true, pager+filter states will be saved between sessions (e.g. between you close and open this window again)"), save, b =>
                {
                    save = b;
                    BGEditorPrefs.SaveEntitySelector = b;
                    BGEditorUtility.ExitGui();
                });

                GUILayout.FlexibleSpace();
                pager.Gui();
            });

            if (!advanced)
                BGEditorUtility.Horizontal(BGStyle.TableBack, () =>
                {
                    byNameFilter.Gui();
                    if (BGEditorUtility.Button(new GUIContent("To advanced", "Switch to advanced filter"), 90)) Advanced = true;
                });
            else
            {
                if (presetGui == null)
                    presetGui = new BGEntityFilterPresetsTableGui(new BGEntityFilterPresets(meta.Id), () =>
                    {
                        var current = presetGui.Presets.Current;
                        root.CopyFrom(current);
                        // BGEditorUtility.ExitGui();
                    });

                BGEditorUtility.Horizontal(BGStyle.TableBack, () =>
                {
                    BGEditorUtility.Label("Presets:", 60);
                    presetGui.Gui();

                    GUILayout.FlexibleSpace();
                    if (BGEditorUtility.Button(new GUIContent("Build filter", "Build filter"), 100))
                    {
                        var instance = (BGFilterEditorWindow)EditorWindow.GetWindow(typeof(BGFilterEditorWindow), true, "filter", true);
                        instance.FilterContext = new BGFilterEditorWindow.FilterWindowContext(root, meta)
                        {
                            HeaderRowAction = () =>
                            {
                                GUILayout.FlexibleSpace();
                                if (BGEditorUtility.Button("Clear & Apply"))
                                {
                                    root.Clear();
                                    instance.Close();
                                }

                                if (BGEditorUtility.Button("Apply")) instance.Close();
                            }
                        };
                        var screenPoint = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
                        instance.ShowAsDropDown(new Rect(screenPoint.x, screenPoint.y, 2, 2), new Vector2(800, 300));
                    }

                    if (BGEditorUtility.Button(new GUIContent("To simple", "Switch to simple filter"), 90)) Advanced = false;
                });
                if (root.HasFunction)
                    BGEditorUtility.Vertical(() =>
                    {
                        BGEditorUtility.Horizontal(() =>
                        {
                            var rect = GUILayoutUtility.GetRect(8, 2, BGStyle.Editor_textArea, GUILayout.Width(8), GUILayout.ExpandHeight(true));
                            if (BGEditorUtility.EventIsRepaint)
                            {
                                Texture2D texture = null;
                                if (root.Error != null) texture = RedTexture;
                                else if (root.HasFunction) texture = GreenTexture;
                                if (texture != null) GUI.DrawTextureWithTexCoords(rect, texture, new Rect(0, 0, 1, 1));
                            }

                            GUILayout.TextArea(root.ToString(), BGStyle.Editor_textArea);
                        });
                        GUILayout.Space(4);
                    });
            }

            if (useTable) table.Gui();
            else list.Gui();
            GUILayout.FlexibleSpace();

            if (save) Save();
            else state = null;
        }

        private void Save()
        {
            state = state ?? new BGEntityChoserState();
            state.metaId = meta.Id;
            state.page = pager.Page;
            state.pageSize = pager.Page;

            state.byNameFilter = byNameFilter.FilterValue;

            state.root = root;
        }

        private void Restore()
        {
            if (!save || state == null || meta.Id != state.metaId) return;

            pager.Page = state.page;
            pager.PageSize = state.pageSize;

            byNameFilter.FilterValue = state.byNameFilter;

            if (state.root != null) root.CopyFrom(state.root);
        }

        public class BGEntityChoserState
        {
            public BGId metaId;
            public int page;
            public int pageSize;

            public string byNameFilter;

            public BGFilterFunctionRoot root;
        }
    }
}