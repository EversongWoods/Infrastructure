/*
<copyright file="BGCalcVarEditorField.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorField : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeField.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            var field = (BGField)variable.Value;
            var message = field == null ? "[None]" : field.FullName;
            if (!GUILayout.Button(message, BGStyle.CellButton, ctx.Options)) return;

            SelectField(f => variable.Value = f);
        }

        public static void SelectField(Action<BGField> setter)
        {
            BGTreeViewMeta tree = null;
            BGPopup.Popup("Choose a field", 400, 400, popup =>
            {
                if (tree == null)
                    tree = new BGTreeViewMeta(new BGTreeViewMeta.TreeConfig()
                    {
                        IncludeFields = true
                    })
                    {
                        OnSelect = m =>
                        {
                            if (m is BGMetaEntity) return;
                            setter((BGField)m);
                            popup.Close();
                        },
                        UseScrollView = true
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