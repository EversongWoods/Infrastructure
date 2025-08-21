/*
<copyright file="BGExtensionClassesGenerator.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public partial class BGExtensionClassesGenerator : BGCodeGeneratorA
    {
        //================================================================================================
        //                                              Static
        //================================================================================================

        private static readonly List<Tuple<Type, BGExtensionClassesMeta>> MetaTypeBuilders = new List<Tuple<Type, BGExtensionClassesMeta>>();

        private static BGExtensionClassesMeta GetMetaBuilder(Type type)
        {
            if (MetaTypeBuilders.Count == 0)
                BGEditorUtility.ForEachWithAttribute<MetaBuilder>(BGUtil.GetAllSubTypes(typeof(BGExtensionClassesMeta)), (t, a) =>
                    MetaTypeBuilders.Add(Tuple.Create(a.MetaType, BGUtil.Create<BGExtensionClassesMeta>(t, false))));

            var customBuilder = MetaTypeBuilders.Find(tuple => tuple.Item1.IsAssignableFrom(type));
            return customBuilder == null ? new BGExtensionClassesMeta() : (BGExtensionClassesMeta)customBuilder.Item2.Clone();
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
            BGEditorUtility.Throw(!string.IsNullOrEmpty(addon.RawPropertiesSuffix) && !postfixes.Add(addon.RawPropertiesSuffix),
                $"'Raw properties postfix' should be unique! Duplicate postfix={addon.RawPropertiesSuffix}");
            BGEditorUtility.Throw(addon.IsUsingCustomStorage && !postfixes.Add(addon.ValueFieldPostfix),
                $"'Value field postfix' should be unique! Duplicate postfix={addon.ValueFieldPostfix}");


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
                if (!string.IsNullOrEmpty(mbGenerator.MonoSettings.GeneratorClass)) CheckPrefixesEqual(true, mbGenerator, addon.ClassesNamePrefix, mbGenerator.MonoSettings.ClassesNamePrefix);
            }
            BGExtensionNameConflictDetector.Detect(addon);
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

            BGEditorUtility.Throw(prefixesEqual, "Both CodeGen addon (Addons->CodeGen) and MonoBehaviour classes generator (Settings->Code generation) have the same 'Classes names prefix'=" +
                                                 (prefixNull ? "[empty]" : prefix1) + ". This will result in classes names conflicts. Please change one of the prefix to avoid naming collisions."
            );
        }

        protected override void GenerateInternal(BGCodeGeneratorIContext context)
        {
            var addon = BGRepo.I.Addons.Get<BGAddonCodeGen>();
            var classes = new BGCodeGenClasses(GetPackage(), new[] { "System", "System.Collections.Generic", "UnityEngine.Scripting", "Origine.BGDatabase" });
            classes.AddPragmaWarning(0414);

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
            });
            BGRepo.I.ForEachView(view => classes.AddInterface(new BGExtensionClassesView(this, view, classes)));

            //do not move this line! it should be after preventing factories code and before referencing
            BGManyRelationsPostProcessor.Process(this, classes);

            if (!string.IsNullOrEmpty(addon.ReferenceClassPostfix))
            {
                AddReferenceClasses(classes, addon.ReferenceClassPostfix, "BGEntityReference");
                AddViewReferenceClasses(classes, addon.ReferenceClassPostfix);
            }
            if (!string.IsNullOrEmpty(addon.ReferenceListClassPostfix)) AddReferenceClasses(classes, addon.ReferenceListClassPostfix, "BGEntityListReference");
            if (!string.IsNullOrEmpty(addon.FieldReferenceClassPostfix)) AddFieldReferenceClasses(classes, addon.FieldReferenceClassPostfix);

            PostProcess(classes);

            if (!string.IsNullOrEmpty(addon.EditorSourceFileForReadonlyExtensions)) new BGExtensionClassesReadonlyForEditor().Process(context, addon);
            if (!string.IsNullOrEmpty(addon.RawPropertiesSuffix)) BGExtensionClassesRawProperties.Process(context, addon, this, classes);

            classes.AddClass(new BGExtensionClassesRuntimeInitializer(this));
            
            BGExtensionClassesWriter.Write(context, classes, addon);
        }

        private void AddReferenceClasses(BGCodeGenClasses builder, string postfix, string extends) => BGRepo.I.ForEachMeta(meta => builder.AddClass(new BGExtensionClassesEntityReference(meta, GetMetaClass(meta), postfix, extends)));

        private void AddViewReferenceClasses(BGCodeGenClasses builder, string postfix) => BGRepo.I.ForEachView(view => builder.AddClass(new BGExtensionClassesViewEntityReference(view, GetMetaClass(view.Name), postfix)));

        private void AddFieldReferenceClasses(BGCodeGenClasses builder, string postfix) => BGRepo.I.ForEachMeta(meta => builder.AddClass(new BGExtensionClassesFieldReference(meta, GetMetaClass(meta), postfix)));

        public virtual void PostProcess(BGCodeGenClasses builder)
        {
        }

        public virtual void PostProcess(BGExtensionClassesMeta builder, BGMetaEntity meta)
        {
        }

        /*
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
        */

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

        /*
        public string GetFieldPrivateName(BGField field)
        {
            
        }
    */
        public void CheckForDelete(BGCodeGenBuilder.BuilderI builder)
        {
            if (!Addon.GenerateChecksForDeletion) return;

            builder.AppendLine("if (deleted) throw new Exception($\"Access to a field of a deleted or unloaded entity with ID={Id} has been detected.\");");
            
            /*
            builder.Append("if (deleted) throw new Exception($\"Access to a deleted or unloaded entity with ID={Id} has been detected.  " +
                           "An entity may be automatically unloaded or deleted during runtime if the SaveLoad addon's Load method is utilized, " +
                           "or when the entire database is reloaded. To locate a row by ID that has been deleted or unloaded, use the 'Search Anywhere' tool.");
        */
        }
    }
}