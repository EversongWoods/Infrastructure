using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldManyRelationsMultipleContract))]
    public class BGRuntimeFieldManagerManyRelationsMultiple : BGRuntimeFieldManagerWithButton
    {
        protected override string GetButtonText(BGFieldCellContext context)
        {
            var val = (IList)GetValue(context);
            return val == null || val.Count == 0 ? "[None]" : val.Count + " objects";
        }

        protected override void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            var field = (BGFieldManyRelationsMultipleContract)cellPointer.Field;
            var onlySelected = false;

            var metaTable = new BGRuntimeFieldManagerManyRelationsSingle.BGBasicMetaTable(field.RelatedMetas);
            BGMetaEntity meta = null;
            BGRuntimeFieldManagerRelationSingle.BGBasicEntityTable table = null;
            BGRuntimePager pager = null;
            metaTable.OnSelect += m => meta = m;
            BGRuntimeDatabaseEditor.Popup(600, 500, "Set value", () =>
            {
                if (meta == null) metaTable.Gui();
                else
                {
                    if (table == null || !Equals(table.Meta, meta))
                    {
                        pager = new BGRuntimePager(() => meta.CountEntities);
                        table = new BGRuntimeFieldManagerRelationSingle.BGBasicEntityTable(meta, context)
                        {
                            Provider = () =>
                            {
                                var list = field[cellPointer.Entity.Index];
                                var set = list == null ? new HashSet<BGEntity>() : new HashSet<BGEntity>(list);
                                var entities = meta.FindEntities(entity => !onlySelected || set.Contains(entity));
                                pager.Filter(entities);
                                return entities;
                            }
                        };
                        var columnSelected = new BGRuntimeFieldManagerRelationMultiple.TableColumnSelected(entity =>
                        {
                            var list = field[cellPointer.Entity.Index];
                            return list != null && list.Contains(entity);
                        }, cellPointer.Entity.Index);
                        columnSelected.OnSelect += table.FireEvent;
                        table.Add(columnSelected, 0);
                        table.OnSelect += entity =>
                        {
                            var list = field[cellPointer.Entity.Index];
                            if (list == null || !list.Contains(entity))
                            {
                                list = list ?? new List<BGEntity>();
                                list.Add(entity);
                            }
                            else
                            {
                                list.Remove(entity);
                            }

                            field[cellPointer.Entity.Index] = list;
                        };
                    }
                    BGRuntimeUtility.Horizontal(() =>
                    {
                        if (GUILayout.Button("<< Back", BGRuntimeStyle.Button, GUILayout.Width(60)))
                        {
                            meta = null;
                            GUIUtility.ExitGUI();
                        }
                        var onlySelectedNew = GUILayout.Toggle(onlySelected, "Only included");
                        if (onlySelectedNew != onlySelected)
                        {
                            pager.Page = 0;
                            onlySelected = onlySelectedNew;
                        }

                        pager.Gui();
                        GUILayout.FlexibleSpace();
                    });
                    table.Gui();
                }

                return false;
            });
        }

    }
}