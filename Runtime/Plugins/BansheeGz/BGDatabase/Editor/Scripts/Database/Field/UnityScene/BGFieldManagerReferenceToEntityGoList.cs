/*
<copyright file="BGFieldManagerReferenceToEntityGoList.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerReferenceToEntityGoList : BGFieldManagerReferenceA<List<BGEntityGo>>
    {
        public override AddHandler GetAddHandler() => new AddHandlerEntityGoList();

        internal class AddHandlerEntityGoList : AddHandler
        {
            public override void OnGui(BGMetaEntity meta, Type fieldType) => BGEditorUtility.HelpBox("This field is deprecated! Use 'objectListReference' field instead!",MessageType.Error);

            public override void AddField(BGMetaEntity meta, string name, Type fieldType) => new BGFieldReferenceToEntityGoList(meta, name);
        }
    }
    
}