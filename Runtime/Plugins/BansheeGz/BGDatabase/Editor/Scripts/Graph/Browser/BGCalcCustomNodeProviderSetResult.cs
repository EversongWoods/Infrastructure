/*
<copyright file="BGCalcCustomNodeProviderSetResult.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcCustomNodeProviderSetResult : BGCalcCustomNodeProviderI
    {
        public IEnumerable<BGCalcUnitDefinition> GetDefinitions(BGCalcGraphViewContext context)
        {
            if (context.ResultCode == null) return null;
            if (context.ContextType == BGCalcGraphTypeEnum.Action) return null;

            var result = new List<BGCalcUnitDefinition>();

            var definition = BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitSetResult), "Special/Set result");
            definition.CreateDelegate = () =>
            {
                var unit = new BGCalcUnitSetResult();
                unit.Init(context.ResultCode);
                return unit;
            };
            result.Add(definition);

            return result;
        }
    }
}