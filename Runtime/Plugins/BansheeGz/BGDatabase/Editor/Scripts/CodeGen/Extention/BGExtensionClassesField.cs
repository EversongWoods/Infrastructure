/*
<copyright file="BGExtensionClassesField.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public partial class BGExtensionClassesField : BGCodeGenClass.Property, ICloneable
    {
        public virtual void Init(BGField field, BGExtensionClassesGenerator generator)
        {
            Comment = field.Comment;
            var valueType = BGCodeGeneratorA.GetValueType(field.ValueType);

            IsPublic = true;
            ProperyName = generator.GetFieldName(field);

            Type = valueType;

            var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldName(ProperyName, generator.Addon.InitializationStrategy);

            var handler = BGExtensionClassesOptimizationFactory.GetFieldOptimization(generator.Addon, field);

            //setter
            if (!generator.IsReadonly(field))
            {
                Setter = b =>
                {
                    generator.CheckForDelete(b);
                    if (handler != null) handler.SetterMethod(b);
                    else
                    {
                        if (BGEditorUtility.GetGenericType(field.GetType(), typeof(BGFieldWithSetter<>)) == field.ValueType
                            || (!generator.Addon.IsUsingCustomStorage
                                && field is BGFieldReplacementI replacementI
                                && BGEditorUtility.GetGenericType(replacementI.ReplacementForField, typeof(BGFieldWithSetter<>)) == field.ValueType)
                           )
                            b.AppendLine("$.SetValue(this, value);", fieldPropertyName);
                        else b.AppendLine("$[Index] = value;", fieldPropertyName);
                    }
                };
            }

            //getter
            Getter = b =>
            {
                generator.CheckForDelete(b);
                if (handler != null) handler.GetterMethod(b);
                else b.AppendLine("return $[Index];", fieldPropertyName);
            };
        }

        public virtual object Clone() => new BGExtensionClassesField();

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