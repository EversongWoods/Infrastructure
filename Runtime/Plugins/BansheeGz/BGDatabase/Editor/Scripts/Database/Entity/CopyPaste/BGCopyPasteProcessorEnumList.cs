using System;

namespace Origine.BGDatabase.Editor
{
    public class BGCopyPasteProcessorEnumList : BGCopyPasteProcessorDefault
    {
        public override bool IsSupported(BGField field) => field is BGFieldEnumList;
        public override void Paste(BGField toField, BGEntity entity)
        {
            var toEnumField = toField as BGFieldEnumList;
            if(toEnumField == null) ThrowIncompatible(toField);
            ThrowIfSystem(toField);
            if(((BGFieldEnumList)fromField).EnumType != toEnumField.EnumType) ThrowIncompatible(toField);
            PasteInternal(toField, entity);
        }
    }
}