/*
<copyright file="BGFieldManagerRelationA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGFieldManagerRelationA : BGFieldManagerA, BGFieldManagerA.PopupEditorI, BGFieldManagerWithButtonI
    {
        public BGButtonTextProviderI ButtonTextProvider { protected get; set; }
        public override bool CanReceiveKeyboardFocus => false;


        public event Action<object, BGField, BGEntity> OnOpen;

        public void Open(BGField field, BGEntity entity) => OnOpen?.Invoke(this, field, entity);

        public override AddHandler GetAddHandler() => new AddHandlerRelation(this);

        public abstract BGField NewField(BGMetaEntity owner, string name, BGMetaEntity related);

        public static BGField<string> GetNameField(BGMetaEntity meta)
        {
            BGField<string> nameField = null;
            var fieldNameId = BGSettingsEditor.Model.GetNameFieldId(meta.Id);
            if (!fieldNameId.IsEmpty)
            {
                var settingsField = meta.GetField(fieldNameId, false);
                if (settingsField is BGField<string> f) nameField = f;
            }

            return nameField ?? meta.NameField;
        }

        public override Action<BGField> GetEditSettings()
        {
            return field =>
            {
                var typed = (BGAbstractRelationI)field;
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
        
        protected class AddHandlerRelation : AddHandler
        {
            protected readonly BGFieldManagerRelationA manager;
            protected BGMetaEntity related;
            protected bool reverseListOrderIgnored;

            public AddHandlerRelation(BGFieldManagerRelationA manager) => this.manager = manager;

            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                BGObjectWithNameList<BGMetaEntity>.ShowSelectButton("Related meta *", "Metas", 
                    () => BGRepo.I.FindMetas().OrderBy(m => m.Name).ToList(), related, m => related = m);
                reverseListOrderIgnored = GUILayout.Toggle(reverseListOrderIgnored,
                    new GUIContent("The order of entities in reverse list is not defined", 
                        "Enable this toggle if the order of entities is not important when traversing relationships in reverse. " +
                        "This option is faster and uses less memory, but note that the order of entities will be undefined, they may appear in any arrangement."),
                     BGStyle.Editor_toggle);
            }

            public override void AddField(BGMetaEntity meta, string name, Type fieldType)
            {
                if (related == null || related.IsDeleted) throw new BGException("Related meta is a required parameter!");
                var field = (BGAbstractRelationI)manager.NewField(meta, name, related);
                field.IsReversedListOrderIgnored = reverseListOrderIgnored;
            }
        }
    }
}