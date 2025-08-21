/*
<copyright file="BGRuntimeEntitiesTable.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGRuntimeEntitiesTable : BGRuntimeTable<BGEntity>, BGRuntimeEntitySorterI
    {
        protected const int TopLeftButtonWidth = 140;

        private readonly BGRuntimeDropDownList<BGMetaEntity> metaDropDown;
        protected readonly BGRuntimeEntityCachedProvider provider;
        private readonly BGRuntimeEntityFilter entityFilter;
        private readonly BGRuntimePager pager;
        public readonly BGRuntimeEntitiesTableContext context;
        private readonly BGRuntimeEntityTools tools;
        private TableColumn sortColumn;
        private bool isSortDescending;
        private readonly List<BGMetaEntity> reusableList = new List<BGMetaEntity>();

        public BGRuntimeEntityFilter EntityFilter => entityFilter;

        public BGRuntimePager Pager => pager;

        public BGMetaEntity Current
        {
            get => metaDropDown.Current;
            set
            {
                metaDropDown.Current = value;
                provider.Meta = value;
                Clear();
                Add(new IndexColumn(context.guiCustomization));
                value.ForEachField(field =>
                {
                    var fieldContext = context.GetFieldContext(value.Id, field.Id);
                    if (fieldContext.IsHidden) return;
                    Add(new FieldColumn(field, context, fieldContext));
                });
                Add(new DeleteEntityColumn(entity =>
                {
                    entity.Delete();
                    GUIUtility.ExitGUI();
                }));
            }
        }

        public void Sort(List<BGEntity> list)
        {
            sortColumn?.Sort?.Invoke(list);
        }

        public BGRuntimeEntitiesTable(BGRuntimeEntitiesTableContext context)
        {
            this.context = context;
            var buttonStyle = context.guiCustomization.GetToolbarStyle(BGRuntimeStyle.Button);
            metaDropDown = new BGRuntimeDropDownList<BGMetaEntity>(
                meta => GUILayout.Button(meta.Name, buttonStyle /*, GUILayout.Width(TopLeftButtonWidth)*/),
                meta => GUILayout.Button(meta.Name, buttonStyle),
                () =>
                {
                    var metas = BGRepo.I.FindMetas(reusableList);
                    for (var i = metas.Count - 1; i >= 0; i--)
                    {
                        var meta = metas[i];
                        if (!context.IsMetaHidden(meta.Id)) continue;
                        metas.RemoveAt(i);
                    }

                    return metas;
                });

            entityFilter = new BGRuntimeEntityFilter(context);

            pager = new BGRuntimePager(() => metaDropDown.Current?.CountEntities ?? 0)
            {
                SizeSetter = p => context.SetPageSize(metaDropDown.Current.Id, p),
                SizeGetter = () => context.GetPageSize(metaDropDown.Current.Id),
                guiCustomization = context.guiCustomization
            };

            provider = new BGRuntimeEntityCachedProvider(this, entityFilter, pager);
            metaDropDown.OnChange += () =>
            {
                Current = metaDropDown.Current;
                provider.Provide();
                GUIUtility.ExitGUI();
            };
            Provider = provider.Provide;
            OnAdd = () =>
            {
                if (metaDropDown.Current == null) return;
                metaDropDown.Current.NewEntity();
            };

            tools = new BGRuntimeEntityTools(this);
        }

        public void Refresh()
        {
            var current = Current;
            if (current != null)
            {
                var list = metaDropDown.Provide();
                if (list.IndexOf(current) == -1)
                {
                    //current is not available anymore
                    if (list.Count > 0) current = list[0];
                }
            }

            Current = current;
        }

        public override void Gui()
        {
            if (!BGRepo.Ok)
            {
                GUILayout.Label("Error: Database not loaded");
                return;
            }

            if (metaDropDown.Current == null)
            {
                if (!AssignFirstMeta()) return;
            }
            else if (metaDropDown.Current.IsDeleted)
            {
                //to survive "Reload" button in editor
                Current = BGRepo.I.GetMeta(metaDropDown.Current.Id);
                if (Current == null && !AssignFirstMeta()) return;
            }

            BGRuntimeUtility.Horizontal(() =>
            {
                TopLeftButton();
                entityFilter.Gui();
                pager.Gui();
                tools.Gui();
                BGGUIPerformanceMonitor.Gui();
                GUILayout.FlexibleSpace();
            }, GUILayout.Height(context.guiCustomization.ToolbarHeaderHeight));

            if (ViewPort == null || BGRuntimeUtility.EventIsLayout)
                ViewPort = new Vector2(context.windowParameters.area.width, context.windowParameters.area.height
                                                                            - context.guiCustomization.WindowTitleHeight
                                                                            - context.guiCustomization.ToolbarHeaderHeight
                                                                            - context.guiCustomization.TableHeaderHeight);
            base.Gui();
        }

        private bool AssignFirstMeta()
        {
            var list = metaDropDown.Provide();
            if (list.Count == 0)
            {
                GUILayout.Label("Error: Database does not have any tables");
                return false;
            }

            Current = list[0];
            return true;
        }

        protected override int RowHeight => BGRuntimeUtility.MinHeight + context.guiCustomization.cellsHeightExtra;

        protected override int HeaderHeight => context.guiCustomization.TableHeaderHeight;

        protected virtual void TopLeftButton()
        {
            metaDropDown.Gui();
        }

        protected override void OnHeaderDraw(Rect[] rects)
        {
            return;
            //sort
            var mousePos = Event.current.mousePosition;
            for (var i = 0; i < columns.Count; i++)
            {
                var column = columns[i];
                var rect = rects[i];
                if (Event.current.type != EventType.MouseDown || !rect.Contains(mousePos)) continue;
                if (column.Sort == null)
                {
                    BGRuntimeDialog.Info("This column does not support sorting");
                    break;
                }

                if (sortColumn == column) isSortDescending = !isSortDescending;
                else sortColumn = column;
                break;
            }
        }

        protected override GUIStyle GetTableHeaderStyle(TableColumn tableColumn, int index)
        {
            var style = tableColumn == sortColumn
                ? isSortDescending ? BGRuntimeStyle.CellHeaderDesc : BGRuntimeStyle.CellHeaderAsc
                : base.GetTableHeaderStyle(tableColumn, index);
            if (context.guiCustomization.tableHeaderFontSizeExtra != 0)
                style = new GUIStyle(style) { fontSize = BGGUICustomization.DefaultFontSize + context.guiCustomization.tableHeaderFontSizeExtra };

            return style;
        }

        protected class FieldColumn : TableColumn
        {
            private readonly BGRuntimeFieldManager manager;

            private readonly BGFieldCellContext context;

            private readonly bool guiDisabled;

            public BGField Field => context.field;
            public override string Name => context.field.Name;
            public override float Width => context.width;

            public FieldColumn(BGField field, BGRuntimeEntitiesTableContext tableContext, BGRuntimeEntitiesTableContext.TableFieldSettingsI settings)
            {
                this.context = new BGFieldCellContext
                {
                    width = settings.GetWidth(),
                    options = BGRuntimeUtility.GetOptions(settings.GetWidth(), BGRuntimeUtility.MinHeight),
                    field = field,
                    context = tableContext,
                };

                SetWidth = newWidth =>
                {
                    context.width = newWidth;
                    settings.SetWidth(newWidth);
                };
                manager = BGRuntimeFieldManager.GetManager(field.GetType());

                guiDisabled = settings.IsDisabled;
            }

            public override void Gui(BGEntity entity, BGTableColumnContext columnContext)
            {
                context.entity = entity;
                context.last = columnContext.last;
                context.options = columnContext.options;

                using (BGUsingRuntime.DisableGUI(guiDisabled))
                {
                    if (!BGRuntimeEntitiesTableCustomProcessor.Edit(context)) manager.Edit(context);
                }
            }
        }

        protected class IndexColumn : TableColumn
        {
            private float width = 20;

            private readonly BGCellContext cellContext;
            private readonly BGGUICustomization contextGUICustomization;

            public override string Name => "#";
            public override float Width => width;

            public IndexColumn(BGGUICustomization contextGUICustomization)
            {
                this.contextGUICustomization = contextGUICustomization;
                cellContext = new BGCellContext
                {
                    columnType = BGCellContext.ColumnTypeEnum.Index,
                };
                SetWidth = f => width = f;
            }

            public override void Gui(BGEntity entity, BGTableColumnContext context)
            {
                cellContext.entity = entity;
                cellContext.width = width;
                cellContext.last = context.last;
                cellContext.options = context.options;
                cellContext.styles[0] = contextGUICustomization.GetCellStyle(context.last ? BGRuntimeStyle.Cell : BGRuntimeStyle.CellLB);

                if (!BGRuntimeEntitiesTableCustomProcessor.PreProcess(cellContext))
                {
                    GUILayout.Label("" + entity.Index, cellContext.styles[0], context.options);
                    BGRuntimeEntitiesTableCustomProcessor.PostProcess(cellContext);
                }
            }
        }

        public class DeleteEntityColumn : DeleteColumn
        {
            private readonly BGCellContext cellContext;

            public DeleteEntityColumn(Action<BGEntity> onClick) : base(onClick)
            {
                cellContext = new BGCellContext
                {
                    columnType = BGCellContext.ColumnTypeEnum.Delete,
                    styles = new GUIStyle[2],
                };
            }

            public override void Gui(BGEntity entity, BGTableColumnContext context)
            {
                cellContext.entity = entity;
                cellContext.width = Width;
                cellContext.last = context.last;
                cellContext.options = context.options;
                cellContext.styles[0] = BGRuntimeStyle.Cell;
                cellContext.styles[1] = BGRuntimeStyle.ButtonDelete;

                if (!BGRuntimeEntitiesTableCustomProcessor.PreProcess(cellContext))
                {
                    GUILayout.Label("", cellContext.styles[0], context.options);
                    var clicked = GUI.Button(GUILayoutUtility.GetLastRect(), "", cellContext.styles[1]);
                    BGRuntimeEntitiesTableCustomProcessor.PostProcess(cellContext);
                    if (!clicked) return;
                    onClick(entity);
                }
            }
        }
    }
}