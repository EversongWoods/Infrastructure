using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGExtensionClassesAddressables
    {
        private static bool AddressablesUnloadingSupported = BGUtil.GetType("Origine.BGDatabase.BGAddressablesMonitor") != null;

        private static bool CodeGenUtilsFound = BGUtil.GetType("Origine.BGDatabase.BGAddressablesCodeGenUtils") != null;
        /*
        private readonly BGMetaEntity meta;
        private readonly Func<BGField, string> fieldNameProvider;
        private readonly string indexName;
        private readonly string idName;

        public BGExtensionClassesAddressables(BGMetaEntity meta, Func<BGField, string> fieldNameProvider, string indexName, string idName)
        {
            this.meta = meta;
            this.fieldNameProvider = fieldNameProvider;
            this.indexName = indexName;
            this.idName = idName;
        }
        */

        public static void AddTo(BGCodeGenClass codeGenClass, BGMetaEntity meta, Func<BGField, string> fieldNameProvider, string indexName, string idName)
        {
            if (!CodeGenUtilsFound)
            {
                //adddressables plugin 1.3
                ForEachAddressablesSingleField(meta, field =>
                {
                    codeGenClass.Add(GetOldAddressablesLoadMethod(field, fieldNameProvider, indexName, idName));
                    codeGenClass.Add(GetGetAddressMethod(field, fieldNameProvider, indexName));
                });

                ForEachAddressablesMultiField(meta, field => Debug.Log(
                    $"BGDatabase: WARNING can not generate LoadAsync method for {field.FullName} field. Upgrade Addressables plugin to version >=1.4"));
            }
            else
            {
                //adddressables plugin >= 1.4
                ForEachAddressablesSingleField(meta, field =>
                {
                    var info = new LoadAsyncMethodInfo(field, fieldNameProvider);
                    var method = new BGCodeGenClass.Method(info.name, info.returnType,
                            b => b.AppendLine("BGAddressablesCodeGenUtils.$($, $, completedCallback);", info.delegateMethodName, info.metaFieldName, indexName),
                            new[] { info.callbackMethodArg }
                        )
                        { UseExpressionBody = true };
                    codeGenClass.Add(method);
                    codeGenClass.Add(GetGetAddressMethod(field, fieldNameProvider, indexName));
                });

                ForEachAddressablesMultiField(meta, field =>
                {
                    var unityObjectField = (BGFieldUnityObjectList)field;
                    var fieldName = fieldNameProvider(field);
                    var metaFieldName = BGExtensionClassesFieldProperty.GetFieldPropertyName(fieldName);
                    var valueType = unityObjectField.AssetType != null ? BGCodeGeneratorA.GetValueType(unityObjectField.AssetType) : "UnityEngine.Object";
                    var returnType = $"UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<IList<{valueType}>>?";
                    var method = new BGCodeGenClass.Method($"Load{fieldName}Async", returnType,
                            b => { b.AppendLine("BGAddressablesCodeGenUtils.LoadListAsync($, $, completedCallback);", metaFieldName, indexName); }, new[]
                            {
                                new BGCodeGenClass.MethodArg("completedCallback",
                                    BGCodeGenClass.GenericAction(BGCodeGenClass.Generic("List", valueType)))
                            })
                        { UseExpressionBody = true };
                    codeGenClass.Add(method);
                });
            }
        }

        public static void AddTo(BGCodeGenInterface codeGenClass, BGMetaView view, Func<BGField, string> fieldNameProvider, string indexName, string idName)
        {
            ForEachAddressablesSingleField(view.DelegateMeta, field =>
            {
                var fieldName = fieldNameProvider(field);
                codeGenClass.Add(new BGCodeGenInterface.Method($"Get{fieldName}AddressablesAddress", "string", null));
                
                var info = new LoadAsyncMethodInfo(field, fieldNameProvider);
                codeGenClass.Add(new BGCodeGenInterface.Method(info.name, info.returnType, new []{info.callbackMethodArg}));
            });
        }

        private static BGCodeGenClass.Method GetGetAddressMethod(BGField field, Func<BGField, string> fieldNameProvider, string indexName)
        {
            var fieldName = fieldNameProvider(field);
            var metaFieldName = BGExtensionClassesFieldProperty.GetFieldPropertyName(fieldName);
            var method = new BGCodeGenClass.Method($"Get{fieldName}AddressablesAddress", "string", b =>
                b.AppendLine("$.GetAddressablesAddress($);", metaFieldName, indexName)) { UseExpressionBody = true };
            return method;
        }

        private static BGCodeGenClass.Method GetOldAddressablesLoadMethod(BGField field, Func<BGField, string> fieldNameProvider, string indexName,
            string idName)
        {
            var fieldName = fieldNameProvider(field);
            var metaFieldName = BGExtensionClassesFieldProperty.GetFieldPropertyName(fieldName);

            var valueType = BGCodeGeneratorA.GetValueType(field.ValueType);
            var typeIsArray = field.ValueType.IsArray;
            var arrayElementType = typeIsArray ? BGCodeGeneratorA.GetValueType(field.ValueType.GetElementType()) : null;

            if (field is BGFieldUnityObject fieldUnityObject)
            {
                if (fieldUnityObject.AssetType != null) valueType = BGCodeGeneratorA.GetValueType(fieldUnityObject.AssetType);
            }

            var returnType = "UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle" +
                             (typeIsArray ? $"<IList<{arrayElementType}>>" : $"<{valueType}>") + "?";
            var method = new BGCodeGenClass.Method($"Load{fieldName}Async", returnType, b =>
            {
                b.AppendLine("string path = null;");
                b.AppendLine("if (BGAssetsCache.Enabled)");
                using (b.Braces)
                {
                    b.AppendLine("path = $.GetStoredValue($);", metaFieldName, indexName);
                    b.AppendLine("if(string.IsNullOrEmpty(path)) return null;");
                    b.AppendLine("if (BGAssetsCache.TryToGet$(path, out var asset) && asset is $ a)", typeIsArray ? "All" : "", valueType);
                    using (b.Braces)
                    {
                        b.AppendLine("completedCallback?.Invoke(a);");
                        b.AppendLine("return null;");
                    }
                }

                b.AppendLine("var address = $.GetAddressablesAddress($);", metaFieldName, indexName);
                b.AppendLine("if(string.IsNullOrEmpty(address)) return null;");
                if (typeIsArray)
                {
                    b.AppendLine("var handle = UnityEngine.AddressableAssets.Addressables.LoadAssetAsync<IList<" + arrayElementType + ">>(address);");
                    b.AppendLine("if(completedCallback != null) handle.Completed += op => {");
                    b.AppendLine("    if (op.Status != UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded) return;");
                    if (AddressablesUnloadingSupported)
                        b.AppendLine("    if (BGAddressablesMonitor.Enabled) BGAddressablesMonitor.AssetWasLoaded($, $);", metaFieldName, idName);
                    b.AppendLine("    if (BGAssetsCache.Enabled) BGAssetsCache.AddAll(path, ($)op.Result);", valueType);
                    b.AppendLine("    completedCallback(op.Result);");
                    b.AppendLine("};");
                }
                else
                {
                    b.AppendLine("var handle = UnityEngine.AddressableAssets.Addressables.LoadAssetAsync<" + valueType + ">(address);");
                    b.AppendLine("if(completedCallback != null) handle.Completed += op => {");
                    b.AppendLine("    if (op.Status != UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded) return;");
                    if (AddressablesUnloadingSupported)
                        b.AppendLine("    if (BGAddressablesMonitor.Enabled) BGAddressablesMonitor.AssetWasLoaded($, $);", metaFieldName, idName);
                    b.AppendLine("    if (BGAssetsCache.Enabled) BGAssetsCache.Add(path, op.Result);");
                    b.AppendLine("    completedCallback(op.Result);");
                    b.AppendLine("};");
                }

                b.AppendLine("return handle;");
            }, new[]
            {
                new BGCodeGenClass.MethodArg("completedCallback",
                    BGCodeGenClass.GenericAction(typeIsArray ? BGCodeGenClass.Generic("IList", arrayElementType) : valueType))
            });
            return method;
        }

        private static void ForEachAddressablesSingleField(BGMetaEntity meta, Action<BGField> action)
        {
            meta.ForEachField(action,
                field => field is BGAssetLoaderA.WithLoaderI loaderI && field is BGStorable<string> && loaderI.AssetLoader is BGAssetLoaderAddressables);
        }

        private static void ForEachAddressablesMultiField(BGMetaEntity meta, Action<BGField> action)
        {
            meta.ForEachField(action,
                field => field is BGAssetLoaderA.WithLoaderI loaderI && field is BGStorable<List<string>> && loaderI.AssetLoader is BGAssetLoaderAddressables);
        }

        private class LoadAsyncMethodInfo
        {
            internal readonly string name;
            internal readonly string metaFieldName;
            internal readonly string returnType;
            internal readonly string delegateMethodName;
            internal readonly BGCodeGenClass.MethodArg callbackMethodArg;

            internal LoadAsyncMethodInfo(BGField field, Func<BGField, string> fieldNameProvider)
            {
                var fieldName = fieldNameProvider(field);
                name = $"Load{fieldName}Async";

                metaFieldName = BGExtensionClassesFieldProperty.GetFieldPropertyName(fieldName);

                var valueType = BGCodeGeneratorA.GetValueType(field.ValueType);
                var typeIsArray = field.ValueType.IsArray;
                var arrayElementType = typeIsArray ? BGCodeGeneratorA.GetValueType(field.ValueType.GetElementType()) : null;

                if (field is BGFieldUnityObject fieldUnityObject)
                {
                    if (fieldUnityObject.AssetType != null) valueType = BGCodeGeneratorA.GetValueType(fieldUnityObject.AssetType);
                }

                var vType = typeIsArray ? $"<IList<{arrayElementType}>>" : $"<{valueType}>";
                delegateMethodName = typeIsArray ? "LoadAllAsync" : "LoadAsync";
                returnType = "UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle" + vType + "?";

                callbackMethodArg = new BGCodeGenClass.MethodArg("completedCallback",
                    BGCodeGenClass.GenericAction(typeIsArray ? BGCodeGenClass.Generic("IList", arrayElementType) : valueType));
            }
        }
    }
}