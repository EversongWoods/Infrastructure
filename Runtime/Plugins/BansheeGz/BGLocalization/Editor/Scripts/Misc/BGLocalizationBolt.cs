/*
<copyright file="BGLocalizationBolt.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


namespace Origine.BGDatabase.Editor
{
    public class BGLocalizationBolt : BGBoltV1.CustomProcessorI
    {
        public const string LocaleField = BGLocalizationDna.FieldLocales;
        public const string LocaleMethod = "GetLocale";

        public void Definition(BGBoltV1 bolt, BGCodeGenBuilder.BuilderI builderI)
        {
            var metaBolt = (BGBoltMetaAV1)bolt;
        
            var type = BGDBLocaleFieldValueProvider.GetValueTypeByField((BGMetaLocalizationSingleValue)metaBolt.Context.Meta);
            if (type == null) return;

            if (bolt is BGBoltGetterV1) BGBoltV1.NewOutput(builderI, LocaleField, type.FullName, LocaleMethod);
        }

        public void Build(BGBoltV1 bolt)
        {
            var metaBolt = (BGBoltMetaAV1)bolt;
            
            var type = BGDBLocaleFieldValueProvider.GetValueTypeByField((BGMetaLocalizationSingleValue)metaBolt.Context.Meta);
            if (type == null) return;

            if (bolt is BGBoltGetterV1)
            {
                bolt.AddOutput(LocaleField);
                bolt.AddFlowMethod( LocaleMethod, type.FullName, b =>
                {
                    b.AppendLine("return $.GetField<$>(BGAddonLocalization.DefaultRepoCurrentLocale)[GetIndex(flow)];", BGExtensionClassesMeta.MetaPropertyName, type.FullName);
                });
            }
        }
    }
}