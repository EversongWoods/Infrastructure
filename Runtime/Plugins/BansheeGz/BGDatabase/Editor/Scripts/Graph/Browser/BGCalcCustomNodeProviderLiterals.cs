/*
<copyright file="BGCalcCustomNodeProviderLiterals.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcCustomNodeProviderLiterals : BGCalcCustomNodeProviderI
    {
        public IEnumerable<BGCalcUnitDefinition> GetDefinitions(BGCalcGraphViewContext context)
        {
            var result = new List<BGCalcUnitDefinition>();

            //primitives
            /*
            var codes = BGCalcTypeCodeRegistry.Find(
                code => code.SupportDefaultValue 
                        && !(code is BGCalcTypeCodeStateful) 
                        && !(code is BGCalcTypeCodeSource)
                        && !(code is BGCalcTypeCodeByte)
                        && !(code is BGCalcTypeCodeShort)
                        && !(code is BGCalcTypeCodeField)
                        && !(code is BGCalcTypeCodeMeta)
                        && !(code is BGCalcTypeCodeEntity)
                        // && !(code is BGCalcVarTypeCodeField)
            );
            */
            var codes = new BGCalcTypeCode[]
            {
                BGCalcTypeCodeRegistry.Bool, 
                BGCalcTypeCodeRegistry.String, 
                BGCalcTypeCodeRegistry.Int, 
                BGCalcTypeCodeRegistry.Float,
                BGCalcTypeCodeRegistry.Color,
                BGCalcTypeCodeRegistry.Long,
            };
            foreach (var typeCode in codes) result.Add(ToDefinition(typeCode));

            /*
            //enum
            var definition = BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitEnumLiteral), $"By type/enum/enum literal");
            result.Add(definition);
            definition.CreateDelegate = () =>
            {
                var unit = new BGCalcUnitEnumLiteral();
                return unit;
            };*/

            return result;
        }

        private static BGCalcUnitDefinition ToDefinition(BGCalcTypeCode typeCode)
        {
            var definition = BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitLiteral), $"By type/{typeCode.Name}/{typeCode.Name} literal");
            definition.CreateDelegate = () =>
            {
                var unit = new BGCalcUnitLiteral();
                unit.Init(typeCode);
                return unit;
            };
            return definition;
        }
    }
}