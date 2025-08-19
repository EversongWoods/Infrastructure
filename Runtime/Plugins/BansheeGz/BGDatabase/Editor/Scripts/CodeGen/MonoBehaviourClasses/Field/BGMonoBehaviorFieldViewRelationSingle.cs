/*
<copyright file="BGMonoBehaviorFieldViewRelationSingle.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon(FieldTypes = new[] { typeof(BGFieldViewRelationSingle) })]
    public class BGMonoBehaviorFieldViewRelationSingle : BGMonoBehaviorField
    {
        public override void Init(BGMonoBehaviorClassesGenerator generator, BGField field)
        {
            base.Init(generator, field);

            var relation = (BGFieldViewRelationSingle)field;

            var codeGenAddon = BGRepo.I.Addons.Get<BGAddonCodeGen>();
            Type = codeGenAddon.GetMetaTypeWithPackage(relation.View.Name);

            var fieldProperty = GetMetaFieldPropertyName(generator, field);
            Getter = b => b.AppendLine("return ($) $[Entity.Index];", Type, fieldProperty);
            if (!generator.IsReadonly(field)) Setter = b => b.AppendLine("$[Entity.Index] = (BGEntity) value;", fieldProperty); 
        }

        public override object Clone() => new BGMonoBehaviorFieldViewRelationSingle();
    }
}