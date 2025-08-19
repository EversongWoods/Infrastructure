/*
<copyright file="BGCalcVarEditorMeta.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorMeta : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeMeta.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            var meta = (BGMetaEntity)variable.Value;
            var message = meta == null ? "[None]" : meta.Name;
            if (!GUILayout.Button(message, BGStyle.CellButton, ctx.Options)) return;

            var menu = new GenericMenu();
            BGRepo.I.ForEachMeta(m =>
            {
                menu.AddItem(new GUIContent(m.Name), Equals(meta, m), () =>
                {
                    variable.Value = m;
                });
            });
            menu.ShowAsContext();
        }

        public static void SelectMeta(Action<BGMetaEntity> setter)
        {
            BGTreeViewMeta tree = null;
            BGPopup.Popup("Select meta", 450, 400, popup =>
            {
                if (tree == null)
                    tree = new BGTreeViewMeta(new BGTreeViewMeta.TreeConfig())
                    {
                        UseScrollView = true,
                        OnSelect = m =>
                        {
                            var newMeta = (BGMetaEntity)m;
                            setter(newMeta);
                            popup.Close();
                        }
                    };

                if (GUILayout.Button("Clear value", BGStyle.Button))
                {
                    setter(null);
                    popup.Close();
                }

                tree.Gui();
            });
        }
    }
}