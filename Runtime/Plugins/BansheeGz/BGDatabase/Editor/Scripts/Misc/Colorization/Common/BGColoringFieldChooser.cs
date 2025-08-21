/*
<copyright file="BGColoringFieldChooser.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGColoringFieldChooser : BGListView<BGField>
    {
        private readonly BGMetaEntity meta;
        private readonly List<BGField> fields = new List<BGField>();
        public BGColoringFieldChooser(BGMetaEntity meta, Predicate<BGField> filter) : base("Fields", null)
        {
            Provider = () =>
            {
                meta.FindFields(fields, filter);
                return fields;
            };
        }
    }
}