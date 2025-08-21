using System;

namespace Origine.BGDatabase.Editor
{
    public class BGCopyPasteProcessorLocale : BGCopyPasteProcessorA
    {
        private byte[] value;
        private BGFieldLocaleWithDelegateI fromField;
        public override bool IsSupported(BGField field) => field is BGFieldLocaleWithDelegateI;

        public override void Copy(BGField fromField, BGEntity entity)
        {
            this.fromField = (BGFieldLocaleWithDelegateI)fromField;
            var index = this.fromField.EnsureDelegateEntity(entity.Id);
            value = this.fromField.FieldDelegate.ToBytes(index);
        }

        public override void Paste(BGField toField, BGEntity entity)
        {
            if (fromField.GetType() != toField.GetType()) throw new Exception("Not compatible!");
            var toDelegate = (BGFieldLocaleWithDelegateI)toField;
            var index = toDelegate.EnsureDelegateEntity(entity.Id);
            toDelegate.FieldDelegate.FromBytes(index, new ArraySegment<byte>(value ?? Array.Empty<byte>()));
            toField.FireValueChanged(entity);
        }

        public override void Clear(BGField fromField, BGEntity entity)
        {
            var fromDelegate = (BGFieldLocaleWithDelegateI)fromField;   
            var index = fromDelegate.EnsureDelegateEntity(entity.Id);
            fromDelegate.FieldDelegate.ClearValue(index);
        }
    }
}