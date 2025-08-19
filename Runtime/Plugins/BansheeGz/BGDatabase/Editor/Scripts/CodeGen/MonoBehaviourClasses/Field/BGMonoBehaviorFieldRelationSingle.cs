/*
<copyright file="BGMonoBehaviorFieldRelationSingle.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon(FieldTypes = new[] { typeof(BGFieldRelationSingle) })]
    public partial class BGMonoBehaviorFieldRelationSingle : BGMonoBehaviorField
    {
        public override void Init(BGMonoBehaviorClassesGenerator generator, BGField field)
        {
            base.Init(generator, field);

            var relation = (BGFieldRelationSingle)field;

            var codeGenAddon = BGRepo.I.Addons.Get<BGAddonCodeGen>();
            Type = codeGenAddon.GetMetaTypeWithPackage(relation.To.Name);

            var fieldProperty = GetMetaFieldPropertyName(generator, field);
            Getter = b => b.AppendLine("return ($) $[Entity.Index];", Type, fieldProperty);
            if (!generator.IsReadonly(field)) Setter = b => b.AppendLine("$[Entity.Index] = value;", fieldProperty); 
        }

        public override object Clone() => new BGMonoBehaviorFieldRelationSingle();
    }
}