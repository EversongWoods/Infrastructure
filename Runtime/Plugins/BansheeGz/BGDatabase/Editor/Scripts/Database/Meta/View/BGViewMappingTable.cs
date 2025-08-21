/*
<copyright file="BGViewMappingTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGViewMappingTable : BGTableView<BGMetaEntity>
    {
        // private float nameWidth = 100;
        private float includedWidth = 60;
        private float statusWidth = 400;
        private bool sortAlphabetically;

        public BGViewMappingTable(BGMetaView view) : base(null, null)
        {
            Provider = () =>
            {
                var metas = BGRepo.I.FindMetas();
                if(sortAlphabetically) metas.Sort(new MetaComparator()); 
                return metas;
            };
            UseScrollView = true;
            sortAlphabetically = BGEditorPrefs.ViewTablesSortAlpha;

            onAddStyle = BGStyle.Settings;
            onAddContent = new GUIContent("","Press to view settings");
            OnAdd = () =>
            {
                var menu = new GenericMenu();
                menu.AddItem(new GUIContent("Sort tables alphabetically"), sortAlphabetically, () =>
                {
                    sortAlphabetically = !sortAlphabetically;
                    BGEditorPrefs.ViewTablesSortAlpha = sortAlphabetically;
                });
                menu.ShowAsContext();
            };

            Add(new ColumnString("Table name", meta => meta.Name)
            {
                GetWidth = () => BGSettingsEditor.Model.ViewTableNameWidth,
                SetWidth = f =>
                {
                    BGSettingsEditor.Model.ViewTableNameWidth = (int)f;
                    BGSettingsEditor.FireChange();
                }
            });
            Add(new ColumnBool("Included", meta => view.Mappings.IsIncluded(meta.Id), (meta, value) =>
            {
                if (value) view.Mappings.Add(meta.Id);
                else
                {
                    var entitiesCount = view.CountRelatedEntities(meta.Id);
                    if (entitiesCount == 0) view.Mappings.Remove(meta.Id);
                    else
                    {
                        if (!BGEditorUtility.Confirm($"{entitiesCount} rows values will be modified by removing references to table [{meta.Name}]! Are you sure?")) return;
                        view.Mappings.Remove(meta.Id);
                    }
                }
            })
            {
                GetWidth = () => includedWidth,
                SetWidth = f => includedWidth = f
            });
            Add(new ColumnString("Status", meta =>
            {
                if (!view.Mappings.IsIncluded(meta.Id)) return "[Not included]";

                try
                {
                    view.Mappings.CheckStatus(meta);
                    return "Ok";
                }
                catch (Exception e)
                {
                    return "ERROR: " + e.Message;
                }
            })
            {
                GetWidth = () => statusWidth,
                SetWidth = f => statusWidth = f
            });
        }

        private class MetaComparator : IComparer<BGMetaEntity>
        {
            public int Compare(BGMetaEntity x, BGMetaEntity y) => string.CompareOrdinal(x.Name, y.Name);
        }
    }
}