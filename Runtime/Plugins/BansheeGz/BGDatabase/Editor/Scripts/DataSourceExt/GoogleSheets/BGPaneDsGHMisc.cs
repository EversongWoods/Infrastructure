/*
<copyright file="BGPaneDsGHMisc.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneDsGHMisc : BGTabbedViewCompact
    {
        public BGPaneDsGHMisc(BGDsGoogleSheets ds) : base(Array.Empty<string>(), Array.Empty<BGView>())
        {
            ExpandHeight = true;

            Add("Locale", new BGPaneDsGHLocale(ds));
            Add("Nested relations", new BGDsNestedWithFullPathView(ds.NestedIdsFullPath , ds.TrimNestedIdsFullPath));
            Add("Formula fields", new BGDsFormulaByValueView(ds.FormulaIdsByValue , ds.TrimFormulaIdsByValue));
        }
    }
}