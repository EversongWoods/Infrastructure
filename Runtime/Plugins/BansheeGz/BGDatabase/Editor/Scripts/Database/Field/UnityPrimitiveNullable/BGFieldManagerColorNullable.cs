/*
<copyright file="BGFieldManagerColorNullable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerColorNullable : BGFieldManagerNullableA<Color>
    {
        protected override bool CustomGui => true;

        protected override void ShowCustomGui(BGField field, BGEntity entity, Color value, BGFieldViewContext context)
        {
            BGFieldManagerColor.ShowEditor(context, value, color =>
            {
                var fieldTyped = (BGFieldColorNullable)field;
                fieldTyped[entity.Index] = color;
            });
/*
            if (BGFieldManagerColor.Show(value, context))
            {
                BGListValueWindow.Popup(300, 100, popup => BGFieldManagerColor.Editor(entityContext, field, value, color =>
                {
                    var fieldTyped = (BGFieldColorNullable) field;
                    fieldTyped[entity.Index] = color;
                }));
            }
*/
        }

        protected override Color Edit(Color value, BGFieldViewContext fieldContext)
        {
            throw new NotImplementedException("this class use custom gui");
        }
    }
}