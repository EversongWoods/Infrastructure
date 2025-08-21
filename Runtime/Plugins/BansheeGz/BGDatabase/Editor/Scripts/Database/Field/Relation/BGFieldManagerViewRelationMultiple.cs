/*
<copyright file="BGFieldManagerViewRelationMultiple.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerViewRelationMultiple : BGFieldManagerManyRelationsMultiple
    {
        public override Action<BGField> GetEditSettings()
        {
            return field =>
            {
                var typed = (BGFieldViewRelationMultiple)field;
                BGPopup.Popup("Edit settings", 400, 80, popup =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        typed.IsReversedListOrderIgnored = GUILayout.Toggle(typed.IsReversedListOrderIgnored, 
                            new GUIContent("The order of entities in reverse list is not defined", 
                                "Enable this toggle if the order of entities is not important when traversing relationships in reverse. " +
                                "This option is faster and uses less memory, but note that the order of entities will be undefined, they may appear in any arrangement."),
                            BGStyle.Editor_toggle);
                    });
                });
            };
        }

        public override string SettingsToString(BGField field)
        {
            var typed = (BGFieldViewRelationMultiple)field;
            return "Related: " + typed.View.Name + " ReverseListOrderIsIgnored: " + typed.IsReversedListOrderIgnored;
        }

        public override BGField NewField(BGMetaEntity meta, string name, BGMetaEntity related) => throw new NotImplementedException();

        public override AddHandler GetAddHandler() => new BGFieldManagerViewRelationSingle.AddHandlerRelation((meta, name, view, ordered) => new BGFieldViewRelationMultiple(meta, name, view)
        {
            IsReversedListOrderIgnored = ordered
        });

    }
}