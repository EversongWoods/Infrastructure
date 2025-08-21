/*
<copyright file="BGBehaviorLocatorV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


namespace Origine.BGDatabase.Editor
{
    public abstract class BGBehaviorLocatorV1
    {
        public abstract void Declare(BGBehaviorV1 builder);

        public abstract void OnStart(BGBehaviorV1 clazz, BGCodeGenBuilder.BuilderI b);
        public abstract void EnsureEntityIndex(BGCodeGenBuilder.BuilderI b);

        protected void Failure(BGCodeGenBuilder.BuilderI b, string message)
        {
            using (b.Braces)
            {
                b.AppendLine("LogFailure(\"" + message + "\");");
                b.AppendLine("return Status.Failure;");
            }
        }

        public class LocateById : BGBehaviorLocatorV1
        {
            public override void EnsureEntityIndex(BGCodeGenBuilder.BuilderI b)
            {
                b.AppendLine("var __idStr = $.Value;", BGBehaviorV1.IdFieldName);
                b.AppendLine("if(!BGId.TryParse(__idStr, out var __id))", BGBehaviorV1.IdFieldName);
                Failure(b, "Can not parse ID value='\" + __idStr + \"'");
                b.AppendLine("var $ = $.GetEntity(__id);", BGBehaviorV1.EntityVarName, BGExtensionClassesMeta.MetaPropertyName, BGBehaviorV1.IdFieldName);
                b.AppendLine("if($ == null)", BGBehaviorV1.EntityVarName);
                Failure(b, "Can not find entity with ID='\" + __id + \"'");
                b.AppendLine("var $ = $.Index;", BGBehaviorV1.IndexVarName, BGBehaviorV1.EntityVarName);
            }

            public override void Declare(BGBehaviorV1 builder)
            {
                builder.AddVariable(BGBehaviorV1.IdFieldName, "string", 0);
                if (builder is BGBehaviorGetterV1) builder.AddVariableWithInclude(BGBehaviorV1.IndexFieldName, "int");
            }

            public override void OnStart(BGBehaviorV1 clazz, BGCodeGenBuilder.BuilderI b)
            {
                if (clazz is BGBehaviorGetterV1)
                    clazz.CheckInclude(b, BGBehaviorV1.IndexFieldName, () => b.AppendLine("$.Value = __index;", BGBehaviorV1.IndexFieldName));
            }
        }

        public class LocateByIndex : BGBehaviorLocatorV1
        {
            public override void EnsureEntityIndex(BGCodeGenBuilder.BuilderI b)
            {
                b.AppendLine("var $ = $.Value;", BGBehaviorV1.IndexVarName, BGBehaviorV1.IndexFieldName);
                b.AppendLine("if( $ < 0 || $ >= $.CountEntities)", BGBehaviorV1.IndexVarName, BGBehaviorV1.IndexVarName,
                    BGExtensionClassesMeta.MetaPropertyName);
                Failure(b, "Entity index \" + " + BGBehaviorV1.IndexVarName + " +  \"is out of range");
            }

            public override void Declare(BGBehaviorV1 builder)
            {
                builder.AddVariable(BGBehaviorV1.IndexFieldName, "int", 0);
                if (builder is BGBehaviorGetterV1) builder.AddVariableWithInclude(BGBehaviorV1.IdFieldName, "string");
            }

            public override void OnStart(BGBehaviorV1 clazz, BGCodeGenBuilder.BuilderI b)
            {
                if (clazz is BGBehaviorGetterV1)
                    clazz.CheckInclude(b, BGBehaviorV1.IdFieldName, () =>
                    {
                        b.AppendLine("var __id = $.FindEntityId(__index);", BGExtensionClassesMeta.MetaPropertyName);
                        b.AppendLine("$.Value = __id.IsEmpty? null :__id.ToString();", BGBehaviorV1.IdFieldName);
                    });
            }
        }

        public class LocateByName : BGBehaviorLocatorV1
        {
            public override void EnsureEntityIndex(BGCodeGenBuilder.BuilderI b)
            {
                b.AppendLine("var $ = $.GetEntity($.Value);", BGBehaviorV1.EntityVarName, BGExtensionClassesMeta.MetaPropertyName, BGBehaviorV1.NameFieldName);
                b.AppendLine("if($ == null)", BGBehaviorV1.EntityVarName);
                Failure(b, "Can not find entity with name='\" + " + BGBehaviorV1.NameFieldName + ".Value + \"'");
                b.AppendLine("var $ = $.Index;", BGBehaviorV1.IndexVarName, BGBehaviorV1.EntityVarName);
            }

            public override void Declare(BGBehaviorV1 builder)
            {
                builder.AddVariable(BGBehaviorV1.NameFieldName, "string", 0);
                if (builder is BGBehaviorGetterV1)
                {
                    builder.AddVariableWithInclude(BGBehaviorV1.IndexFieldName, "int");
                    builder.AddVariableWithInclude(BGBehaviorV1.IdFieldName, "string");
                }
            }

            public override void OnStart(BGBehaviorV1 clazz, BGCodeGenBuilder.BuilderI b)
            {
                if (clazz is BGBehaviorGetterV1)
                {
                    clazz.CheckInclude(b, BGBehaviorV1.IndexFieldName,
                        () => b.AppendLine("$.Value = $;", BGBehaviorV1.IndexFieldName, BGBehaviorV1.IndexVarName));
                    clazz.CheckInclude(b, BGBehaviorV1.IdFieldName, 
                        () => b.AppendLine("$.Value = $.Id.ToString();", BGBehaviorV1.IdFieldName, BGBehaviorV1.EntityVarName));
                }
            }
        }
    }
}