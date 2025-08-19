/*
<copyright file="BGFlowCanvasMetaAV1.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGFlowCanvasMetaAV1 : BGFlowCanvasV1
    {
        private static readonly Dictionary<string, Type> metaClass2Processor = new Dictionary<string, Type>();

        static BGFlowCanvasMetaAV1() => BGLocalizationEditorUglyHacks.FlowCanvasCustomProcessors(metaClass2Processor);

        private readonly BuildContext context;
        
        public virtual BGFlowCanvasLocatorV1 Locator => null;
        private readonly FlowCanvasCustomMetaProcessorI customProcessor;

        public new BuildContext Context => context;

        protected BGFlowCanvasMetaAV1(BuildContext context, string classNamePostfix) : base(context)
        {
            this.context = context;
            if (metaClass2Processor.TryGetValue(context.Meta.GetType().FullName, out var customProcessorType))
                customProcessor = Activator.CreateInstance(customProcessorType) as FlowCanvasCustomMetaProcessorI;
            
            ClassName = context.ClassNameProvider(context.Meta.Name) + (classNamePostfix ?? "");
            Add(BGExtensionClassesMeta.GetMetaProperty(context.Meta));

            var locator = Locator;
            locator?.AddGetIndexMethod(this);
            
            customProcessor?.Build(this);
        }

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            var locator = Locator;
            if (locator != null)
            {
                var locatorFieldName = locator.FieldName;
                var locatorFieldType = locator.FieldType;

                NewInput(b, locatorFieldName, locatorFieldType);
            }

            customProcessor?.Definition(this, b);
        }

        public void ForEachField(Action<FieldProcessor> action, bool forSet = false)
        {
            context.Meta.ForEachField(field =>
            {
                if (forSet && field.ReadonlyFinal) return;
                FieldProcessor processor;
                if (fieldType2Processor.TryGetValue(field.GetType(), out var processorType))
                {
                    processor = Activator.CreateInstance(processorType) as FieldProcessor;
                    if (forSet && processor.DoNoSupportSetter) return;
                }
                else
                {
                    if (forSet && !field.StoredValueIsTheSameAsValueType) return;
                    processor = new FieldProcessor();
                }

                processor.FlowCanvas = this;
                processor.Field = field;
                processor.FieldName = context.FieldNameProvider(field);
                action(processor);
            });
        }

        
        public class BuildContext : BGFlowCanvasV1.BuildContext 
        {
            public readonly BGMetaEntity Meta;
            public readonly Func<BGField, string> FieldNameProvider;
            public readonly Func<string, string> ClassNameProvider;

            public BuildContext(int version, BGMetaEntity meta, Func<BGField, string> fieldNameProvider, Func<string, string> classNameProvider, string category) : base(category)
            {
                Meta = meta;
                FieldNameProvider = fieldNameProvider;
                ClassNameProvider = classNameProvider;
            }
        }
        
        public interface FlowCanvasCustomMetaProcessorI
        {
            void Definition(BGFlowCanvasMetaAV1 flowCanvas, BGCodeGenBuilder.BuilderI builderI);
            void Build(BGFlowCanvasMetaAV1 flowCanvas);
        }

    }
}