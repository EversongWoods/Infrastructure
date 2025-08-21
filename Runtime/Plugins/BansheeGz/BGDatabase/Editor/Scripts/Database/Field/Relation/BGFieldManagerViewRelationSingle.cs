/*
<copyright file="BGFieldManagerViewRelationSingle.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerViewRelationSingle : BGFieldManagerManyRelationsSingle
    {
        public override Action<BGField> GetEditSettings()
        {
            return field =>
            {
                var typed = (BGFieldViewRelationSingleContract)field;
                BGPopup.Popup("Edit relation settings", 400, 80, popup =>
                {
                    typed.IsReversedListOrderIgnored = GUILayout.Toggle(typed.IsReversedListOrderIgnored, 
                        new GUIContent("The order of entities in reverse list is not defined", 
                            "Enable this toggle if the order of entities is not important when traversing relationships in reverse. " +
                            "This option is faster and uses less memory, but note that the order of entities will be undefined, they may appear in any arrangement."),
                        BGStyle.Editor_toggle);
                });
            };
        }

        public override string SettingsToString(BGField field)
        {
            var typed = ((BGFieldViewRelationSingleContract)field);
            return "Related: " + typed.View.Name + " ReverseListOrderIsIgnored: " + typed.IsReversedListOrderIgnored;
        }

        public override BGField NewField(BGMetaEntity meta, string name, BGMetaEntity related) => throw new NotImplementedException();

        public override AddHandler GetAddHandler() => new AddHandlerRelation((meta, name, view, ordered) => new BGFieldViewRelationSingle(meta, name, view)
        {
            IsReversedListOrderIgnored = ordered
        });

        internal class AddHandlerRelation : AddHandler
        {
            protected readonly Action<BGMetaEntity, string, BGMetaView, bool> newField;
            protected BGMetaView related;
            private bool reverseListOrdered;

            public AddHandlerRelation(Action<BGMetaEntity, string, BGMetaView, bool> newField) => this.newField = newField;

            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                BGObjectWithNameList<BGMetaView>.ShowSelectButton("Related view", "Views",
                    () => BGRepo.I.FindViews().OrderBy(m => m.Name).ToList(), related, m => related = m);
                reverseListOrdered = GUILayout.Toggle(reverseListOrdered, 
                    new GUIContent("The order of entities in reverse list is not defined", 
                        "Enable this toggle if the order of entities is not important when traversing relationships in reverse. " +
                        "This option is faster and uses less memory, but note that the order of entities will be undefined, they may appear in any arrangement."),
                    BGStyle.Editor_toggle);
            }

            public override void AddField(BGMetaEntity meta, string name, Type fieldType)
            {
                if (related == null || related.IsDeleted) throw new BGException("Related view is a required parameter!");
                newField(meta, name, related, reverseListOrdered);
            }
        }
    }
}