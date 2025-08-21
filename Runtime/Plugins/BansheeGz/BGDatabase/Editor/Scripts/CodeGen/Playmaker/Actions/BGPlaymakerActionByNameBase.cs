using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGPlaymakerActionByNameBase : BGPlaymakerActionWithFields
    {
        protected BGPlaymakerRegistry.CustomPlaymakerProcessor customProcessor;
        protected BGPlaymakerActionByNameBase(BGMetaEntity meta, string className, string tooltip, 
            string beforeReset, string afterReset, BGPlaymakerRegistry.CustomPlaymakerProcessor customProcessor,
            bool forSet, BGPlaymakerActionsGenerator generator) 
            : base(meta, className, tooltip, b =>
            {
                //entity Name
                b.Add(new BGCodeGenClass.Property
                {
                    IsPublic = true,
                    VariableName = "_Name",
                    Type = "FsmString",
                    Attributes = new List<BGCodeGenClass.Attribute>(new[]
                    {
                        new BGCodeGenClass.Attribute("RequiredField"),
                        new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", "\"Entity Name\"")
                    })
                });
            }, b => b.AppendLine("_Name = new FsmString{UseVariable = true};"), beforeReset, afterReset, customProcessor, forSet, generator)
        {
            this.customProcessor = customProcessor;
        }

        
        protected void GetEntityByName(BGCodeGenBuilder.BuilderI b, BGMetaEntity meta, bool useWarningIfNotFound)
        {
            b.AppendLine("if (_Name.IsNone)");
            using (b.Braces)
            {
                b.AppendLine("Debug.LogWarning(\"Required field _Name is not set\");");
                ReturnWithFinish(b);
            }

            /*
            b.AppendLine("var meta = BGRepo.I.GetMeta(\"$\");", meta.Name);
            b.AppendLine("if (meta == null)");
            using (b.Braces)
            {
                b.AppendLine("Debug.LogWarning(\"No meta found, name=$\");", meta.Name);
                ReturnWithFinish(b);
            }
            */

            if (UseCodeGenAddon) b.AppendLine("var entity = $.GetEntity(_Name.Value);", generator.addonCodeGen.GetMetaTypeWithPackage(meta.Name)); 
            else b.AppendLine("var entity = $[_Name.Value];", BGExtensionClassesMeta.MetaPropertyName);

            b.AppendLine("if (entity == null)");
            using (b.Braces)
            {
                if (useWarningIfNotFound) b.AppendLine("Debug.LogWarning(\"No entity found, name=\" + _Name.Value);");
                else
                {
                    GetAdditionalIndexField(b, "-1");
                    FireNotFoundEvent(b);
                }

                ReturnWithFinish(b);
            }

            b.AppendLine("var $ = entity.Index;", VarIndex);
        }

    }
}