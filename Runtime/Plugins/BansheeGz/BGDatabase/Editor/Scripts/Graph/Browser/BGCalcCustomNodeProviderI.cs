/*
<copyright file="BGCalcCustomNodeProviderI.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public interface BGCalcCustomNodeProviderI
    {
        IEnumerable<BGCalcUnitDefinition> GetDefinitions(BGCalcGraphViewContext context);
    }
}