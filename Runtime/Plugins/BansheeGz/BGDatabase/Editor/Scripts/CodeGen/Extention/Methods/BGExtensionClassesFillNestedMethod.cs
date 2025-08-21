/*
<copyright file="BGExtensionClassesFillNestedMethod.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesFillNestedMethod : BGCodeGenClass.Method
    {
        public BGExtensionClassesFillNestedMethod(BGFieldNested fieldNested, BGExtensionClassesGenerator generator)
        {
            var fieldName = generator.GetFieldName(fieldNested);
            Name = "Fill" + fieldName;
            var metaClass = generator.GetMetaClass(fieldNested.NestedMeta);
            ReturnType = BGCodeGenClass.GenericList(metaClass);
            Body = b =>
            {
                b.AppendLine("BGCodeGenUtils.GetNested<$>($, Index, $);", 
                    metaClass, BGExtensionClassesFieldProperty.GetFieldName(fieldName, generator.Addon.InitializationStrategy), "result");
            };
            Add(new BGCodeGenClass.MethodArg("result", ReturnType));
        }
    }
}