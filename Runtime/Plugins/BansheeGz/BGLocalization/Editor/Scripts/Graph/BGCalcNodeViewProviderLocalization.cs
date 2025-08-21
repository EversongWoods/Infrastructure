/*
<copyright file="BGCalcNodeViewProviderLocalization.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcNodeViewProviderLocalization : BGCalcNodeViewFactory.BGCalcNodeViewProvider
    {
        public Type Type => typeof(BGCalcUnitGetLocalizedValue);

        public BGCalcNodeView Create(BGCalcGraphView graph, BGCalcUnitI unit)
        {
            return new BGCalcNodeViewRowBased(graph, (BGCalcUnitGetLocalizedValue)unit, -1);
        }
    }
}