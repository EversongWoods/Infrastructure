/*
<copyright file="BGLocalizationFlowCanvas.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


namespace Origine.BGDatabase.Editor
{
    public class BGLocalizationFlowCanvas : BGFlowCanvasMetaAV1.FlowCanvasCustomMetaProcessorI
    {
        public const string LocaleField = BGLocalizationDna.FieldLocales;
        public const string LocaleMethod = "GetLocale";

        public void Definition(BGFlowCanvasMetaAV1 flowCanvas, BGCodeGenBuilder.BuilderI builderI)
        {
            var type = BGDBLocaleFieldValueProvider.GetValueTypeByField((BGMetaLocalizationSingleValue)flowCanvas.Context.Meta);
            if (type == null) return;

            if (flowCanvas is BGFlowCanvasGetterV1 v1)
            {
                var locator = v1.Locator;
                BGFlowCanvasV1.NewOutput(builderI, LocaleField, type.FullName, locator.FunctionWithKeyParameter(LocaleMethod));
            }
        }

        public void Build(BGFlowCanvasMetaAV1 flowCanvas)
        {
            var type = BGDBLocaleFieldValueProvider.GetValueTypeByField((BGMetaLocalizationSingleValue)flowCanvas.Context.Meta);
            if (type == null) return;

            if (flowCanvas is BGFlowCanvasGetterV1 v1)
            {
                // BGFlowCanvasV1.NewOutput(builder, LocaleField, type.FullName, locator.FunctionWithKeyParameter(locator.FieldName));
                // locator.FunctionWithKeyParameter(LocaleMethod);
                // BGFlowCanvasV1.AddFlowMethod(builder, LocaleMethod, type.FullName, b =>
                // {
                //     b.AppendLine("return $.GetField<$>(BGRepo.I.Addons.Get<BGAddonLocalization>().CurrentLocale)[GetIndex(flow)];", BGExtensionClassesMeta.MetaPropertyName, type.FullName);
                // });
                var locator = v1.Locator;
                flowCanvas.Add(new BGCodeGenClass.Method(LocaleMethod, type.FullName, b =>
                {
                    b.AppendLine("return $.GetField<$>(BGAddonLocalization.DefaultRepoCurrentLocale)[$($)];",
                        BGExtensionClassesMeta.MetaPropertyName, type.FullName, BGFlowCanvasLocatorV1.GetIndexMethod, locator.FieldName);
                }, new BGCodeGenClass.MethodArg(locator.FieldName, BGUtil.Format("ValueInput<$>", locator.FieldType))));
            }
        }
    }
}