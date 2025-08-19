/*
<copyright file="BGCodeGenModel.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    [Serializable]
    public partial class BGCodeGenModel
    {
        public string GeneratorClass;
        public string ClassesNamePrefix;
        public string FieldsNamePrefix;
        public string Package;
    }
}