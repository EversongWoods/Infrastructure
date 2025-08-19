/*
<copyright file="BGTableEntitiesSetting.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGTableEntitiesSetting
    {
        private readonly BGMetaEntity meta;
        private readonly BGHiddenFieldsFilter hiddenFields;
        private readonly BGEntityColumnOrder columnOrder;
        private readonly Action onChange;
        private GUIContent buttonContent;

        public BGEntityColumnOrder ColumnOrder => columnOrder;

        public BGTableEntitiesSetting(BGMetaEntity meta, Action onChange)
        {
            this.meta = meta;
            this.onChange = onChange;
            hiddenFields = new BGHiddenFieldsFilter(meta);
            hiddenFields.OnChange += onChange;

            columnOrder = new BGEntityColumnOrder(meta);
            columnOrder.OnChange += onChange;
        }

        public void Gui()
        {
            var list = BGSettingsEditor.Model.GetHiddenFieldsList(meta.Id);
            var count = list?.Count ?? 0;
//            if (!GUILayout.Button("" + count, count == 0 ? BGStyle.Button : new GUIStyle(BGStyle.Button) {normal = {textColor = Color.red}})) return;

            BGEditorUtility.Assign(ref buttonContent, () => new GUIContent("", "Table settings (hidden fields, columns order).\r\n [0] hidden fields "));
            if (!GUILayout.Button(count == 0 ? buttonContent : new GUIContent("", "Table settings (hidden fields, columns order).\r\n [" + count + "] hidden field(s) "),
                count == 0 ? BGStyle.Settings : BGStyle.SettingsRed)) return;

            var tabbed = new BGTabbedViewCompact(new[] { "Hidden fields", "Columns order"}, new BGView[]
            {
                new BGView.DefaultView(() => hiddenFields.Gui()),
                new BGView.DefaultView(() => columnOrder.Gui()),
            }){ExpandHeight = true};

            BGPopup.Popup("Table settings", 380, 500, popup => tabbed.Gui());
        }
    }
}