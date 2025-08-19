/*
<copyright file="BGMonoBehaviorFieldNested.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon(FieldTypes = new[] { typeof(BGFieldNested) })]
    public class BGMonoBehaviorFieldNested : BGMonoBehaviorField
    {
        public override void Init(BGMonoBehaviorClassesGenerator generator, BGField field)
        {
            base.Init(generator, field);

            var nested = (BGFieldNested)field;

            var codeGenAddon = BGRepo.I.Addons.Get<BGAddonCodeGen>();
            var targetType = codeGenAddon.GetMetaTypeWithPackage(nested.NestedMeta.Name);

            var fieldProperty = GetMetaFieldPropertyName(generator, field);
            // var reusedListName = "___" + field.Name;
/*
            PreBuild = b =>
            {
                b.AppendLine("private List<$> $;", targetType, reusedListName);
            };
*/
            /*
            Getter = b =>
            {
                b.AppendLine("var val = $[Entity.Index];", fieldProperty);
                b.AppendLine("if(val==null || val.Count==0) return null;");
                b.AppendLine("var $ = new List<$>();", reusedListName, targetType);
                b.AppendLine("for (var i = 0; i < val.Count; i++) $.Add(($) val[i]);", reusedListName, targetType);
                b.AppendLine("return $;", reusedListName);
            };
            */
            Getter = b => b.AppendLine("BGCodeGenUtils.GetNested<$>($, Entity.Index);", targetType, fieldProperty);

            Type = BGCodeGeneratorA.GetListClass(targetType);
        }

        public override object Clone() => new BGMonoBehaviorFieldNested();
    }
}