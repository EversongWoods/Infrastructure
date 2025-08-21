/*
<copyright file="BGEntityByNameFilter.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGEntityByNameFilter
    {
        //================================================================================================
        //                                              fields
        //================================================================================================
        private readonly BGTableFocusController.TransferFocus transferFocus = new BGTableFocusController.TransferFocus();
        private readonly BGMetaEntity meta;
        private readonly Func<List<BGEntity>> provider;
        private readonly List<BGEntity> allEntities = new List<BGEntity>();
        private List<BGEntity> cachedEntities;
        private string filterValue;
        private bool byAllFields;

        public string FilterValue
        {
            get => filterValue;
            set
            {
                if (string.Equals(filterValue, value)) return;
                filterValue = value;
                if (On) Cache();
            }
        }

        public bool ByAllFields
        {
            get => byAllFields;
            set
            {
                if (byAllFields == value) return;
                byAllFields = value;
                if (On) Cache();
            }
        }


        public bool On => !string.IsNullOrEmpty(filterValue);

        public List<BGEntity> Entities => !On ? Get() : cachedEntities;

        //================================================================================================
        //                                              Constructors
        //================================================================================================
        private BGEntityByNameFilter()
        {
        }

        public BGEntityByNameFilter(BGMetaEntity meta) : this()
        {
            this.meta = meta;
        }

        public BGEntityByNameFilter(Func<List<BGEntity>> provider) : this()
        {
            this.provider = provider;
        }

        //================================================================================================
        //                                              Gui
        //================================================================================================

        public void Gui()
        {
            BGEditorUtility.Label("Filter", 40);

            transferFocus.Start();
            FilterValue = GUILayout.TextField(filterValue ?? "", BGStyle.Editor_textField, GUILayout.ExpandWidth(true));
            transferFocus.End();

            ByAllFields = GUILayout.Toggle(ByAllFields,
                new GUIContent("", "Off- search by name field only, On- the search will be executed by all fields, using string representation of their values"),
                BGStyle.Editor_toggle, GUILayout.Width(BGEditorUtility.MinRowHeight));
            using (BGUsingEditor.DisableGUI(!On))
            {
                if (BGEditorUtility.Button("ReRun", 50)) Cache();
                if (BGEditorUtility.Button("Clear", 44))
                {
                    filterValue = null;
                    cachedEntities = null;
                    GUIUtility.ExitGUI();
                }
            }
        }

        //================================================================================================
        //                                              Data
        //================================================================================================

        private List<BGEntity> Get()
        {
            return provider != null ? provider() : meta.EntitiesToList(allEntities);
        }

        private void Cache()
        {
            var list = Get();
            if (!string.IsNullOrEmpty(filterValue))
            {
                if (filterValue.IndexOf(' ') != -1)
                {
                    var tokens = filterValue.Split(' ');

                    list = list.FindAll(entity =>
                    {
                        if (!byAllFields) return ByTokens(tokens, BGEditorUtility.GetEntityName(entity));
                        
                        for (var i = 0; i < meta.CountFields; i++)
                        {
                            var field = meta.GetField(i);
                            var result = ByTokens(tokens, field.ToString(entity.Index));
                            if (result) return true;
                        } 
                        return false;
                    }).ToList();
                }
                else
                {
                    list = list.FindAll(entity =>
                    {
                        if (!byAllFields) return ByToken(BGEditorUtility.GetEntityName(entity));
                        
                        for (var i = 0; i < meta.CountFields; i++)
                        {
                            var field = meta.GetField(i);
                            var result = ByToken(field.ToString(entity.Index));
                            if (result) return true;
                        } 
                        return false;
                    }).ToList();
                }
            }

            cachedEntities = list;
        }

        private bool ByToken(string value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            return value.IndexOf(filterValue, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool ByTokens(string[] tokens, string value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            return tokens.All(token => value.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0);
        }
    }
}