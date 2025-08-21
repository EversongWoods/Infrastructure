/*
<copyright file="BGFieldModelSOEnumList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldModelSOEnumList : BGRepoModelSO.FieldModel
    {
        private BGFieldEnumList EnumListField => (BGFieldEnumList)Field;
        private Type fieldType;
        public BGFieldModelSOEnumList(BGRepoModelSO.MetaModel metaModel, BGFieldEnumList field, bool fetchTypes) 
            : base(metaModel, field, fetchTypes)
        {
        }

        protected override Type GetFieldType() => fieldType ?? (fieldType = typeof(List<>).MakeGenericType(new[] { EnumListField.EnumType }));

        public override string GetFieldTypeName() => "System.Collections.Generic.List<" + BGExtensionClassesFieldEnum.GetEnumTypeName(EnumListField.EnumType) + ">";

        public override void Copy(BGField field, int entityIndex, ScriptableObject asset, BGAssetsModelSO assetsModel) 
            => BGFieldModelSOList.Copy(field, entityIndex, FieldInfo, GetFieldType(), asset);

        //Field.ValueType is intended!
        public override void Copy(ScriptableObject asset, BGField field, int entityIndex) 
            => BGFieldModelSOList.Copy(FieldInfo, Field.ValueType, asset, field, entityIndex);
    }
}