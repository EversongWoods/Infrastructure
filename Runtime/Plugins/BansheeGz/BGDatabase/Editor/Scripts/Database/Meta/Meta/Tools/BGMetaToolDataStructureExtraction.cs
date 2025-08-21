/*
<copyright file="BGMetaToolDataStructureExtraction.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaToolDataStructureExtraction : BGMetaToolA
    {
        public override string Name => "Data structure extraction wizard";
        public override void Run(BGMetaEntity meta, Vector2 currentMousePosition) => BGFieldsExtractionWizard.Open(meta);
    }
}