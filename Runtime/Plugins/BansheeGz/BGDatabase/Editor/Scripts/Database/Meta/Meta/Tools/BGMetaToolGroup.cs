/*
<copyright file="BGMetaToolGroup.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaToolGroup
    {
        public readonly List<BGMetaToolA> Tools = new List<BGMetaToolA>();

        public BGMetaToolGroup(params BGMetaToolA[] tools) => Tools.AddRange(tools);
    }
}