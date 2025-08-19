/*
<copyright file="BGFieldManagerViewRelationMultiple.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerViewRelationMultiple : BGFieldManagerManyRelationsMultiple
    {
        public override Action<BGField> GetEditSettings() => null;
        public override string SettingsToString(BGField field) => "Related: " + ((BGFieldViewRelationMultiple)field).View.Name;

        public override BGField NewField(BGMetaEntity meta, string name, BGMetaEntity related) => throw new NotImplementedException();

        public override AddHandler GetAddHandler() => new BGFieldManagerViewRelationSingle.AddHandlerRelation((meta, name, view) => new BGFieldViewRelationMultiple(meta, name, view));

    }
}