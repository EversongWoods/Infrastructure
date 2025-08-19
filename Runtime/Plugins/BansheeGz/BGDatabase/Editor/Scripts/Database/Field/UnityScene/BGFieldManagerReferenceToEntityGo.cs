/*
<copyright file="BGFieldManagerReferenceToEntityGo.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerReferenceToEntityGo : BGFieldManagerReferenceA<BGEntityGo>
    {
        public override AddHandler GetAddHandler() => new AddHandlerEntityGo();

        internal class AddHandlerEntityGo : AddHandler
        {
            public override void OnGui(BGMetaEntity meta, Type fieldType) => BGEditorUtility.HelpBox("This field is deprecated! Use 'objectReference' field instead!",MessageType.Error);

            public override void AddField(BGMetaEntity meta, string name, Type fieldType) => new BGFieldReferenceToEntityGo(meta, name);
        }

    }
}