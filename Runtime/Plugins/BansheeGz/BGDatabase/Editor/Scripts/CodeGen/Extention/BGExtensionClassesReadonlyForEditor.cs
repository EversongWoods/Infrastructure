using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesReadonlyForEditor
    {
        public void Process(BGCodeGeneratorIContext context, BGAddonCodeGen addon)
        {
            var sourceFile = addon.EditorSourceFileForReadonlyExtensions;
            var clazz = new BGCodeGenClass(Path.ChangeExtension(Path.GetFileName(addon.EditorSourceFileForReadonlyExtensions), null))
            {
                IsStatic = true,
                Imports = string.IsNullOrEmpty(addon.Package)
                    ? new string[] { "System", "Origine.BGDatabase", "System.Collections.Generic" }
                    : new string[] { "System", "Origine.BGDatabase", "System.Collections.Generic", addon.Package }
            };

            ProcessFields(addon, clazz);
            ProcessMethods(addon, clazz);

            File.WriteAllText(sourceFile, clazz.ToCSharpContent());
            if (context.paths == null) AssetDatabase.ImportAsset(sourceFile);
            else context.paths.Add(sourceFile);
        }

        private static void ProcessFields(BGAddonCodeGen addon, BGCodeGenClass clazz)
        {
            //gather fields
            var fields = new List<BGField>();
            addon.Repo.ForEachField(field => fields.Add(field), field => !field.ReadOnly && (addon.ReadOnly || field.UserDefinedReadonly || field.Meta.UserDefinedReadonly));

            //code generation
            foreach (var field in fields)
            {
                clazz.Add(new BGCodeGenClass.Method(
                        $"Set{field.Name}",
                        "void",
                        b => b.AppendLine("$.$[entity.Index] = value;", addon.GetMetaType(field.MetaName), BGExtensionClassesFieldProperty.GetFieldPropertyName(addon.GetFieldName(field.Name))),
                        new BGCodeGenClass.MethodArg("entity", $"this {addon.GetMetaType(field.MetaName)}"),
                        new BGCodeGenClass.MethodArg("value", BGCodeGeneratorA.GetValueType(field.ValueType))
                    )
                    {
                        isStatic = true, UseExpressionBody = true
                    }
                );
            }
        }

        private void ProcessMethods(BGAddonCodeGen addon, BGCodeGenClass clazz)
        {
            //gather tables
            var metas = new List<BGMetaEntity>();
            addon.Repo.ForEachMeta(meta => metas.Add(meta), meta => addon.ReadOnly || meta.UserDefinedReadonly);

            //code generation
            foreach (var meta in metas)
            {
                var metaClass = addon.GetMetaType(meta.Name);
                var MetaPropertyName = BGExtensionClassesMeta.MetaPropertyName;

                var methodName = "NewEntity" + meta.Name;
                clazz.Add(new BGCodeGenClass.Method(methodName, metaClass,
                    b => b.AppendLine("return ($) $.$.NewEntity();", metaClass, metaClass, MetaPropertyName,
                        new BGCodeGenClass.MethodArg("entity", $"this {metaClass}"))) { isStatic = true });
                clazz.Add(new BGCodeGenClass.Method(methodName, metaClass,
                    b => b.AppendLine("return ($) $.$.NewEntity(entityId);", metaClass, metaClass, MetaPropertyName),
                    new BGCodeGenClass.MethodArg("entityId", "BGId")) { isStatic = true });
                clazz.Add(new BGCodeGenClass.Method(methodName, metaClass,
                    b => b.AppendLine("return ($) $.$.NewEntity(new BGMetaEntity.NewEntityContext(entity => callback(($)entity)));", metaClass, metaClass, MetaPropertyName, metaClass),
                    new BGCodeGenClass.MethodArg("callback", BGCodeGenClass.GenericAction(metaClass))) { isStatic = true, UseExpressionBody = true });
                if (meta is BGMetaNestedContract metaNested)
                {
                    var ownerMetaClass = addon.GetMetaTypeWithPackage(metaNested.Owner.Name);

                    clazz.Add(new BGCodeGenClass.Method(methodName, metaClass,
                            b => b.AppendLine("return ($) $.$.NewEntity(owner);", metaClass, metaClass, MetaPropertyName),
                            new BGCodeGenClass.MethodArg("owner", ownerMetaClass)
                        ) { isStatic = true, UseExpressionBody = true }
                    );
                    clazz.Add(new BGCodeGenClass.Method(methodName, metaClass,
                            b => b.AppendLine("return ($) $.$.NewEntity(owner, entityId);", metaClass, metaClass, MetaPropertyName),
                            new BGCodeGenClass.MethodArg("owner", ownerMetaClass),
                            new BGCodeGenClass.MethodArg("entityId", "BGId")
                        )
                        { isStatic = true, UseExpressionBody = true });
                    clazz.Add(new BGCodeGenClass.Method(methodName, metaClass,
                            b => b.AppendLine("return ($) $.$.NewEntity(owner, new BGMetaEntity.NewEntityContext(entity => callback(($)entity)));",
                                metaClass, metaClass, MetaPropertyName, metaClass),
                            new BGCodeGenClass.MethodArg("owner", ownerMetaClass),
                            new BGCodeGenClass.MethodArg("callback", BGCodeGenClass.GenericAction(metaClass)))
                        { isStatic = true, UseExpressionBody = true });
                }
            }
        }
    }
}