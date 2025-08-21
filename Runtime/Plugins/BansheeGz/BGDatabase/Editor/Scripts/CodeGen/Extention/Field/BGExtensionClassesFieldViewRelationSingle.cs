/*
<copyright file="BGExtensionClassesFieldViewRelationSingle.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldViewRelationSingleContract) })]
    public class BGExtensionClassesFieldViewRelationSingle : BGExtensionClassesField
    {
        public override void Init(BGField field, BGExtensionClassesGenerator generator)
        {
            base.Init(field, generator);
            var viewRelation = (BGFieldViewRelationSingleContract)field;
            Type = generator.Addon.GetMetaType(viewRelation.View.Name);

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
                    else b.AppendLine("$[Index] = (BGEntity) value;", fieldPropertyName);
                };
        }

        public override object Clone() => new BGExtensionClassesFieldViewRelationSingle();
    }
}