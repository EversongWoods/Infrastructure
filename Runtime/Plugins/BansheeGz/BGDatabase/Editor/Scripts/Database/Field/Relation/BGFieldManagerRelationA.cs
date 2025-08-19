/*
<copyright file="BGFieldManagerRelationA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGFieldManagerRelationA : BGFieldManagerA, BGFieldManagerA.PopupEditorI
    {
        private static List<BGMetaEntity> SortedMetas
        {
            get
            {
                var result = new List<BGMetaEntity>();
//                BGRepo.I.ForEachMeta(m => result.Add(m), m => m.Id != meta.Id);
                BGRepo.I.ForEachMeta(m => result.Add(m));

                result = result.OrderBy(meta => meta.Name).ToList();

                return result;
            }
        }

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
        
        protected class AddHandlerRelation : AddHandler
        {
            private int relatedIndex;
            protected readonly BGFieldManagerRelationA manager;

            public AddHandlerRelation(BGFieldManagerRelationA manager)
            {
                this.manager = manager;
            }

            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                relatedIndex = EditorGUILayout.Popup("Related", relatedIndex, SortedMetas.ConvertAll(m => m.Name).ToArray(), BGStyle.Editor_MiniPopup);
            }

            public override void AddField(BGMetaEntity meta, string name, Type fieldType)
            {
                var related = GetRelated();
                manager.NewField(meta, name, related);
            }

            protected BGMetaEntity GetRelated()
            {
                var allTypes = SortedMetas;
                if (allTypes.Count == 0) throw new BGException("Related meta is a required field!");
                var related = allTypes[relatedIndex];
                return related;
            }
        }
    }
}