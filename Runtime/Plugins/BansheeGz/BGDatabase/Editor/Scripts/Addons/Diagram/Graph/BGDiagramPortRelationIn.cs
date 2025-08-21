/*
<copyright file="BGDiagramPortRelationIn.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGDiagramPortRelationIn: BGDiagramPortA
    {
        public BGDiagramPortRelationIn(BGId metaId, BGAbstractRelationI relation)
            : base(true, false, ((BGField)relation).ValueType)
        {
            var field = ((BGField)relation);
            portName = $"{field.FullName}";
            name = GetPortName(metaId, field);
        }

        public static string GetPortName(BGId targetMetaId, BGField field) => field.Id.ToString() + targetMetaId;
    }
}