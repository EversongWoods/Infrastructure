/*
<copyright file="BGFieldManagerEnumA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerEnumA<T> : BGFieldManagerInlinedA<T> where T : struct, IComparable, IConvertible, IFormattable
    {
        protected override T ShowEditor(T value, BGFieldViewContext fieldContext)
        {
            return (T)(object)EditorGUILayout.EnumPopup(value as Enum, fieldContext.Last ? BGStyle.CellPopup : BGStyle.CellPopupLB, fieldContext.Options);
        }
    }
}