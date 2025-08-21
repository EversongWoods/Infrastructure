/*
<copyright file="BGCodeGenBoltModel.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.EF
{
    [Serializable]
    public class BGCodeGenFlowCanvasModel : BGCodeGenModel
    {
        public string SourceFile;
        public string UnitCategory = "Origine";
    }
}