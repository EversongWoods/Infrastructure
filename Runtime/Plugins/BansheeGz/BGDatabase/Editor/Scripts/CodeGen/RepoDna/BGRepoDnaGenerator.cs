/*
<copyright file="BGRepoDnaGenerator.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGRepoDnaGenerator : BGCodeGeneratorWithSettingsA
    {
        public const string InstanceVariableName = "i_n_s_t_a_n_c_e";

        //================================================================================================
        //                                              Fields
        //================================================================================================

        public override string Name => "Dna generator";

        public override BGCodeGenModel Settings => BGSettingsEditor.Model.CodeGenRepoDna;

        public string RepoClass => RepoSettings.RepoClass;

        public string InstanceName => RepoSettings.InstanceName;

        public BGCodeGenDnaModel RepoSettings => (BGCodeGenDnaModel)Settings;

        public string SourceFile => BGEditorUtility.GetAbsolutePath(RepoSettings.SourceFile);

        //================================================================================================
        //                                              Protected
        //================================================================================================

        public override void CheckInputErrors(bool batch, bool checkCrossErrors)
        {
            BGEditorUtility.Throw(string.IsNullOrEmpty(RepoSettings.RepoClass), "Repository class is not set");
            BGEditorUtility.Throw(string.IsNullOrEmpty(RepoSettings.InstanceName), " Instance name is not defined");
            BGEditorUtility.Throw(RepoSettings.InstanceName.Equals(InstanceVariableName), " Instance name [$] is reserved", InstanceVariableName);
            BGEditorUtility.Throw(BGRepo.I.FindMeta(entity => entity.Name.Equals(RepoSettings.InstanceName)) != null, " Instance name can not be the same as one of the meta's name");
            BGEditorUtility.Throw(!Regex.Match(RepoSettings.InstanceName, @"^[a-zA-Z_]\w*(\.[a-zA-Z_]\w*)*$").Success, " Instance name is not a valid C# field name");

            BGEditorUtility.Throw(string.IsNullOrEmpty(RepoSettings.SourceFile), " Source File is not defined");
            BGEditorUtility.Throw(!Directory.Exists(Path.GetDirectoryName(SourceFile)), " Folder for source file does not exist");
            base.CheckInputErrors(batch, checkCrossErrors);
        }

        protected override void GenerateInternal(BGCodeGeneratorIContext context)
        {
            var classes = new BGCodeGenClasses(Settings.Package, new[] { "System", "System.Collections.Generic", "System.Threading.Tasks", "Origine" , "Origine.BGDatabase"  });
            classes.AddPragmaWarning(0414);
            classes.AddClass(GetRepoBuilder());
            BGRepo.I.ForEachMeta(meta => classes.AddClass(GetMetaBuilder(meta)));

            File.WriteAllText(SourceFile, classes.ToCSharpContent());

            if (context.paths == null) AssetDatabase.ImportAsset(RepoSettings.SourceFile);
            else context.paths.Add(RepoSettings.SourceFile);
        }

        //================================================================================================
        //                                              Repo
        //================================================================================================
        protected virtual BGCodeGenClass GetRepoBuilder()
        {
            var repoClass = RepoClass;
            var builder = new BGCodeGenClass(repoClass) { IsPartial = true, Extends = "BGDna" };

            //instance static field 
            builder.Add(new BGCodeGenClass.Property
            {
                IsStatic = true,
                VariableName = InstanceVariableName,
                Type = repoClass,
                ProperyName = InstanceName,
                Getter = b =>
                {
                    b.AppendLine("if ($==null)", InstanceVariableName);
                    using (b.Braces)
                    {
                        b.AppendLine("$ = new $();", InstanceVariableName, repoClass);
                        b.AppendLine("Bind(true);");
                        b.AppendLine("BGRepo.OnLoad += Bind;");
                    }

                    b.AppendLine("return $;", InstanceVariableName);
                }
            });

            builder.Add(
                new BGCodeGenClass.Method("Bind", null, b =>
                {
                    b.AppendLine("$.Bind(BGRepo.I);", InstanceVariableName, repoClass);
                }, new BGCodeGenClass.MethodArg("success", "bool"))
                {
                    isStatic = true
                });


            //fields static
            BGRepo.I.ForEachMeta(meta =>
            {
                builder.Add(new BGCodeGenClass.Property
                {
                    IsPublic = true,
                    IsStatic = true,
                    ProperyName = meta.Name,
                    Type = GetMetaClass(meta),
                    Getter = b => { b.AppendLine("return $._$;", InstanceName, meta.Name); }
                });
            });

            //fields
            BGRepo.I.ForEachMeta(meta =>
            {
                builder.Add(new BGCodeGenClass.Property
                {
                    IsPublic = true,
                    VariableName = "_" + meta.Name,
                    Type = GetMetaClass(meta)
                });
            });


            //------------ constructor
            builder.Add(new BGCodeGenClass.Constructor
            {
                Body = b => BGRepo.I.ForEachMeta(meta =>
                {
                    b.AppendLine("_$ = new $(this);", meta.Name, GetMetaClass(meta));
                })
            });

            return builder;
        }

        //================================================================================================
        //                                              Meta
        //================================================================================================

        protected BGCodeGenClass GetMetaBuilder(BGMetaEntity meta)
        {
            var className = GetMetaClass(meta);
            var builder = new BGCodeGenClass(className) { IsPartial = true, Extends = "BGDnaMeta" };

            meta.ForEachField(field =>
            {
                builder.Add(new BGCodeGenClass.Property
                {
                    IsPublic = true,
                    VariableName = GetFieldName(field),
                    Type = BGCodeGenClass.Generic("BGDnaField", GetValueType(field.ValueType))
                });
            });

            builder.Add(new BGCodeGenClass.Constructor(new BGCodeGenClass.MethodArg("dna", "BGDna"))
            {
                Extends = "base(dna, \"" + meta.Name + "\")",
                Body = b => { meta.ForEachField(field => b.AppendLine("$ = new BGDnaField<$>(this, \"$\");", GetFieldName(field), GetValueType(field.ValueType), field.Name)); }
            });

            return builder;
        }
    }
}