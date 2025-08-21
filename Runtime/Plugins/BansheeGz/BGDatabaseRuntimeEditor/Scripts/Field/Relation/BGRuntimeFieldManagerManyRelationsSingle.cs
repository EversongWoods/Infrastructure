using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldManyRelationsSingleContract))]
    public class BGRuntimeFieldManagerManyRelationsSingle : BGRuntimeFieldManagerWithButton
    {
        protected override string GetButtonText(BGFieldCellContext context)
        {
            var val = (BGEntity)GetValue(context);
            return val == null ? "[None]" : val.MetaName + '.' + (val.Name ?? "") + (" #" + val.Index);
        }

        protected override void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer) 
        {
            var field = (BGFieldManyRelationsSingleContract) cellPointer.Field;
            var metaTable = new BGBasicMetaTable(field.RelatedMetas);
            
            BGMetaEntity meta = null;
            var closeRequest = false;
            BGRuntimeFieldManagerRelationSingle.BGBasicEntityTable table = null;
            BGRuntimePager pager = null;
            metaTable.OnSelect += m => meta = m;
            BGRuntimeDatabaseEditor.Popup(600, 520, "Set value", () =>
            {
                if (meta == null) metaTable.Gui();
                else
                {
                    if (table == null)
                    {
                        pager = new BGRuntimePager(() => meta.CountEntities);

                        table = new BGRuntimeFieldManagerRelationSingle.BGBasicEntityTable(meta, context)
                        {
                            Provider = () =>
                            {
                                var entities = meta.FindEntities(null);
                                pager.Filter(entities);
                                return entities;
                            }
                        };
                        table.Add(new BGRuntimeFieldManagerRelationSingle.TableColumnSelected(entity => Equals(field[cellPointer.Entity.Index], entity), cellPointer.Entity.Index), 0);

                        table.OnSelect += entity =>
                        {
                            closeRequest = true;
                            field[cellPointer.Entity.Index] = entity;
                        };
                    }
                
                    BGRuntimeUtility.Horizontal(() =>
                    {
                        if (GUILayout.Button("Clear value", context.context.guiCustomization.GetToolbarStyle(BGRuntimeStyle.Button)))
                        {
                            closeRequest = true;
                            field[cellPointer.Entity.Index] = null;
                        }
                        pager.Gui();
                        GUILayout.FlexibleSpace();
                    });
                    table.Gui();
                }

                return closeRequest;
            });
        }
        public class BGBasicMetaTable : BGRuntimeTable<BGMetaEntity>
        {
            public event Action<BGMetaEntity> OnSelect;

            public BGBasicMetaTable(List<BGMetaEntity> metas)
            {
                Provider = () => metas;
                Add(new MetaNameTableColumn(this));
            }

            protected override int RowHeight => BGRuntimeUtility.MinHeight;

            public void FireEvent(BGMetaEntity meta) => OnSelect?.Invoke(meta);
        }

        private class MetaNameTableColumn : BGRuntimeTable<BGMetaEntity>.TableColumn
        {
            private readonly BGBasicMetaTable table;
            public override string Name => "Select a meta";
            public override float Width => 400;

            public MetaNameTableColumn(BGBasicMetaTable table) => this.table = table;

            public override void Gui(BGMetaEntity item, BGTableColumnContext context)
            {
                if(!GUILayout.Button(item.Name, BGRuntimeStyle.CellButton, context.options)) return;
                table.FireEvent(item);
            }
        }

    }
}