/*
<copyright file="BGDsJson.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

//DO NOT CHANGE NAMESPACE! we are stuck here cause class is stored inside settings

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// Data source for JSON format
    /// </summary>
    [Descriptor(Name = "Json", SupportSettings = false)]
    public partial class BGDsJson : BGDsFileBased
    {
        /// <inheritdoc/>
        public override bool RequireMergeSettings => false;
    }
}