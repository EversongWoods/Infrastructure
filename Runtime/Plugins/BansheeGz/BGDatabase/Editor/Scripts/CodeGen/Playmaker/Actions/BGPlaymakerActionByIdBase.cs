using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGPlaymakerActionByIdBase : BGPlaymakerActionWithFields
    {
        protected BGPlaymakerRegistry.CustomPlaymakerProcessor customProcessor;
        protected BGPlaymakerActionByIdBase(BGMetaEntity meta, string className, string tooltip,  
            string beforeReset, string afterReset, 
            BGPlaymakerRegistry.CustomPlaymakerProcessor customProcessor, 
            bool forSet, BGPlaymakerActionsGenerator generator) 
            : base(meta, className, tooltip, b =>
            {
                
                //entity Id
                b.Add(new BGCodeGenClass.Property
                {
                    IsPublic = true,
                    VariableName = "_Id",
                    Type = "FsmString",
                    Attributes = new List<BGCodeGenClass.Attribute>(new[]
                    {
//                    new BGCodeGenClass.Attribute("UIHint", "UIHint.Variable"),
                        new BGCodeGenClass.Attribute("RequiredField"),
                        new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", "\"Entity id\"")
                    })
                });

            }, b => b.AppendLine("_Id = new FsmString{UseVariable = true};"), beforeReset, afterReset, customProcessor, forSet, generator)
        {
            this.customProcessor = customProcessor;
        }
        
        protected void GetEntityById(BGCodeGenBuilder.BuilderI b, BGMetaEntity meta, bool useWarningIfNotFound)
        {
            b.AppendLine("if (_Id.IsNone || _Id.Value==null)");
            using (b.Braces)
            {
                b.AppendLine("Debug.LogWarning(\"Required field _Id is not set\");");
                ReturnWithFinish(b);
            }

            b.AppendLine("var $ = BGId.Empty;", VarId);
            b.AppendLine("try");
            using (b.Braces)
            {
                b.AppendLine("$ = new BGId(_Id.Value);", VarId);
            }

            b.AppendLine("catch");
            using (b.Braces)
            {
                b.AppendLine("Debug.LogWarning(\"Unable to parse id \" + _Id.Value);");
                ReturnWithFinish(b);
            }

            if (UseCodeGenAddon) b.AppendLine("var entity = $.GetEntity($);", generator.addonCodeGen.GetMetaTypeWithPackage(meta.Name), VarId);
            else b.AppendLine("var entity = $[$];", BGExtensionClassesMeta.MetaPropertyName, VarId);

            b.AppendLine("if (entity == null)");
            using (b.Braces)
            {
                if (useWarningIfNotFound) b.AppendLine("Debug.LogWarning(\"No entity found, id=\" + $);", VarId);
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