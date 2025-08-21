using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGPlaymakerActionByIndexBase : BGPlaymakerActionWithFields
    {
        protected BGPlaymakerRegistry.CustomPlaymakerProcessor customProcessor;
        protected BGPlaymakerActionByIndexBase(BGMetaEntity meta, string className, string tooltip, string beforeReset, string afterReset, 
            BGPlaymakerRegistry.CustomPlaymakerProcessor customProcessor, bool forSet, BGPlaymakerActionsGenerator generator) 
            : base(meta, className, tooltip, b =>
            {
                //entity Index
                b.Add(new BGCodeGenClass.Property
                {
                    IsPublic = true,
                    VariableName = "_Index",
                    Type = "FsmInt",
                    Attributes = new List<BGCodeGenClass.Attribute>(new[]
                    {
                        new BGCodeGenClass.Attribute("RequiredField"),
//                    new BGCodeGenClass.Attribute("UIHint", "UIHint.Variable"),
                        new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", "\"Entity index\"")
                    })
                });
            }, b => b.AppendLine("_Index = new FsmInt{UseVariable = true};"), beforeReset, afterReset, customProcessor, forSet, generator)
        {
            this.customProcessor = customProcessor;
        }
        
        protected void GetEntityByIndex(BGCodeGenBuilder.BuilderI b, BGMetaEntity meta, bool fireEventIfNotFound)
        {
            b.AppendLine("if (_Index.IsNone)");
            using (b.Braces)
            {
                b.AppendLine("Debug.LogWarning(\"Required field _Index is not set\");");
                ReturnWithFinish(b);
            }

            b.AppendLine("var $ = _Index.Value;", VarIndex);

            if (UseCodeGenAddon) b.AppendLine("if ($ < 0 || $ >= $.CountEntities)", VarIndex, VarIndex, generator.addonCodeGen.GetMetaTypeWithPackage(meta.Name));
            else b.AppendLine("if ($ < 0 || $ >= $.CountEntities)", VarIndex, VarIndex, BGExtensionClassesMeta.MetaPropertyName);
            
            using (b.Braces)
            {
                b.AppendLine("Debug.LogError(\"_Index is out of range, it's < 0 or >= entities count.\");");
                if (fireEventIfNotFound) FireNotFoundEvent(b);
                ReturnWithFinish(b);
            }

            if (UseCodeGenAddon) b.AppendLine("var entity = $.GetEntity($);", generator.addonCodeGen.GetMetaTypeWithPackage(meta.Name), VarIndex); 
        }
    }
}