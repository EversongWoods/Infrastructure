/*
<copyright file="BGExtensionClassesFieldRelationSingle.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldRelationSingleContract) })]
    public class BGExtensionClassesFieldRelationSingle : BGExtensionClassesField, BGExtensionClassesField.CustomFieldTypeProvider
    {
        private BGFieldRelationSingleContract relation;
        private BGExtensionClassesGenerator generator;

        public override void Init(BGField field, BGExtensionClassesGenerator generator)
        {
            base.Init(field, generator);
            this.generator = generator;
            relation = (BGFieldRelationSingleContract)field;

            Type = generator.GetMetaClass(relation.To);

            var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldName(generator.GetFieldName(field), generator.Addon.InitializationStrategy);
            var handler = BGExtensionClassesOptimizationFactory.GetFieldOptimization(generator.Addon, field);
            
            Getter = b =>
            {
                generator.CheckForDelete(b);
                if (handler != null) handler.GetterMethod(b);
                else b.AppendLine("return ($) $[Index];", Type, fieldPropertyName);
            };
            if (!generator.IsReadonly(field))
                Setter = b =>
                {
                    generator.CheckForDelete(b);
                    if (handler != null) handler.SetterMethod(b);
                    else b.AppendLine("$[Index] = value;", fieldPropertyName);
                };
        }

        public string GetFieldType() => generator.GetMetaClass(relation.To);

        public override object Clone() => new BGExtensionClassesFieldRelationSingle();
    }
}