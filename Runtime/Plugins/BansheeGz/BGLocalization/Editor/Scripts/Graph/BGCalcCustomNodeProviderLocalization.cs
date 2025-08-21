/*
<copyright file="BGCalcCustomNodeProviderLocalization.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcCustomNodeProviderLocalization : BGCalcCustomNodeProviderI
    {
        public IEnumerable<BGCalcUnitDefinition> GetDefinitions(BGCalcGraphViewContext context)
        {
            var addon = BGRepo.I.Addons.Get<BGAddonLocalization>();
            if (addon == null) return null;
            try
            {
                if (BGCalcUnitLocalizationDelegateProvider.Delegate == null) return null;
            }
            catch
            {
                return null;
            }

            var result = new List<BGCalcUnitDefinition>();

            //get current locale
            var definition = BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitGetCurrentLocale), $"Localization/Get locale");
            definition.CreateDelegate = () => new BGCalcUnitGetCurrentLocale();
            result.Add(definition);

            if (context.ContextType == BGCalcGraphTypeEnum.Action)
            {
                //set current locale
                definition = BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitSetCurrentLocale), $"Localization/Set locale");
                definition.CreateDelegate = () => new BGCalcUnitSetCurrentLocale();
                result.Add(definition);
            }


            //get localized value
            BGRepo.I.ForEachMeta(meta =>
            {
                definition = BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitGetLocalizedValue), $"Localization/Meta [{meta.Name}]/Get localized value");
                definition.CreateDelegate = () =>
                {
                    var unit = new BGCalcUnitGetLocalizedValue();
                    unit.Init(meta.Id);
                    return unit;
                };
                result.Add(definition);
            }, meta => meta is BGMetaLocalizationSingleValue);

            return result;
        }
    }
}