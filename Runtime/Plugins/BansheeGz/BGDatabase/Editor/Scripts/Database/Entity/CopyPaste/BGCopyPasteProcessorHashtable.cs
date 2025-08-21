/*
<copyright file="BGCopyPasteProcessorHashtable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGCopyPasteProcessorHashtable : BGCopyPasteProcessorDefault
    {
        public override bool IsSupported(BGField field) => field is BGFieldHashtableContract;

        //can we check field's key and values types and allow copying?
        /*
        public override void Paste(BGField toField, BGEntity entity)
        {
            base.Paste(toField, entity);
            
        }
    */
    }
}