/*
<copyright file="BGBehaviorMetaAV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGBehaviorMetaAV1 : BGBehaviorV1
    {
        //not used?
        private static readonly Dictionary<string, Type> metaClass2Processor = new Dictionary<string, Type>();

        // static BGBehaviorMetaAV1() => BGLocalizationEditorUglyHacks.BehaviorCustomProcessors(metaClass2Processor);
        private CustomProcessorI customProcessor;
        protected virtual BGBehaviorLocatorV1 Locator => null;
        protected new BuildContext context;
        
        public new BuildContext Context => context;
        protected BGBehaviorMetaAV1(BuildContext context) : base(context)
        {
            this.context = context;
            ClassName = context.ClassNameProvider(context.Meta.Name) + context.operation;
            AddNodeDescription(context);

            Add(new BGExtensionClassesMetaProperty(context.Meta, context.AddonCodeGen, BGAddonCodeGen.InitializationStrategyEnum.OnDemand));

            Locator?.Declare(this);

            if (metaClass2Processor.TryGetValue(context.Meta.GetType().FullName, out var customProcessorType)) customProcessor = Activator.CreateInstance(customProcessorType) as CustomProcessorI;
            customProcessor?.Build(this);
        }

        protected override void OnStartMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            Locator?.OnStart(this, b);
            customProcessor?.Definition(this, b);
        }

        protected void ForEachField(Action<FieldProcessor> action, bool forSet = false) => ForEachField(context.Meta.FindFields(), action, context.FieldNameProvider, forSet);
        
        public class BuildContext : BGBehaviorV1.BuildContext
        {
            public readonly BGMetaEntity Meta;
            public readonly string category;
            public readonly string operation;
            public readonly string package;
            public readonly Func<BGField, string> FieldNameProvider;
            public readonly Func<string, string> ClassNameProvider;
            public readonly BGAddonCodeGen AddonCodeGen;

            public BuildContext(int version, BGMetaEntity meta, Func<BGField, string> fieldNameProvider, 
                Func<string, string> classNameProvider, string category, string operation, string package, BGAddonCodeGen addonCodeGen) 
            {
                Meta = meta;
                this.category = category;
                this.operation = operation;
                this.package = package;
                ClassNameProvider = classNameProvider;
                FieldNameProvider = fieldNameProvider;
                AddonCodeGen = addonCodeGen;
            }

            public override string NodeBase => Meta.Name;
            public override string NodeName => operation;
            public override string Description => NodeBase + "." + operation + (Meta.Comment==null?"":" '" + Meta.Comment.Replace('\"', '\'') + "'");
            public override string Category => category;
            public override string Package => package;
        }

    }
}