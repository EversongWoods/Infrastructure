/*
<copyright file="BGButtonTextInitRequest.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGButtonTextInitRequest
    {
        public readonly BGField Field;
        public readonly IDictionary<string, string> Parameters;

        public BGButtonTextInitRequest(BGField field, IDictionary<string, string> parameters)
        {
            Field = field;
            Parameters = parameters;
        }
    }
}