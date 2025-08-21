/*
<copyright file="BGUnityObjectListTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGUnityObjectListTable : BGTableView<BGEntity>
    {
        // private static readonly BGFieldManagerUnityAssetA<Object>.CacheForAsset cache = new BGFieldManagerUnityAssetA<Object>.CacheForAsset();

        private float valueWidth = 320;
        private readonly BGFieldUnityObjectList field;
        private readonly BGEntity entity;
        private readonly Column valueColumn;

        private readonly BGPager<BGEntity> pager;
        private readonly BGUnityObjectListManager manager;
        // private readonly BGAssetLoaderManagerA loaderManager;

        public BGFieldUnityObjectList Field => field;

        public BGEntity Entity => entity;

        public BGUnityObjectListTable(BGFieldUnityObjectList field, BGEntity entity) : base("Values", null)
        {
            this.entity = entity;
            this.field = field;
            UseScrollView = true;
            manager = new BGUnityObjectListManager(field, entity);

            // loaderManager = BGAssetLoaderManagerA.GetShared(field.AssetLoader);

            pager = new BGPager<BGEntity>(() =>
            {
                var val = field.GetStoredValue(entity.Index);
                return BGUtil.IsEmpty(val) ? 0 : val.Count;
            }) { SizeGetter = () => 10, DisableGoButton = true };

            Provider = () =>
            {
                var data = manager.Provider();
                if (BGUtil.IsEmpty(data)) return data;
                data = pager.Filter(data);
                return data;
            };


            valueColumn = new Column("Value")
            {
                Gui = (val, context) => { manager.Button(context, val); }
            };

            Add(new Column(@"↑")
            {
                Gui = (value, context) =>
                {
                    if (GUILayout.Button("", BGStyle.Up, context.Options)) value.Meta.SwapEntities(value.Index - 1, value.Index);
                },
                IsDisabled = value => value.Index == 0,
                GetWidth = () => BGEditorUtility.MinRowHeight
            });
            Add(new Column(@"↓")
            {
                Gui = (value, context) =>
                {
                    if (GUILayout.Button("", BGStyle.Down, context.Options)) value.Meta.SwapEntities(value.Index, value.Index + 1);
                },
                IsDisabled = value => value.Index == value.Meta.CountEntities -1,
                GetWidth = () => BGEditorUtility.MinRowHeight
            });
            Add(new Column("#")
            {
                Gui = (value, context) => GUILayout.Label(new GUIContent("" + value.Index, "" + value.Index), BGStyle.CellLB, context.Options),
                IsDisabled = value => true,
                GetWidth = () => BGEditorUtility.MinRowHeight * 3
            });

            valueColumn.GetWidth = () => valueWidth;
            valueColumn.SetWidth = w => valueWidth = w;
            Add(valueColumn);


            Add(new Column("D")
            {
                IsServiceColumn = true,
                GetWidth = () => BGEditorUtility.MinRowHeight,
                Gui = (val, context) =>
                {
                    if (!GUILayout.Button("", BGStyle.RemoveNullableLB, context.Options)) return;
                    manager.Delete(val);
                    BGEditorUtility.ExitGui();
                }
            });

            OnAdd = () => manager.New();

            //to avoid jerking
            Provider();
        }

        protected override void AdditionalHeader()
        {
            BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
            {
                pager.Gui();
                GUILayout.FlexibleSpace();
            });
        }

        public override void Dispose() => manager.Dispose();

        protected override void OnHeaderDraw() => manager.ProcessAddArea();
    }
}