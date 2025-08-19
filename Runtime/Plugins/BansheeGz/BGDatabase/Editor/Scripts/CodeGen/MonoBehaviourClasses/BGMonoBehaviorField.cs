/*
<copyright file="BGMonoBehaviorField.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public partial class BGMonoBehaviorField : BGCodeGenClass.Property, ICloneable
    {
        public virtual void Init(BGMonoBehaviorClassesGenerator generator, BGField field)
        {
            Comment = field.Comment;
            var valueType = BGCodeGeneratorA.GetValueType(field.ValueType);

            IsPublic = true;
            ProperyName = generator.GetFieldName(field);
            if (string.Equals(ProperyName, "name")) IsNew = true;
            Type = valueType;

            var fieldProperty = GetMetaFieldPropertyName(generator, field);
            if (!generator.IsReadonly(field)) Setter = b => b.AppendLine("$[Entity.Index] = value;", fieldProperty);
            Getter = b => b.AppendLine("return $[Entity.Index];", fieldProperty);
        }

        protected string GetMetaFieldPropertyName(BGMonoBehaviorClassesGenerator generator, BGField field) => BGExtensionClassesFieldMeta.GetFieldPropertyName(generator.GetFieldName(field));

        public virtual object Clone() => new BGMonoBehaviorField();
    }
}