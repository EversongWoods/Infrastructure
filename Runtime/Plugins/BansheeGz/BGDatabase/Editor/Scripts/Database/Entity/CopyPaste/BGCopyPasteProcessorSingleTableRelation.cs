namespace Origine.BGDatabase.Editor
{
    public class BGCopyPasteProcessorSingleTableRelation : BGCopyPasteProcessorDefault
    {
        public override bool IsSupported(BGField field) => field is BGFieldRelationSingleContract || field is BGFieldRelationMultipleContract;

        public override void Paste(BGField toField, BGEntity entity)
        {
            if (!BGReplacementUtils.AreFieldTypesEqual(fromField, toField)) ThrowIncompatible(toField);
            ThrowIfSystem(toField);
            var fromRelation = (BGRelationI)fromField;
            var toRelation = (BGRelationI)toField;
            if (!ReferenceEquals(fromRelation.RelatedMeta, toRelation.RelatedMeta)) ThrowIncompatible(toField);
            PasteInternal(toField, entity);
        }
    }
}