/*
<copyright file="BGCopyPasteProcessorRegistry.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;

namespace Origine.BGDatabase.Editor
{
    public class BGCopyPasteProcessorRegistry
    {
        private static BGCopyPasteProcessorRegistry Instance = new BGCopyPasteProcessorRegistry();
        private readonly List<BGCopyPasteProcessorI> prototypes = new List<BGCopyPasteProcessorI>();
        public static BGCopyPasteProcessorI GetProcessor(BGField field)
        {
            Instance = Instance ?? new BGCopyPasteProcessorRegistry();
            return Instance.Get(field);
        }
        public static void AddProcessor(BGCopyPasteProcessorI processor)
        {
            Instance = Instance ?? new BGCopyPasteProcessorRegistry();
            Instance.Add(processor);
        }

        private void Add(BGCopyPasteProcessorI processor) => prototypes.Add(processor);

        private BGCopyPasteProcessorRegistry()
        {
            prototypes.Add(new BGCopyPasteProcessorSimple());
            prototypes.Add(new BGCopyPasteProcessorUnityAsset());
            prototypes.Add(new BGCopyPasteProcessorEnum());
            prototypes.Add(new BGCopyPasteProcessorEnumList());
            prototypes.Add(new BGCopyPasteProcessorHashtable());
            prototypes.Add(new BGCopyPasteProcessorNested());
            prototypes.Add(new BGCopyPasteProcessorSingleTableRelation());
            prototypes.Add(new BGCopyPasteProcessorManyTableRelation());
            BGLocalizationEditorUglyHacks.AddCopyPasteProcessors(prototypes);
        }

        private BGCopyPasteProcessorI Get(BGField field)
        {
            var prototype = prototypes.FirstOrDefault(processor => processor.IsSupported(field));
            if (prototype == null) return new BGCopyPasteProcessorDefault();
            return (BGCopyPasteProcessorI) Activator.CreateInstance(prototype.GetType());
        }
    }
}