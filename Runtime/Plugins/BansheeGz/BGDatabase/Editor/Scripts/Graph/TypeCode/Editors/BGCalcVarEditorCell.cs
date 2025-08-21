/*
<copyright file="BGCalcVarEditorCell.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorCell : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeCell.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            var cell = (BGCalcCell)variable.Value;
            var message = cell?.Entity == null ? "[None]" : cell.Entity.FullName;
            if (!GUILayout.Button(message, BGStyle.CellButton, ctx.Options)) return;

            SelectCell(e => variable.Value = e);
        }

        public static void SelectCell(Action<BGCalcCell> setter)
        {
            BGTreeViewMeta tree = null;
            BGField field = null;
            BGMetaManagerA.EntityChoser entityChooser = null;
            BGPopup.Popup("Choose a cell (field -> entity)", 400, 400, popup =>
            {
                if (tree == null)
                    tree = new BGTreeViewMeta(new BGTreeViewMeta.TreeConfig()
                    {
                        IncludeFields = true
                    })
                    {
                        OnSelect = m =>
                        {
                            if (!(m is BGField field1)) return;
                            field = field1;
                            GUIUtility.ExitGUI();
                        },
                        UseScrollView = true
                    };

                if (field == null)
                {
                    if (GUILayout.Button("Clear value", BGStyle.Button))
                    {
                        setter(null);
                        popup.Close();
                    }

                    tree.Gui();
                }
                else
                {
                    if (entityChooser == null)
                    {
                        entityChooser = BGMetaManagerA.GetManager(field.Meta.GetType()).GetEntityChoser(field.Meta);
                        entityChooser.OnSelect = e =>
                        {
                            setter(e == null ? null : new BGCalcCell(field, e));
                            popup.Close();
                        };
                    }

                    entityChooser.Gui();
                }
            });
        }
    }
}