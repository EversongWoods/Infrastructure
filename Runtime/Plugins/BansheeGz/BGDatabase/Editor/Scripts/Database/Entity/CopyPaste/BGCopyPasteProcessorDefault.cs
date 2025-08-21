using System;

namespace Origine.BGDatabase.Editor
{
    //restrictive implementation- only the same field
    public class BGCopyPasteProcessorDefault : BGCopyPasteProcessorA
    {
        protected byte[] value;
        protected BGField fromField;
        public override bool IsSupported(BGField field) => true;
        public override void Copy(BGField fromField, BGEntity entity)
        {
            this.fromField = fromField;
            value = fromField.ToBytes(entity.Index);
        }

        public override void Paste(BGField toField, BGEntity entity)
        {
            if (!ReferenceEquals(fromField, toField)) ThrowIncompatible(toField);
            ThrowIfSystem(toField);
            PasteInternal(toField, entity);
        }

        public override void Clear(BGField fromField, BGEntity entity) => fromField.ClearValue(entity.Index);

        protected void PasteInternal(BGField toField, BGEntity entity)
        {
            toField.FromBytes(entity.Index, new ArraySegment<byte>(value ?? Array.Empty<byte>()));
            toField.FireValueChanged(entity);
        }
    }
}