/*
<copyright file="BGMergerEntityFields.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    //handles cell values copying
    public abstract class BGMergerEntityCopyHandler
    {
        protected readonly List<BGMergerEntityCopyHandlerMatching.FieldsMappings> mappings = new List<BGMergerEntityCopyHandlerMatching.FieldsMappings>();

        private readonly BGMergeSettingsEntity.CopyValueContext copyContext;
        private readonly BGMergeSettingsEntity.ICopyValueProcessor copyProcessor;

        protected BGMergerEntityCopyHandler(BGMergerEntityController controller)
        {
            if (controller?.CopyValueProcessor != null)
            {
                copyProcessor = controller.CopyValueProcessor;
                copyContext = new BGMergeSettingsEntity.CopyValueContext();
            }
        }

        protected void Add(BGField fieldFrom, BGField fieldTo, bool fireEvents)
        {
            BGMergeSettingsEntity.ICopyValueProcessor copyHandler = null;
            if (copyProcessor != null)
            {
                copyContext.FieldFrom = fieldFrom;
                copyContext.FieldTo = fieldTo;
                copyContext.FireEvent = fireEvents;
                if (copyProcessor.ShouldBeProcessed(copyContext)) copyHandler = copyProcessor;
            }

            mappings.Add(new BGMergerEntityCopyHandlerMatching.FieldsMappings(fieldFrom, fieldTo, copyHandler, copyHandler == null ? null : copyContext, fireEvents));
        }
    }

    public class BGMergerEntityCopyHandlerMissing : BGMergerEntityCopyHandler
    {
        internal BGMergerEntityCopyHandlerMissing(BGMetaEntity metaFrom, BGMetaEntity metaTo, Predicate<BGField> filter, BGMergerEntityController controller)
            : base(controller)
        {
            metaTo.ForEachField(fieldTo =>
            {
                if (filter != null && !filter(fieldTo)) return;
                var fieldFrom = metaFrom.GetField(fieldTo.Id, false);
                if (fieldFrom == null) return;
                Add(fieldFrom, fieldTo, false);
            });
        }

        public void CopyValues(BGEntity fromEntity, BGEntity toEntity)
        {
            foreach (var mapping in mappings) mapping.Copy(fromEntity, toEntity);
        }
    }

    public class BGMergerEntityCopyHandlerMatching : BGMergerEntityCopyHandler
    {
        private readonly bool fieldUpdateControllerEnabled;
        private readonly BGMergerEntityController controller;

        internal  BGMergerEntityCopyHandlerMatching(BGMetaEntity metaFrom, BGMetaEntity metaTo,
            Predicate<BGField> filter, BGMergerEntityController controller, bool fireEvents)
            : base(controller)
        {
            if (filter == null) throw new Exception("Filter can not be null");
            this.controller = controller;
            fieldUpdateControllerEnabled = controller?.OnBeforeFieldUpdateDefined == true;

            metaTo.ForEachField(fieldTo =>
            {
                var fieldFrom = metaFrom.GetField(fieldTo.Id, false);
                if (fieldFrom == null) return;
                if (!filter(fieldFrom)) return;
                Add(fieldFrom, fieldTo, fireEvents);
            });
        }

        public Tuple<int, int> CopyValues(BGEntity fromEntity, BGEntity toEntity)
        {
            var updatedFieldsCount = 0;
            var fieldUpdateCancelled = 0;

            foreach (var mapping in mappings)
            {
                if (fieldUpdateControllerEnabled && controller.OnBeforeFieldUpdate(mapping.FieldFrom, mapping.FieldTo, fromEntity, toEntity))
                {
                    fieldUpdateCancelled++;
                    continue;
                }

                updatedFieldsCount++;
                mapping.Copy(fromEntity, toEntity);
            }

            return new Tuple<int, int>(updatedFieldsCount, fieldUpdateCancelled);
        }

        public class FieldsMappings
        {
            public readonly BGField FieldFrom;
            public readonly BGField FieldTo;
            private readonly BGMergeSettingsEntity.ICopyValueProcessor processor;
            private readonly BGMergeSettingsEntity.CopyValueContext copyContext;
            private readonly BGCopyCellRequest request;

            internal FieldsMappings(BGField fieldFrom, BGField fieldTo, BGMergeSettingsEntity.ICopyValueProcessor processor,
                BGMergeSettingsEntity.CopyValueContext copyContext, bool fireEvents)
            {
                this.FieldFrom = fieldFrom;
                this.FieldTo = fieldTo;
                this.processor = processor;
                this.copyContext = copyContext;
                request = new BGCopyCellRequest { FromField = FieldFrom, FireEvent = fireEvents};
            }

            public void Copy(BGEntity fromEntity, BGEntity toEntity)
            {
                if (processor != null)
                {
                    copyContext.FieldFrom = FieldFrom;
                    copyContext.FieldTo = FieldTo;
                    copyContext.EntityFrom = fromEntity;
                    copyContext.EntityTo = toEntity;
                    if (processor.Process(copyContext)) return;
                }

                request.FromEntityIndex = fromEntity.Index;
                request.ToEntityIndex = toEntity.Index;
                FieldTo.CopyValue(request);
            }
        }
    }
}