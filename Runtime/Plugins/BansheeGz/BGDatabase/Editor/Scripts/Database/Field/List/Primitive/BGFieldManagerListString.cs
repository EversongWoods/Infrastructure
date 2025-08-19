/*
<copyright file="BGFieldManagerListString.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerListString : BGFieldManagerListA<string>
    {
        private readonly BGFieldManagerString delegateManager = new BGFieldManagerString();

        protected override bool UseCustomGui => delegateManager.RichText;
        protected override string Show(string value, BGFieldViewContext fieldContext) => delegateManager.Show(value, fieldContext);

        protected override GUIStyle GetMyButtonStyle(bool last, bool hasValue)
        {
            var style = base.GetMyButtonStyle(last, hasValue);
            return !delegateManager.RichText ? style : new GUIStyle(style) { richText = true };
        }

        protected override bool CustomGui(BGFieldViewContext context, BGEntity entity, BGField field, ListItemValue value)
        {
            var newValue = delegateManager.EditWithRichText(context, entity.Index + "_" + value.Index, value.Value);
            if (!string.Equals(value.Value, newValue))
            {
                var myField = (BGFieldListString)field;
                var list = myField[entity.Index];
                list[value.Index] = newValue;
                //to trigger event we should set field
                myField[entity.Index] = list;
                return true;
            }
            return false;
        }
    }
}