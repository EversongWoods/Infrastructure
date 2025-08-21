/*
<copyright file="BGCalcCustomNodeProviderGetCurrentEntity.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    //should we use a provider for this unit????
    public class BGCalcCustomNodeProviderGetCurrentEntity : BGCalcCustomNodeProviderI
    {
        public IEnumerable<BGCalcUnitDefinition> GetDefinitions(BGCalcGraphViewContext context)
        {
            if (context.ResultCode == null) return null;
            //current entity is available for calc fields only
            if (context.ContextType != BGCalcGraphTypeEnum.CalculatedField 
                && context.ContextType != BGCalcGraphTypeEnum.Action) return null;
            var result = new List<BGCalcUnitDefinition>();

            var definition = BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitGetCurrentEntity), "Special/Get current entity");
            definition.CreateDelegate = () =>
            {
                var unit = new BGCalcUnitGetCurrentEntity();
                return unit;
            };
            result.Add(definition);

            return result;
        }
    }
}