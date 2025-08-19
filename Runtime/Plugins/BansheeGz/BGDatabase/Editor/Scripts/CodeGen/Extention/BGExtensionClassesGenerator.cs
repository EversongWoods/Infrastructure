/*
<copyright file="BGExtensionClassesGenerator.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using NPOI.SS.Formula.Functions;

using System;
using System.Collections.Generic;
using System.IO;

using UnityEditor;

using static Origine.BGDatabase.BGJsonRepoModel;

namespace Origine.BGDatabase.Editor
{
    public partial class BGExtensionClassesGenerator : BGCodeGeneratorA
    {
        //================================================================================================
        //                                              Static
        //================================================================================================

        private static readonly Dictionary<Type, BGExtensionClassesMeta> MetaType2Builder = new Dictionary<Type, BGExtensionClassesMeta>();

        private static BGExtensionClassesMeta GetMetaBuilder(Type type)
        {
            if (MetaType2Builder.Count == 0)
                BGEditorUtility.ForEachWithAttribute<MetaBuilder>(BGUtil.GetAllSubTypes(typeof(BGExtensionClassesMeta)), (t, a) =>
                    MetaType2Builder[a.MetaType] = BGUtil.Create<BGExtensionClassesMeta>(t, false));

            var builderType = BGUtil.Get(MetaType2Builder, type);
            return builderType == null ? new BGExtensionClassesMeta() : (BGExtensionClassesMeta)builderType.Clone();
        }

        //================================================================================================
        //                                              Fields
        //================================================================================================
        public override string Name => "CodeGen addon generator";

        public override string GetMetaClass(BGMetaEntity meta) => GetMetaClass(meta.Name);
        public override string GetMetaClass(string metaName) => Addon.GetMetaType(metaName);

        public override string GetFieldName(BGField field) => Addon.GetFieldName(field.Name);

        public override string GetPackage() => Addon.Package;

        /*
        public override string GetMetaClassWithPackage(BGMetaEntity meta)
        {
            return Addon.GetMetaTypeWithPackage(meta.Name);
        }
        */


        public string SourceFile => BGEditorUtility.GetAbsolutePath(Addon.SourceFile);

        public bool IsGeneratingPropertyForEachEntity => Addon.EntitiesPrefix != null && !string.IsNullOrEmpty(Addon.EntitiesPrefix.Trim());

        public string GetEntityName(string entityName) => Addon.EntitiesPrefix + entityName;

        public BGAddonCodeGen Addon => BGRepo.I.Addons.Get<BGAddonCodeGen>();
        public bool Readonly => Addon.ReadOnly;

        public bool IsReadonly(BGField field) => Readonly || field.ReadonlyFinal;

        //================================================================================================
        //                                              Protected
        //================================================================================================
        public override void CheckInputErrors(bool batch, bool checkCrossErrors)
        {
            var addon = Addon;
            BGEditorUtility.Throw(addon == null, "CodeGen addon is not enabled");
            BGEditorUtility.Throw(string.IsNullOrEmpty(addon.GeneratorClass), " Generator class is not set");
            BGEditorUtility.Throw(string.IsNullOrEmpty(addon.SourceFile), "Source file is not set");
            BGEditorUtility.Throw(!Directory.Exists(Path.GetDirectoryName(SourceFile)), "Folder for source file does not exist");

            var postfixes = new HashSet<string>();
            BGEditorUtility.Throw(!string.IsNullOrEmpty(addon.ReferenceClassPostfix) && !postfixes.Add(addon.ReferenceClassPostfix),
                $"'Row reference classes postfix' should be unique! Duplicate postfix={addon.ReferenceClassPostfix}");
            BGEditorUtility.Throw(!string.IsNullOrEmpty(addon.ReferenceListClassPostfix) && !postfixes.Add(addon.ReferenceListClassPostfix),
                $"'Rows list reference classes postfix' should be unique! Duplicate postfix={addon.ReferenceListClassPostfix}");
            BGEditorUtility.Throw(!string.IsNullOrEmpty(addon.FieldReferenceClassPostfix) && !postfixes.Add(addon.FieldReferenceClassPostfix),
                $"'Field reference classes postfix' should be unique! Duplicate postfix={addon.FieldReferenceClassPostfix}");


            CheckPrefix("Field", addon.FieldsNamePrefix);
            CheckPrefix("Class", addon.ClassesNamePrefix);
            CheckSuffix("Class", addon.ReferenceClassPostfix);
            CheckSuffix("Class", addon.ReferenceListClassPostfix);
            CheckSuffix("Class", addon.FieldReferenceClassPostfix);

            //check views
            addon.Repo.ForEachView(view => view.CheckStatus());

            if (checkCrossErrors && batch)
            {
                var mbGenerator = new BGMonoBehaviorClassesGenerator();
                if (!string.IsNullOrEmpty(mbGenerator.MonoSettings.GeneratorClass)) CheckPrefixesEqual(batch, mbGenerator, addon.ClassesNamePrefix, mbGenerator.MonoSettings.ClassesNamePrefix);
            }
        }

        public static void CheckPrefixesEqual(bool batch, BGCodeGeneratorA generator2, string prefix1, string prefix2)
        {
            try
            {
                generator2.CheckInputErrors(batch, false);
            }
            catch
            {
                return;
            }

            var prefixNull = string.IsNullOrEmpty(prefix1);
            var prefixNull2 = string.IsNullOrEmpty(prefix2);
            bool prefixesEqual;
            if (prefixNull && prefixNull2) prefixesEqual = true;
            else if (prefixNull || prefixNull2) prefixesEqual = false;
            else prefixesEqual = string.Equals(prefix1, prefix2);

            BGEditorUtility.Throw(prefixesEqual, "Both CodeGen addon (Addons->CodeGen) and Monobehaviour classes generator (Settings->Code generation) have the same 'Classes names prefix'=" +
                                                 (prefixNull ? "[empty]" : prefix1) + ". This will result in classes names conflicts. Please, change one of the prefix to avoid naming collisions."
            );
        }

        protected override void GenerateInternal(BGCodeGeneratorIContext context)
        {
            var addon = BGRepo.I.Addons.Get<BGAddonCodeGen>();
            var classes = new BGCodeGenClasses(GetPackage(), new[] { "System", "System.Collections.Generic", "System.Threading.Tasks", "Origine" , "Origine.BGDatabase"  });
            classes.AddPragmaWarning(0414);

            var classesList = new List<string>(BGRepo.I.CountMeta);
            BGRepo.I.ForEachMeta(meta =>
            {
                var metaBuilder = GetMetaBuilder(meta.GetType());
                metaBuilder.Init(this, meta);
                var allImports = metaBuilder.AllImport;
                if (allImports != null)
                {
                    foreach (var import in allImports) classes.AddImport(import);
                    metaBuilder.ClearImport();
                }

                PostProcess(processor => processor.PostExtensionClass(meta, metaBuilder));
                PostProcess(metaBuilder, meta);
                classes.AddClass(metaBuilder);
                classesList.Add(metaBuilder.ClassName);
            });
            BGRepo.I.ForEachView(view =>
            {
                classes.AddInterface(new BGExtensionClassesView(this, view, classes));
            });

            //classes.ForEachClass(classGen => PreventFactoryFromStripping(classGen, classesList));

            //do not move this line! it should be after preventing factories code and before referencing
            BGManyRelationsPostProcessor.Process(this, classes);

            if (!string.IsNullOrEmpty(addon.ReferenceClassPostfix)) AddReferenceClasses(classes, addon, addon.ReferenceClassPostfix, "BGEntityReference");
            if (!string.IsNullOrEmpty(addon.ReferenceListClassPostfix)) AddReferenceClasses(classes, addon, addon.ReferenceListClassPostfix, "BGEntityListReference");
            if (!string.IsNullOrEmpty(addon.FieldReferenceClassPostfix)) AddFieldReferenceClasses(classes, addon, addon.FieldReferenceClassPostfix);

            PostProcess(classes);

            File.WriteAllText(SourceFile, classes.ToCSharpContent());
            if (context.paths == null) AssetDatabase.ImportAsset(Addon.SourceFile);
            else context.paths.Add(Addon.SourceFile);
        }

        private void AddReferenceClasses(BGCodeGenClasses builder, BGAddonCodeGen addon, string postfix, string extends)
        {
            BGRepo.I.ForEachMeta(meta =>
            {
                var metaClass = GetMetaClass(meta);
                var genClass = new BGCodeGenClass(metaClass + postfix)
                {
                    Extends = BGCodeGenClass.Generic(extends, metaClass)
                };
                genClass.Add(new BGCodeGenClass.Attribute("Serializable"));
                meta.Id.ToULongKeys(out var key1, out var key2);
                genClass.Add(new BGCodeGenClass.Property()
                {
                    ProperyName = "TargetMetaId",
                    Type = "BGId",
                    IsOverride = true,
                    Getter = b => b.AppendLine("return new BGId($UL,$UL);", key1, key2)
                });
                builder.AddClass(genClass);
            });
        }

        private void AddFieldReferenceClasses(BGCodeGenClasses builder, BGAddonCodeGen addon, string postfix)
        {
            BGRepo.I.ForEachMeta(meta =>
            {
                var metaClass = GetMetaClass(meta);
                var genClass = new BGCodeGenClass(metaClass + postfix)
                {
                    Extends = "BGFieldReference"
                };
                genClass.Add(new BGCodeGenClass.Attribute("Serializable"));
                meta.Id.ToULongKeys(out var key1, out var key2);
                genClass.Add(new BGCodeGenClass.Property()
                {
                    ProperyName = "MetaIdConstraint",
                    Type = "BGId",
                    IsOverride = true,
                    Getter = b =>
                    {
                        b.AppendLine("return new BGId($UL,$UL);", key1, key2);
                    }
                });
                builder.AddClass(genClass);
            });
        }

        public virtual void PostProcess(BGCodeGenClasses builder)
        {
            BGRepo.I.ForEachMeta(meta =>
            {
                if (!meta.Singleton)
                    return;
                var metaClass = GetMetaClass(meta);
                var genClass = builder.GetClass(metaClass);
                genClass.Add(new BGCodeGenClass.Property()
                {
                    ProperyName = "Instance",
                    IsStatic = true,
                    Type = metaClass,
                    Getter = b => b.AppendLine($"return ({metaClass})MetaDefault.EntityFirst;")
                });
            });
        }

        public virtual void PostProcess(BGExtensionClassesMeta builder, BGMetaEntity meta)
        {
        }

        //factory class can get stripped so we create an instance to prevent it from stripping
        private void PreventFactoryFromStripping(BGCodeGenClass classGen, List<string> classes)
        {
            for (var i = 0; i < classes.Count; i++)
            {
                var @class = classes[i];
                var type = @class + ".Factory";
                classGen.Add(new BGCodeGenClass.Property
                {
                    IsStatic = true,
                    VariableName = "_factory" + i + "_PFS",
                    Type = type,
                    VariableValue = "new " + type + "()",
                    IsReadOnly = true
                });
            }
        }

        //================================================================================================
        //                                              Helper classes
        //================================================================================================

        public class FieldBuilder : Attribute
        {
            public Type[] FieldTypes;
        }

        public class MetaBuilder : Attribute
        {
            public Type MetaType;
        }
    }
}