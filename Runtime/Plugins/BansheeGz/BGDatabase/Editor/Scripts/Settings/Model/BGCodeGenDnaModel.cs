/*
<copyright file="BGCodeGenDnaModel.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    [Serializable]
    public partial class BGCodeGenDnaModel : BGCodeGenModel
    {
        public string RepoClass;
        public string InstanceName = "I";
        public string SourceFile;
    }
}