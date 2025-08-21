/*
<copyright file="BGMonoBehaviorFieldRelationSingle.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon(FieldTypes = new[] { typeof(BGFieldRelationSingleContract) })]
    public partial class BGMonoBehaviorFieldRelationSingle : BGMonoBehaviorField
    {
        public override void Init(BGMonoBehaviorClassesGenerator generator, BGField field, bool assignMethods)
        {
            base.Init(generator, field, false);

            var relation = (BGFieldRelationSingleContract)field;

            Type = generator.CodeGenAddon.GetMetaTypeWithPackage(relation.To.Name);

            //try optimizations
            TryOptimization(generator, field);
            
            //default
            var fieldProperty = GetMetaFieldPropertyName(generator, field);
            if (Getter == null) Getter = b => b.AppendLine("return ($) $[Entity.Index];", Type, fieldProperty);
            if (Setter == null && !generator.IsReadonly(field)) Setter = b => b.AppendLine("$[Entity.Index] = value;", fieldProperty); 
        }

        public override object Clone() => new BGMonoBehaviorFieldRelationSingle();
    }
}