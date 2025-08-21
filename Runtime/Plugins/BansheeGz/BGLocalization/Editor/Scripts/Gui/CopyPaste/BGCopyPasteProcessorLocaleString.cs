using System;

namespace Origine.BGDatabase.Editor
{
    public class BGCopyPasteProcessorLocaleString : BGCopyPasteProcessorA
    {
        private string value;
        public override bool IsSupported(BGField field) => field is BGFieldLocaleStringA;

        public override void Copy(BGField fromField, BGEntity entity)
        {
            var fromFieldString = (BGFieldLocaleStringA)fromField;
            value = fromFieldString[entity.Index];
        }

        public override void Paste(BGField toField, BGEntity entity)
        {
            if(!(toField is BGFieldLocaleStringA toFieldString)) throw new Exception($"Incompatible fields!");
            toFieldString[entity.Index] = value;
            toField.FireValueChanged(entity);
        }

        public override void Clear(BGField fromField, BGEntity entity) => fromField.ClearValue(entity.Index);
    }
}