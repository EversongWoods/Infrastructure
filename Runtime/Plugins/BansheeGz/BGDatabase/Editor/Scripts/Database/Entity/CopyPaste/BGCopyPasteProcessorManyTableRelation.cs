using System.Collections.Generic;
using System.Linq;

namespace Origine.BGDatabase.Editor
{
    public class BGCopyPasteProcessorManyTableRelation : BGCopyPasteProcessorDefault
    {
        public override bool IsSupported(BGField field) => field is BGFieldManyRelationsSingleContract || field is BGFieldManyRelationsMultiple;

        public override void Paste(BGField toField, BGEntity entity)
        {
            if (!BGReplacementUtils.AreFieldTypesEqual(fromField, toField)) ThrowIncompatible(toField);
            ThrowIfSystem(toField);
            var fromRelation = (BGManyTablesRelationI)fromField;
            var toRelation = (BGManyTablesRelationI)toField;
            if(!ListsCompatible(fromRelation.RelatedMetas, toRelation.RelatedMetas)) ThrowIncompatible(toField);
            PasteInternal(toField, entity);
        }

        private bool ListsCompatible(List<BGMetaEntity> fromMetas, List<BGMetaEntity> toMetas) => fromMetas.All(toMetas.Contains);
    }
}