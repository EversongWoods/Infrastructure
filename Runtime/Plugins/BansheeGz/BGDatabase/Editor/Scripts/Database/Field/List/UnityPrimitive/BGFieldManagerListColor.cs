/*
<copyright file="BGFieldManagerListColor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerListColor : BGFieldManagerListA<Color>
    {
        protected override bool UseCustomGui => true;

        protected override bool CustomGui(BGFieldViewContext context, BGEntity entity, BGField field, ListItemValue value)
        {
            var changed = false;
            BGFieldManagerColor.ShowEditor(context, value.Value, color =>
            {
                changed = true;
                var fieldTyped = (BGFieldListColor)field;
                var list = fieldTyped[entity.Index];
                list[value.Index] = color;
                fieldTyped[entity.Index] = list;
            });
            return changed;
/*
            if (BGFieldManagerColor.Show(value.Value, new BGFieldViewContext(200, 21, 0, 2)))
            {
                BGListValueWindow.Popup(300, 100, popup => BGFieldManagerColor.Editor(entityContext, field, value.Value, color =>
                {
                    var fieldTyped = (BGFieldListColor) field;
                    var list = fieldTyped[entity.Index];
                    list[value.Index] = color;
                    fieldTyped[entity.Index] = list;
                }));
            }
*/
        }
    }
}