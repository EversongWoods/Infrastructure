using System;

namespace Origine.BGDatabase.Editor
{
    public class BGCopyPasteProcessorLocalized : BGCopyPasteProcessorA
    {
        private BGField fromField;
        private BGCopyPasteProcessorI delegateProcessor;
        public override bool IsSupported(BGField field) => field is BGFieldLocalizedI;

        public override void Copy(BGField fromField, BGEntity entity)
        {
            this.fromField = fromField;
            var toEntity = GetDelegates(fromField, entity, out var localeField);
            delegateProcessor = BGCopyPasteProcessorRegistry.GetProcessor(localeField);
            delegateProcessor.Copy(localeField, toEntity);
        }

        public override void Paste(BGField toField, BGEntity entity) 
        {
            if (!ReferenceEquals(fromField, toField)) ThrowIncompatible(toField);
            if (delegateProcessor == null) throw new Exception("Delegate is null");
            ThrowIfSystem(toField);
            var toEntity = GetDelegates(fromField, entity, out var localeField);
            delegateProcessor.Paste(localeField, toEntity);
        }

        public override void Clear(BGField fromField, BGEntity entity) 
        {
            if (delegateProcessor == null) throw new Exception("Delegate is null");
            var toEntity = GetDelegates(fromField, entity, out var localeField);
            delegateProcessor.Clear(localeField, toEntity);
        }

        private static BGEntity GetDelegates(BGField fromField, BGEntity entity, out BGField localeField)
        {
            var localized = (BGFieldLocalizedI)fromField;
            var toEntity = localized.GetTo(entity.Index);
            if(toEntity == null) throw new Exception("Can not get delegate entity");
            localeField = toEntity.Meta.GetField(BGAddonLocalization.DefaultRepoCurrentLocale);
            if(localeField == null) throw new Exception("Can not get delegate field");
            return toEntity;
        }
    }
}