/*
<copyright file="BGPaneDsMisc.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneDsExcelMisc : BGTabbedViewCompact
    {
        public BGPaneDsExcelMisc(BGDsExcel ds) : base(Array.Empty<string>(), Array.Empty<BGView>())
        {
            ExpandHeight = true;
            Add("Nested relations", new BGDsNestedWithFullPathView(ds.NestedIdsFullPath, ds.TrimNestedIdsFullPath));
            Add("Formula fields", new BGDsFormulaByValueView(ds.FormulaIdsByValue, ds.TrimFormulaIdsByValue));
            Add("Controller", new DefaultView(() =>
            {
                BGEditorUtility.TextField(
                    new GUIContent("Controller C# class",
                        "Full name of C# class, implementing one of the following interfaces:" + Environment.NewLine +
                        "1) Origine.BGDatabase.Editor.BGExcelRowFilter - this interface is used to filter out Excel rows during export/import"
                    ),
                    ds.ControllerClass, s =>
                    {
                        ds.ControllerClass = s;
                        BGSettingsEditor.FireChange();
                    });
            }));
        }
    }
}