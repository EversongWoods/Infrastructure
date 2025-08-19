/*
<copyright file="BGFieldManagerBigInteger.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System;
using System.ComponentModel;
using System.Linq;

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerReactor : BGFieldManagerInlinedA<string>
    {
        private TypeCache.TypeCollection types;
        private int index;

        public BGFieldManagerReactor()
        {
            types = TypeCache.GetTypesDerivedFrom<IExpressionReactor>();
        }

        protected override string ShowEditor(string value, BGFieldViewContext fieldContext)
        {
            var options = types
                .Where(t => !t.IsAbstract)
                .Select(t => t.TryGetAttribute(out DisplayNameAttribute dna) ? dna.DisplayName : t.Name)
                .OrderByDescending(t => t[0])
                .ToArray();

            index = Math.Max(0, Array.IndexOf(options, value));
            index = EditorGUILayout.Popup(index, options, fieldContext.Last ? BGStyle.CellPopup : BGStyle.CellPopupLB, fieldContext.Options);
            return options[index];
        }
    }
}