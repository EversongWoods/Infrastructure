/*
<copyright file="BGFieldManagerViewRelationSingle.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerViewRelationSingle : BGFieldManagerManyRelationsSingle
    {
        public override Action<BGField> GetEditSettings() => null;
        public override string SettingsToString(BGField field) => "Related: " + ((BGFieldViewRelationSingle)field).View.Name;

        public override BGField NewField(BGMetaEntity meta, string name, BGMetaEntity related) => throw new NotImplementedException();

        public override AddHandler GetAddHandler() => new AddHandlerRelation((meta, name, view) => new BGFieldViewRelationSingle(meta, name, view));

        internal static List<BGMetaView> SortedViews
        {
            get
            {
                var result = BGRepo.I.FindViews();
                result = result.OrderBy(meta => meta.Name).ToList();
                return result;
            }
        }

        internal class AddHandlerRelation : AddHandler
        {
            private int relatedIndex;
            protected readonly Action<BGMetaEntity, string, BGMetaView> newField;

            public AddHandlerRelation(Action<BGMetaEntity, string, BGMetaView> newField) => this.newField = newField;

            public override void OnGui(BGMetaEntity meta, Type fieldType) => relatedIndex = EditorGUILayout.Popup("Related", relatedIndex, SortedViews.ConvertAll(m => m.Name).ToArray(), BGStyle.Editor_MiniPopup);

            public override void AddField(BGMetaEntity meta, string name, Type fieldType) => newField(meta, name, GetRelated());

            protected BGMetaView GetRelated()
            {
                var allTypes = SortedViews;
                if (allTypes.Count == 0) throw new BGException("Related view is a required field!");
                var related = allTypes[relatedIndex];
                return related;
            }
        }

    }
}