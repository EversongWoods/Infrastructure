/*
<copyright file="BGMonoBehaviorFieldRelationMultiple.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon(FieldTypes = new[] { typeof(BGFieldRelationMultiple) })]
    public class BGMonoBehaviorFieldRelationMultiple : BGMonoBehaviorField
    {
        public override void Init(BGMonoBehaviorClassesGenerator generator, BGField field)
        {
            base.Init(generator, field);

            var relation = (BGFieldRelationMultiple)field;

            var codeGenAddon = BGRepo.I.Addons.Get<BGAddonCodeGen>();
            var metaClass = codeGenAddon.GetMetaTypeWithPackage(relation.To.Name);

            Type = BGCodeGenClass.GenericList(metaClass);

            var fieldProperty = GetMetaFieldPropertyName(generator, field);
            // var reusedListName = "___" + field.Name;

/*
            PreBuild = b =>
            {
                b.AppendLine("private List<$> $;", metaClass, reusedListName);
            };
*/
            Getter = b =>
            {
                b.AppendLine("BGCodeGenUtils.MultipleRelationGet<$>($, Entity.Index);", metaClass, fieldProperty);
                /*
                b.AppendLine("var val = $[Entity.Index];", fieldProperty);
                b.AppendLine("if(val==null || val.Count==0) return null;");
                b.AppendLine("var $ = new List<$>();", reusedListName, metaClass);
                b.AppendLine("for (var i = 0; i < val.Count; i++) $.Add(($) val[i]);", reusedListName, metaClass);
                b.AppendLine("return $;", reusedListName);
            */
            };
            if (!generator.IsReadonly(field))
                Setter = b =>
                {
                    b.AppendLine("BGCodeGenUtils.MultipleRelationSet<$>($, Entity.Index, value);", metaClass, fieldProperty);
                    /*
                    b.AppendLine("var val = $[Entity.Index];", fieldProperty);
                    b.AppendLine("if(val==null) val = new List<BGEntity>();");
                    b.AppendLine("val.Clear();");
                    b.AppendLine("if(value!=null) for (var i = 0; i < value.Count; i++) val.Add(value[i]);");
                    b.AppendLine("$[Entity.Index] = val;", fieldProperty);
                */
                };
        }

        public override object Clone() => new BGMonoBehaviorFieldRelationMultiple();
    }
}