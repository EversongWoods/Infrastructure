/*
<copyright file="BGFieldModelSOEnum.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldModelSOEnum : BGRepoModelSO.FieldModel
    {
        private BGFieldEnumI EnumField => (BGFieldEnumI)Field;

        public BGFieldModelSOEnum(BGRepoModelSO.MetaModel metaModel, BGField field, bool fetchTypes) : base(metaModel, field, fetchTypes)
        {
        }

        protected override Type GetFieldType() => EnumField.EnumType;

        public override string GetFieldTypeName() => BGExtensionClassesFieldEnum.GetEnumTypeName(EnumField.EnumType);
    }
}