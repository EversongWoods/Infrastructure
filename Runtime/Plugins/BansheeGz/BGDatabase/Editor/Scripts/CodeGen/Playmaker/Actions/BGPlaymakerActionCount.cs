using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGPlaymakerActionCount : BGPlaymakerActionA
    {
        public BGPlaymakerActionCount(BGMetaEntity meta, BGPlaymakerActionsGenerator generator) : base(generator) 
        {
            ClassName = generator.GetMetaClass(meta) + "Count";
            IsPartial = true;
            Extends = "FsmStateAction";
            
            AddActionCategoryWithTooltip("\"Get the number of rows for " + meta.Name + " meta\"");

            Add(new BGExtensionClassesMetaProperty(meta,  generator.addonCodeGen, BGAddonCodeGen.InitializationStrategyEnum.OnDemand));

            Add(new BGCodeGenClass.Property
            {
                IsPublic = true,
                VariableName = "Count",
                Type = "FsmInt",
                Attributes = new List<BGCodeGenClass.Attribute>(new[]
                {
                    new BGCodeGenClass.Attribute("UIHint", "UIHint.Variable"),
                    new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", "\"Entities count\"")
                })
            });

            Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, generator.RepoSettings.CCCountOnEnterStart);

                b.AppendLine("if(Count != null)");
                using (b.Braces)
                {
                    b.AppendLine("Count.Value = $.CountEntities;", BGExtensionClassesMeta.MetaPropertyName);
                }

                Finish(b);

                AppendNotNull(b, generator.RepoSettings.CCCountOnEnterEnd);
            }) { IsOverride = true });

            Add(new BGCodeGenClass.Method("Reset", "void", b =>
            {
                AppendNotNull(b, generator.RepoSettings.CCCountResetStart);

                b.AppendLine("Count = null;");

                AppendNotNull(b, generator.RepoSettings.CCCountResetEnd);
            }) { IsOverride = true });
        }
    }
}