/*
<copyright file="BGColoringRelationList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Origine.BGDatabase.Editor
{
    public class BGColoringRelationList : BGListView<object>
    {
        public static readonly object NoValue = new object();
        private readonly List<BGEntity> entities = new List<BGEntity>();
        private readonly List<object> list = new List<object>();
        public BGColoringRelationList(BGMetaEntity meta) : base("Entities", null)
        {
            Provider = () =>
            {
                meta.FindEntities(null, entities);
                list.Clear();
                list.Add(NoValue);
                list.AddRange(entities);
                return list;
            };
            BGField<string> nameField;
            var fieldNameId = BGSettingsEditor.Model.GetNameFieldId(meta.Id);
            if (!fieldNameId.IsEmpty && !meta.HasField(fieldNameId) && meta.GetField(fieldNameId).ValueType == typeof(string))
                nameField = (BGField<string>)meta.GetField(fieldNameId);
            else nameField = meta.NameField;

            customNameProvider = entity =>
            {
                if(entity is BGEntity e) return nameField[e.Index];
                return "[No value]";
            };
        }
    }
}