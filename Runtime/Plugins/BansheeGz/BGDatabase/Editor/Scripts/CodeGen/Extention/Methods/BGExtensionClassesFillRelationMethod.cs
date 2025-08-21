/*
<copyright file="BGExtensionClassesFillNestedMethod.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesFillRelationMethod : BGCodeGenClass.Method
    {
        public BGExtensionClassesFillRelationMethod(BGFieldRelationMultipleI relation, BGExtensionClassesGenerator generator)
        {
            var field = (BGField) relation;
            var fieldName = generator.GetFieldName(field);
            Name = "Fill" + fieldName;
            string metaClass;
            switch (relation)
            {
                case BGFieldRelationMultipleContract relationMultiple:
                {
                    metaClass = generator.GetMetaClass(relationMultiple.To);
                    break;
                }
                case BGFieldViewRelationMultiple relationMultiple:
                {
                    metaClass = generator.Addon.GetMetaType(relationMultiple.View.Name);
                    break;
                }
                case BGFieldManyRelationsMultiple relationMultiple:
                {
                    metaClass = "BGEntity";
                    break;
                }
                default:
                {
                    throw new Exception("Unsupported relation type " + relation.GetType().FullName);
                }
            }
            
            ReturnType = BGCodeGenClass.GenericList(metaClass);
            Body = b =>
            {
                b.AppendLine("return BGCodeGenUtils.MultipleRelationGet<$>($, Index, $);", 
                    metaClass, BGExtensionClassesFieldProperty.GetFieldName(fieldName, generator.Addon.InitializationStrategy), "result");
            };
            Add(new BGCodeGenClass.MethodArg("result", ReturnType));
        }
    }
}