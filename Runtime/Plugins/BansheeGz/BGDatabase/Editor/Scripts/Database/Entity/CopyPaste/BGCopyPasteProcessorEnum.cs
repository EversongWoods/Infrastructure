using System;

namespace Origine.BGDatabase.Editor
{
    public class BGCopyPasteProcessorEnum : BGCopyPasteProcessorDefault
    {
        public override bool IsSupported(BGField field) => field is BGFieldEnumI;
        public override void Paste(BGField toField, BGEntity entity)
        {
            var toEnumField = toField as BGFieldEnumI;
            if(toEnumField == null) throw new Exception("Enum field is required");
            ThrowIfSystem(toField);
            if (((BGFieldEnumI)fromField).EnumType != toEnumField.EnumType) throw new Exception("Incompatible enum types"); 
            PasteInternal(toField, entity);
        }
    }
}