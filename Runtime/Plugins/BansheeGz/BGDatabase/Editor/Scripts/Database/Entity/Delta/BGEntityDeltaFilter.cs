/*
<copyright file="BGEntityDeltaFilter.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEntityDeltaFilter
    {
        public enum DeltaFilterEnum
        {
            All,
            Added,
            Changed,
            AddedOrChanged,
            Removed
        }

        private readonly BGMetaEntity meta;
        private readonly Action stateChanged;
        private int added;
        private int updated;
        private int deleted;

        private BGButtonGroup toolbar;

        private BGButtonGroup Toolbar
        {
            get
            {
                //16 + option.text.Length * 6
                if (toolbar != null) return toolbar;
                toolbar = new BGButtonGroup(new[]
                    {
                        new GUIContent("All", "All rows except deleted ones"),
                        new GUIContent("A", "Added rows only"),
                        new GUIContent("C", "Changed rows only"),
                        new GUIContent("A/C", "Added or changed rows only"),
                        new GUIContent("D", "Deleted rows only")
                    },
                    new[] { 34, 22, 22, 34, 22 },
                    stateChanged);
                return toolbar;
            }
        }

        private bool FilterIsEnabled => Toolbar.Current != 0;

        public bool On => BGDeltaManager.Ok;

        public DeltaFilterEnum State => (DeltaFilterEnum)Toolbar.Current;

        private BGMetaEntity SavedMeta
        {
            get
            {
                var savedRepo = BGDeltaManager.SavedRepo;
                return savedRepo[meta.Id];
            }
        }

        public BGEntityDeltaFilter(BGMetaEntity meta, Action stateChanged)
        {
            this.meta = meta;
            this.stateChanged = stateChanged;
        }

        public void Filter(List<BGEntity> list)
        {
            if (!On) return;

            BGDeltaManager.GetStatistics(meta.Id, out added, out updated, out deleted);

            var state = State;
            if (state == DeltaFilterEnum.All) return;

            var savedMeta = SavedMeta;
            if (savedMeta == null) return;

            if (state == DeltaFilterEnum.Removed)
            {
                //for removed entities we need to swap all entities
                list.Clear();
                var count = savedMeta.CountEntities;
                for (var i = 0; i < count; i++)
                {
                    var entity = savedMeta.GetEntity(i);
                    if (BGRepoDeltaUtils.IsDeleted(meta, entity.Id)) list.Add(entity);
                }
            }
            else
                //non removed
                for (var i = list.Count - 1; i >= 0; i--)
                {
                    var entity = list[i];
                    var entityId = entity.Id;
                    bool keepEntity;
                    switch (state)
                    {
                        case DeltaFilterEnum.Added:
                            keepEntity = BGRepoDeltaUtils.IsAdded(savedMeta, entityId);
                            break;
                        case DeltaFilterEnum.Changed:
                            keepEntity = BGRepoDeltaUtils.IsChanged(entity, savedMeta.GetEntity(entityId));
                            break;
                        case DeltaFilterEnum.AddedOrChanged:
                            keepEntity = BGRepoDeltaUtils.IsAdded(savedMeta, entityId) || BGRepoDeltaUtils.IsChanged(entity, savedMeta.GetEntity(entityId));
                            break;
                        default:
                            throw new ArgumentOutOfRangeException("state");
                    }

                    if (!keepEntity) list.RemoveAt(i);
                }
        }

        public void Gui()
        {
            if (!On) return;
            GUILayout.Space(8);

            GUILayout.Label(new GUIContent("Delta (" + added + '/' + updated + '/' + deleted + "):",
                    "(added/updated/removed) rows statistics. Filter is " + (FilterIsEnabled ? "enabled" : "disabled")),
                FilterIsEnabled ? new GUIStyle(BGStyle.Editor_label) { normal = { textColor = Color.red } } : BGStyle.Editor_label);

            Toolbar.Gui();
        }
    }
}