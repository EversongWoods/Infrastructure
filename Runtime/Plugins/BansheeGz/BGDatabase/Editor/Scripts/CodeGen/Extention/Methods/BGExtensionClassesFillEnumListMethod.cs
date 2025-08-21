namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesFillEnumListMethod : BGCodeGenClass.Method
    {
        public BGExtensionClassesFillEnumListMethod(BGFieldEnumListContract field, BGExtensionClassesGenerator generator)
        {
            var fieldName = generator.GetFieldName((BGField)field);
            Name = "Fill" + fieldName;
            var enumClass = BGCodeGeneratorA.GetTypeName(field.EnumType);
            ReturnType = BGCodeGenClass.GenericList(enumClass);
            Body = b => b.AppendLine("BGCodeGenUtils.EnumListGet<$>($, Index, $);", enumClass, BGExtensionClassesFieldProperty.GetFieldName(fieldName, generator.Addon.InitializationStrategy), "result");
            Add(new BGCodeGenClass.MethodArg("result", ReturnType));
        }
    }
}