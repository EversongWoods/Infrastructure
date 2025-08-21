using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGPlaymakerActionDelete: BGPlaymakerActionA
    {
        public BGPlaymakerActionDelete(BGMetaEntity meta, BGPlaymakerActionsGenerator generator) : base(generator)
        {
            ClassName = generator.GetMetaClass(meta) + "Delete";
            IsPartial = true;
            Extends = "FsmStateAction";
            
            
            AddActionCategoryWithTooltip("\"Delete the row by its index for " + meta.Name + " meta\"");

            Add(new BGExtensionClassesMetaProperty(meta, generator.addonCodeGen, BGAddonCodeGen.InitializationStrategyEnum.OnDemand));

            Add(new BGCodeGenClass.Property
            {
                IsPublic = true,
                VariableName = BGPlaymakerActionWithFields.IndexFieldName,
                Type = "FsmInt",
                Attributes = new List<BGCodeGenClass.Attribute>(new[]
                {
                    new BGCodeGenClass.Attribute("RequiredField"),
                    new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", "\"Entity index\"")
                })
            });

            Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, generator.RepoSettings.CCDeleteOnEnterStart);

                b.AppendLine("if ($.IsNone)", BGPlaymakerActionWithFields.IndexFieldName);
                using (b.Braces)
                {
                    b.AppendLine("Debug.LogWarning(\"Required field $ is not set\");", BGPlaymakerActionWithFields.IndexFieldName);
                    ReturnWithFinish(b);
                }

                b.AppendLine("if ($.Value < 0)", BGPlaymakerActionWithFields.IndexFieldName);
                using (b.Braces)
                {
                    b.AppendLine("Debug.LogWarning(\"Unable to delete, index is less than zero: \" + $.Value);", BGPlaymakerActionWithFields.IndexFieldName);
                    ReturnWithFinish(b);
                }

                b.AppendLine("if ($.Value >= $.CountEntities)", BGPlaymakerActionWithFields.IndexFieldName, BGExtensionClassesMeta.MetaPropertyName);
                using (b.Braces)
                {
                    b.AppendLine("Debug.LogWarning(\"Unable to delete, index is equal or greater than number of rows: \" + $.Value +\">=\" + $.CountEntities);",
                        BGPlaymakerActionWithFields.IndexFieldName,
                        BGExtensionClassesMeta.MetaPropertyName);
                    ReturnWithFinish(b);
                }

                b.AppendLine("var entity = $.GetEntity($.Value);", BGExtensionClassesMeta.MetaPropertyName, BGPlaymakerActionWithFields.IndexFieldName);
                b.AppendLine("entity.Delete();");


                Finish(b);

                AppendNotNull(b, generator.RepoSettings.CCDeleteOnEnterEnd);
            }) { IsOverride = true });

            Add(new BGCodeGenClass.Method("Reset", "void", b =>
            {
                AppendNotNull(b, generator.RepoSettings.CCDeleteResetStart);

                b.AppendLine("$ = null;", BGPlaymakerActionWithFields.IndexFieldName);

                AppendNotNull(b, generator.RepoSettings.CCDeleteResetEnd);
            }) { IsOverride = true });
        }
    }
}