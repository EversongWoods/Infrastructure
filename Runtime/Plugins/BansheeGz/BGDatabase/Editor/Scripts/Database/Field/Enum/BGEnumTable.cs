/*
<copyright file="BGEnumTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEnumTable : BGTableView<Enum>
    {
        private const float OnWidth = 40;
        private float valueWidth = 250;
        private Type enumType;
        private readonly List<Enum> enumConstants = new List<Enum>();
        private readonly ColumnString valueColumn;

        public BGEnumTable(Type enumType, Func<List<Enum>> getter, Action<List<Enum>> setter, Func<Enum, bool> isDisabled = null) : base("Enum values", null)
        {
            UseScrollView = true;

            this.enumType = enumType;
            Provider = () => enumConstants;
            var array = Enum.GetValues(enumType);
            if (array.Length != 0)
            {
                foreach (var constant in array) enumConstants.Add((Enum)constant);
                enumConstants.Sort();
            }

            valueColumn = new ColumnString("Constant", @enum => Enum.GetName(enumType, @enum))
            {
                GetWidth = () => valueWidth,
                SetWidth = f => valueWidth = f
            };
            Add(valueColumn);
            Add(new ColumnBool("On", @enum =>
            {
                var values = getter();
                return values != null && values.Contains(@enum);
            }, (@enum, b) =>
            {
                var values = getter();
                if (b)
                {
                    if (values == null) values = new List<Enum>();
                    values.Add(@enum);
                    setter(values);
                }
                else if (values != null)
                {
                    values.RemoveAll(e => Equals(e, @enum));
                    setter(values.Count == 0 ? null : values);
                }
            })
            {
                GetWidth = () => OnWidth,
                IsDisabled = @enum =>  isDisabled?.Invoke(@enum) ?? false
            });
        }
        public void Gui(BGPopup popup)
        {
            var rect = popup.position;
            var size = new Vector2(rect.width, rect.height);
            var newWidth = valueColumn.GetWidth() + OnWidth + 10;
                
            Gui();

            if (Math.Abs(size.x - newWidth) > 0.1)
            {
                size.x = newWidth;
                popup.maxSize = size;
                popup.minSize = popup.maxSize;
            }
        }
    }
}