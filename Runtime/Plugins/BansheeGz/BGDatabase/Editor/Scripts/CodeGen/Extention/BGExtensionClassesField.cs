/*
<copyright file="BGExtensionClassesField.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public partial class BGExtensionClassesField : BGCodeGenClass.Property, ICloneable
    {
        public virtual void Init(BGField field, string name, BGExtensionClassesGenerator generator)
        {
            Comment = field.Comment;
            var valueType = BGCodeGeneratorA.GetValueType(field.ValueType);

            IsPublic = true;
            ProperyName = name;

            Type = valueType;

            var fieldPropertyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(name);
            //setter
            if (!generator.IsReadonly(field)) Setter = b => b.AppendLine("$[Index] = value;", fieldPropertyName);
            
            //getter
            Getter = b => b.AppendLine("return $[Index];", fieldPropertyName);
        }

        public virtual object Clone()
        {
            return new BGExtensionClassesField();
        }

        //this is used in Key implementation for enum field only (for now)
        public interface CustomFieldTypeProvider
        {
            string GetFieldType();
        }

        public virtual void OnBuild(BGField field, BGExtensionClassesMeta clazz, BGExtensionClassesGenerator generator)
        {
        }
    }
}