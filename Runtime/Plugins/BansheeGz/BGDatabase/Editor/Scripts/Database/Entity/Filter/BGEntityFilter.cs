/*
<copyright file="BGEntityFilter.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGEntityFilter
    {
        public event Action DataChanged;

        //================================================================================================
        //                                              fields
        //================================================================================================

        private static Texture2D greenTexture;
        private static Texture2D redTexture;

        public static Texture2D GreenTexture => BGEditorUtility.Texture1X1(ref greenTexture, () => new Color(0.02f, 0.71f, 0.12f));

        public static Texture2D RedTexture => BGEditorUtility.Texture1X1(ref redTexture, () => new Color(1f, 0.0f, 0.0f, 1f));

        private readonly BGMetaEntity meta;
        private readonly List<BGEntity> allEntities = new List<BGEntity>();
        private readonly List<BGEntity> cachedEntities = new List<BGEntity>();
        private BGEntityFilterPresetsTableGui presetsGui;
        public BGFilterFunctionRoot Root;
        private bool dirty;

        public BGEntityFilterPresetsTableGui PresetsGui
        {
            get
            {
                if (presetsGui != null) return presetsGui;
                presetsGui = new BGEntityFilterPresetsTableGui(new BGEntityFilterPresets(meta.Id), () =>
                {
                    var current = presetsGui.Presets.Current;
                    if (current == null) Root.Clear();
                    else Root.CopyFrom(current);

                    Execute(true);
                });

                return presetsGui;
            }
        }


        public bool On => (Root.HasFunction || Root.HasSortField) && Root.Error == null;

        public List<BGEntity> Entities
        {
            get
            {
                if (!On) return GetAllEntities();
                if (dirty) Filter();
                return cachedEntities;
            }
        }


        public void MarkDataDirty()
        {
            dirty = true;
        }

        //================================================================================================
        //                                              Constructors
        //================================================================================================
        public BGEntityFilter(BGMetaEntity meta)
        {
            this.meta = meta;
            var filterValue = BGSettingsEditor.Model.GetFilterValue(meta.Id);
            if (string.IsNullOrEmpty(filterValue)) Root = new BGFilterFunctionRoot(meta.Id);
            else Root = BGFilterFunctionRoot.FromJson(filterValue, meta.Id);
        }

        //================================================================================================
        //                                              Gui
        //================================================================================================

        public void Gui()
        {
            // if (Root.Error != null) style = new GUIStyle {normal = {background = BGEditorUtility.Texture1X1(new Color(1f, 0.0f, 0.0f, .1f))}};
            // else if (Root.HasFunction) style = new GUIStyle {normal = {background = BGEditorUtility.Texture1X1(new Color(0f, 1f, 0.0f, .1f))}};

            BGEditorUtility.Horizontal(BGStyle.TableBack, () =>
            {
                // BGEditorUtility.Label("Filter", 38);

                var rect = GUILayoutUtility.GetRect(8, 42, BGEditorUtility.GetOptions(8, 42));
                if (BGEditorUtility.EventIsRepaint)
                {
                    Texture2D texture = null;
                    if (Root.Error != null) texture = RedTexture;
                    else if (Root.HasFunction) texture = GreenTexture;
                    if (texture != null) GUI.DrawTextureWithTexCoords(rect, texture, new Rect(0, 0, 1, 1));
                }

                using (BGUsingEditor.DisableGUI(true))
                {
                    GUILayout.TextArea(Root.ToString(), BGStyle.Editor_textArea, GUILayout.Height(42), GUILayout.Width(400));
                }


                BGEditorUtility.Vertical(() =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        using (BGUsingEditor.DisableGUI(!On))
                        {
                            if (BGEditorUtility.Button("ReRun", 50)) Execute(false);
                            if (BGEditorUtility.Button("Clear", 50))
                            {
                                Root.Clear();
                                cachedEntities.Clear();
                                PresetsGui.Presets.PresetIndex = 0;
                                BGSettingsEditor.Model.SetFilterValue(meta.Id, null);
                                FireEvent();
                                GUIUtility.ExitGUI();
                            }
                        }
                    });
                    PresetsGui.Gui();
                });

                if (GUILayout.Button("Build", BGStyle.Button, GUILayout.Width(50), GUILayout.Height(40)))
                    BGFilterEditorWindow.Show(new BGFilterEditorWindow.FilterWindowContext(Root, meta)
                    {
                        OnApply = () => Execute(true),
                        OnClear = Clear,
                        Presets = PresetsGui.Presets
                    });
            }, GUILayout.Width(580));
        }

        //================================================================================================
        //                                              Data
        //================================================================================================

        private List<BGEntity> GetAllEntities()
        {
            return meta.EntitiesToList(allEntities);
        }

        public void Execute(bool save)
        {
            // if (!On) return;

//            var rootError = Root.Error;
//            if (BGEditorUtility.ShowInfo("Error in filter: " + rootError, rootError != null)) return;

            if (save)
            {
                var filter = Root.ToJson();
                if (!string.Equals(filter, BGSettingsEditor.Model.GetFilterValue(meta.Id))) BGSettingsEditor.Model.SetFilterValue(meta.Id, filter);
            }

            Filter();
            FireEvent();
        }

        private void Filter()
        {
            dirty = false;
            try
            {
                cachedEntities.Clear();
                var filteredEntities = GetAllEntities();
                if (Root.Error == null) filteredEntities = Root.Filter(filteredEntities);
                if (filteredEntities != null) cachedEntities.AddRange(filteredEntities);
            }
            catch (Exception e)
            {
                if (e is ExitGUIException) throw;
                BGEditorUtility.Exit(e.Message);
            }
        }


        public void Clear()
        {
            Root.Clear();
            FireEvent();
        }

        private void FireEvent()
        {
            DataChanged?.Invoke();
        }
    }
}