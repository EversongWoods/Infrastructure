/*
<copyright file="BGButtonTextProviderFactory.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGButtonTextProviderFactory
    {
        public static BGButtonTextProviderI GetButtonTextProvider(BGField field)
        {
            if (!BGSettingsEditor.Model.Id2FieldConfig.TryGetValue(field.Id, out var fieldConfig)) return null;

            BGButtonTextProviderI provider;
            switch (fieldConfig.BTMode)
            {
                case BGFieldConfigModel.BTModeEnum.Class:
                {
                    try
                    {
                        BGException.ThrowIf(string.IsNullOrEmpty(fieldConfig.BTProviderClass), "Type is not set");
                        var providerClass = BGUtil.GetType(fieldConfig.BTProviderClass);
                        BGException.ThrowIf(providerClass == null, "Type $ is not found", fieldConfig.BTProviderClass);
                        BGException.ThrowIf(!typeof(BGButtonTextProviderI).IsAssignableFrom(providerClass), "Type $ does not implement BGButtonTextProviderI", fieldConfig.BTProviderClass);
                        provider = (BGButtonTextProviderI)Activator.CreateInstance(providerClass);
                    }
                    catch (Exception e)
                    {
                        Debug.Log($"Can not create button text provider for field {field.FullName}, fallback to default..");
                        Debug.LogException(e);
                        return null;
                    }

                    break;
                }
                case BGFieldConfigModel.BTModeEnum.Graph:
                {
                    try
                    {
                        BGException.ThrowIf(string.IsNullOrEmpty(fieldConfig.BTGraph), "Graph is not created");
                        var graph = BGCalcGraph.ExistingGraph();
                        graph.FromJsonString(fieldConfig.BTGraph);
                        provider = new BGButtonTextProviderGraph(graph);
                    }
                    catch (Exception e)
                    {
                        Debug.Log($"Can not create button text provider for field {field.FullName}, fallback to default..");
                        Debug.LogException(e);
                        return null;
                    }

                    break;
                }
                default:
                    throw new ArgumentException(nameof(fieldConfig.BTMode));
            }

            if (provider is BGButtonTextProviderInitializableI initializable) initializable.Init(new BGButtonTextInitRequest(field, fieldConfig.BTParameters));
            return provider;
        }
    }
}