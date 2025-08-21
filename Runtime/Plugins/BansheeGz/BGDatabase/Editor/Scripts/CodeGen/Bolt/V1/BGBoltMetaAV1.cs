/*
<copyright file="BGBoltMetaAV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGBoltMetaAV1 : BGBoltV1
    {
        private static readonly Dictionary<string, Type> metaClass2Processor = new Dictionary<string, Type>();

        static BGBoltMetaAV1() => BGLocalizationEditorUglyHacks.BoltCustomProcessors(metaClass2Processor);
        private CustomProcessorI customProcessor;
        protected virtual BGBoltLocatorV1 Locator => null;
        protected new BuildContext context;
        
        public new BuildContext Context => context;
        protected BGBoltMetaAV1(BuildContext context, string classNamePostfix = null) : base(context)
        {
            this.context = context;
            ClassName = context.ClassNameProvider(context.Meta.Name) + (classNamePostfix ?? "");
         
            Add(new BGExtensionClassesMetaProperty(context.Meta, context.AddonCodeGen, BGAddonCodeGen.InitializationStrategyEnum.OnDemand));

            var locator = Locator;
            if (locator != null)
            {
                AddInput( locator.FieldName);
                locator.AddGetIndexMethod(this);
            }

            
            if (metaClass2Processor.TryGetValue(context.Meta.GetType().FullName, out var customProcessorType)) customProcessor = Activator.CreateInstance(customProcessorType) as CustomProcessorI;
            customProcessor?.Build(this);
        }

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            var locator = Locator;
            if (locator != null)
            {
                var locatorFieldName = locator.FieldName;
                var locatorFieldType = locator.FieldType;

                //default
                string defaultValue = null;
                switch (locatorFieldType)
                {
                    case "int":
                    {
                        defaultValue = "-1";
                        break;
                    }
                    case "string":
                    {
                        defaultValue = "\"\"";
                        break;
                    }
                }

                NewInput(b, locatorFieldName, locatorFieldType, defaultValue);
            }
            customProcessor?.Definition(this, b);
        }

        protected void ForEachField(Action<FieldProcessor> action, bool forSet = false) => ForEachField(context.Meta.FindFields(), action, context.FieldNameProvider, forSet);
        
        public class BuildContext : BGBoltV1.BuildContext
        {
            public readonly BGMetaEntity Meta;
            public readonly BGAddonCodeGen AddonCodeGen;
            public readonly Func<BGField, string> FieldNameProvider;
            public readonly Func<string, string> ClassNameProvider;

            public BuildContext(int version, BGMetaEntity meta, Func<BGField, string> fieldNameProvider, Func<string, string> classNameProvider, string category, BGAddonCodeGen addonCodeGen) 
                : base(category)
            {
                Meta = meta;
                ClassNameProvider = classNameProvider;
                FieldNameProvider = fieldNameProvider;
                AddonCodeGen = addonCodeGen;
            }
        }

    }
}