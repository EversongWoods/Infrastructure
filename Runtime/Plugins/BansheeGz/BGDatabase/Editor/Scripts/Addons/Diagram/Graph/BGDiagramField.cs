/*
<copyright file="BGDiagramField.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;
using UnityEngine.UIElements;

namespace Origine.BGDatabase.Editor
{
    public class BGDiagramField : Label, BGDiagramPortI
    {
        public string Caption => text;

        public BGDiagramField(BGField field) : base()
        {
            text = $"{field.Name} [{GetFieldType(field)}]";

            name = field.Id.ToString();
            style.marginTop = 4;
            style.marginLeft = 4;
            style.marginBottom = 4;
            style.marginRight = 4;
            style.unityTextAlign = TextAnchor.MiddleRight;
        }

        internal static string GetFieldType(BGField field)
        {
            string fieldType;
            if (field is BGFieldEntityName) fieldType = "entityName";
            else
            {
                var descriptor = BGUtil.GetAttribute<BGAttribute>(field.GetType(), true);
                fieldType = descriptor == null ? field.ValueType.Name : descriptor.Name;
            }

            return fieldType;
        }
    }
}