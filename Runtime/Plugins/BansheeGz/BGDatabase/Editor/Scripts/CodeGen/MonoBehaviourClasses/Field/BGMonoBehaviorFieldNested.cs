/*
<copyright file="BGMonoBehaviorFieldNested.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon(FieldTypes = new[] { typeof(BGFieldNested) })]
    public class BGMonoBehaviorFieldNested : BGMonoBehaviorField
    {
        public override void Init(BGMonoBehaviorClassesGenerator generator, BGField field, bool assignMethods)
        {
            base.Init(generator, field, false);

            var nested = (BGFieldNested)field;

            var targetType = generator.CodeGenAddon.GetMetaTypeWithPackage(nested.NestedMeta.Name);

            var fieldProperty = GetMetaFieldPropertyName(generator, field);
  
            Getter = b => b.AppendLine("BGCodeGenUtils.GetNested<$>($, Entity.Index);", targetType, fieldProperty);

            Type = BGCodeGeneratorA.GetListClass(targetType);
        }

        public override object Clone() => new BGMonoBehaviorFieldNested();
    }
}