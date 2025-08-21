/*
<copyright file="BGFieldManagerListA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGFieldManagerListA<T> : BGFieldManagerWithButtonA
    {
        private ValuesTable table;

        protected override Vector2 PopupSize => new Vector2(428, 300);

        protected override string WindowKey => BGEditorPrefs.WindowPositionListKey;

        protected virtual bool UseCustomGui => false;

        protected override string GetButtonText(BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            if (field.CustomStringFormatSupported) return BGUtil.ToString(field, entity.Index);

            var fieldTyped = (BGFieldCachedListA<T>)field;

            var value = fieldTyped[entity.Index];
            return BGEditorUtility.GetButtonText(value);
        }

        protected override bool HasValue(BGField field, BGEntity entity)
        {
            var value = ((BGFieldCachedListA<T>)field)[entity.Index];
            return value != null && value.Count > 0;
        }

        protected override void PopupGui(BGEntity entity, BGField field)
        {
            var typedField = (BGFieldCachedListA<T>)field;
            if (table == null || !table.Comply(entity, typedField)) table = new ValuesTable(entityContext, entity, typedField, UseCustomGui, Show, CustomGui);

            table.Gui(popup);
        }

        protected virtual bool CustomGui(BGFieldViewContext context, BGEntity entity, BGField field, ListItemValue value) => throw new NotImplementedException("You should implement this method if you use UseCustomGui=true");

        protected virtual T Show(T value, BGFieldViewContext fieldContext) => throw new NotImplementedException("You should implement this method if you use UseCustomGui=false");

        protected class ListItemValue
        {
            // public string Name { get; private set; }
            // public BGId Id { get; private set; }

            public readonly T Value;
            public readonly int Index;

            public ListItemValue(T value, int index)
            {
                Value = value;
                Index = index;
            }
        }

        private class ValuesTable : BGTableView<ListItemValue>
        {
            private float valueWidth = 320;
            private readonly BGFieldCachedListA<T> field;
            private readonly BGEntity entity;
            private readonly List<ListItemValue> data = new List<ListItemValue>();
            private readonly BGEntityViewContext entityContext;
            private readonly Column valueColumn;

            private readonly BGPager<T> pager;

            public ValuesTable(BGEntityViewContext entityContext, BGEntity entity, BGFieldCachedListA<T> field, bool useCustom, Func<T, BGFieldViewContext, T> show,
                Func<BGFieldViewContext, BGEntity, BGField, ListItemValue, bool> customGui) : base("Values",
                null)
            {
                this.entityContext = entityContext;
                this.entity = entity;
                this.field = field;
                UseScrollView = true;

                pager = new BGPager<T>(() =>
                {
                    var val = field[entity.Index];
                    return BGUtil.IsEmpty(val) ? 0 : val.Count;
                }) { SizeGetter = () => 10, DisableGoButton = true };

                Provider = () =>
                {
                    data.Clear();
                    var list = field[entity.Index];
                    if (BGUtil.IsEmpty(list)) return data;
                    list = pager.Filter(list);
                    var offset = pager.Page * pager.PageSize;

                    for (var i = 0; i < list.Count; i++)
                    {
                        var val = list[i];
                        data.Add(new ListItemValue(val, offset + i));
                    }

                    return data;
                };

                if (useCustom)
                {
                    valueColumn = new Column("Value")
                    {
                        Gui = (val, context) =>
                        {
                            if (customGui(context, entity, field, val)) entityContext.SetLastUpdatedFieldId(field.Id);
                        }
                    };
                }
                else
                {
                    valueColumn = new Column("Value")
                    {
                        Gui = (val, context) =>
                        {
                            var newValue = show(val.Value, context);
                            if (Equals(newValue, val.Value)) return;

                            entityContext.SetLastUpdatedFieldId(field.Id);
                            var list = field[entity.Index];
                            list[val.Index] = newValue;
                            //to trigger event we should set field
                            field[entity.Index] = list;
                        }
                    };
                }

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
                        entityContext.SetLastUpdatedFieldId(field.Id);
                        var list = field[entity.Index];
                        list.RemoveAt(val.Index);
                        //to trigger event we should set field
                        field[entity.Index] = list;
                    }
                });

                OnAdd = () =>
                {
                    var list = field[entity.Index];
                    if (BGUtil.IsEmpty(list)) list = BGFieldCachedListA<T>.EnsureValue(field, entity.Index);
                    entityContext.SetLastUpdatedFieldId(field.Id);
                    list.Add(default);
                    //to trigger event we should set field
                    field[entity.Index] = list;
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

            public bool Comply(BGEntity entity, BGFieldCachedListA<T> field) => this.field == field && this.entity == entity;

            public void Gui(EditorWindow popup)
            {
                //not sure if this code is needed
                var val = field[entity.Index];
                if (!BGUtil.IsEmpty(val) && val.Count < pager.Page * pager.PageSize) pager.Page = 0;

                //to support value column resizing
                var rect = popup.position;
                var size = new Vector2(rect.width, rect.height);
                var newWidth = valueColumn.GetWidth() + BGEditorUtility.MinRowHeight + (BGEditorUtility.MinRowHeight * 3) + 20;

                Gui();

                if (Math.Abs(size.x - newWidth) > 0.1)
                {
                    size.x = newWidth;
                    popup.maxSize = size;
                    popup.minSize = popup.maxSize;
                }
            }
        }
    }
}