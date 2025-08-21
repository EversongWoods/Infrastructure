/*
<copyright file="BGTableEntitiesColumn.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGTableEntitiesColumn : BGEntitiesColumnI
    {
        public readonly BGTableView<BGEntity>.Column column;
        public readonly BGFieldViewContext context;
        private BGEntityCellRendererI renderer;
        private BGEntityCellRendererContext rendererContext;

        public string ColumnId => column is BGEntitiesColumnI sColumn ? sColumn.ColumnId : string.Empty;

        public BGTableEntitiesColumn(BGMetaEntity meta, BGTableView<BGEntity>.Column column)
        {
            this.column = column ?? throw new Exception("column can not be null");
            context = new BGFieldViewContext(column.GetWidth(), BGTableEntitiesRenderer.GetRowHeight(meta.Id), 0, 1);
            if (column.SetWidth != null)
            {
                var setWidth = column.SetWidth;
                column.SetWidth = w =>
                {
                    context.Set(w, BGTableEntitiesRenderer.GetRowHeight(meta.Id));
                    setWidth(w);
                };
            }

            ResolveRenderer(meta);
        }

        private void ResolveRenderer(BGMetaEntity meta)
        {
            if (column is BGFieldColumnI fieldColumn)
            {
                renderer = BGEntityCellRendererProvider.GetRenderer(fieldColumn.Field.FullName);
                rendererContext = new BGEntityCellRendererContext(this.column.Name)
                {
                    Field = fieldColumn.Field
                };
            }
            else
            {
                string systemName = null;
                switch (column.Name)
                {
                    case BGTableEntities.SelectedColumnName:
                    {
                        systemName = BGEntityCellRendererProvider.SystemFieldSelected;
                        break;
                    }
                    case BGTableEntities.IdColumnName:
                    {
                        systemName = BGEntityCellRendererProvider.SystemFieldId;
                        break;
                    }
                    case BGTableEntities.IndexColumnName:
                    {
                        systemName = BGEntityCellRendererProvider.SystemFieldIndex;
                        break;
                    }
                    case BGTableEntities.DeleteColumnName:
                    {
                        systemName = BGEntityCellRendererProvider.SystemFieldDelete;
                        break;
                    }
                    case BGTableEntities.ValidColumnName:
                    {
                        systemName = BGEntityCellRendererProvider.SystemFieldIsValid;
                        break;
                    }
                    case BGTableEntities.PopupEditorColumnName:
                    {
                        systemName = BGEntityCellRendererProvider.SystemFieldPopupEditor;
                        break;
                    }
                }
                if (systemName != null)
                {
                    renderer = BGEntityCellRendererProvider.GetRenderer(meta.Name +'.' + systemName);
                    rendererContext = new BGEntityCellRendererContext(systemName);
                }
            }
        }

        public override string ToString() => column.Name;

        public void Show(BGEntity entity)
        {
            using (BGUsingEditor.DisableGUI(column.IsDisabled != null && column.IsDisabled(entity)))
            {
                if (renderer != null)
                {
                    rendererContext.Entity = entity;
                    rendererContext.Context = context;
                    rendererContext.DefaultRenderer = () => DefaultRender(entity);
                    renderer.RenderCell(rendererContext);
                }
                else DefaultRender(entity);
            }
        }

        private void DefaultRender(BGEntity entity)
        {
            if (column.UseGuiMethod) column.OnGui(entity, context);
            else column.Gui(entity, context);
        }

        public void Reset() => renderer?.Reset();
    }
}