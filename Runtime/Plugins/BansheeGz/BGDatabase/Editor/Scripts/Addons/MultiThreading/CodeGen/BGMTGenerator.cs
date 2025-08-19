/*
<copyright file="BGMTGenerator.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;

using UnityEditor;

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMTGenerator : BGCodeGeneratorWithSettingsA
    {
        //================================================================================================
        //                                              Static
        //================================================================================================
        private static Dictionary<Type, FieldBuilderA> type2builder = new Dictionary<Type, FieldBuilderA>();

        static BGMTGenerator()
        {
            type2builder.Add(typeof(BGMTFieldRelationSingle), new FBRelationSingle());
            type2builder.Add(typeof(BGMTFieldRelationMultiple), new FBRelationMultiple());
            type2builder.Add(typeof(BGMTFieldNested), new FBNested());
        }

        //================================================================================================
        //                                              Fields
        //================================================================================================
        public override string Name => "Multi-threaded addon generator";

        public override BGCodeGenModel Settings => BGSettingsEditor.Model.CodeGenMT;

        public BGCodeGenMTModel RepoSettings => (BGCodeGenMTModel)Settings;

        public string SourceFile => BGEditorUtility.GetAbsolutePath(RepoSettings.SourceFile);

        //================================================================================================
        //                                              Protected
        //================================================================================================

        public string GetMetaClass(BGMTMeta meta)
        {
            return Settings.ClassesNamePrefix == null ? meta.Name : Settings.ClassesNamePrefix + meta.Name;
        }

        public string GetFieldName(BGMTField field)
        {
            return Settings.FieldsNamePrefix == null ? field.Name : Settings.FieldsNamePrefix + field.Name;
        }


        public override void CheckInputErrors(bool batch, bool checkCrossErrors)
        {
            BGEditorUtility.Throw(string.IsNullOrEmpty(RepoSettings.SourceFile), "Source File is not defined");
            BGEditorUtility.Throw(!Directory.Exists(Path.GetDirectoryName(SourceFile)), "Folder for source file does not exist: " + Path.GetDirectoryName(SourceFile));
            BGEditorUtility.Throw(!BGRepo.I.Addons.Has<BGAddonMT>(), "Multi-treading add-on is not turned on");

            base.CheckInputErrors(batch, checkCrossErrors);
        }

        protected override void GenerateInternal(BGCodeGeneratorIContext context)
        {
            var classes = new BGCodeGenClasses(Settings.Package, new[] { "System", "System.Collections.Generic", "System.Threading.Tasks", "Origine" , "Origine.BGDatabase"  });
            classes.AddPragmaWarning(0414);

            var mtAddon = BGRepo.I.Addons.Get<BGAddonMT>();
            var service = mtAddon.CreateService();
            var repo = service.RepoReadOnly;
            repo.ForEachMeta(meta => classes.AddClass(GetMetaBuilder(meta)));

            File.WriteAllText(SourceFile, classes.ToCSharpContent());

            if (context.paths == null) AssetDatabase.ImportAsset(RepoSettings.SourceFile);
            else context.paths.Add(RepoSettings.SourceFile);
        }


        //================================================================================================
        //                                              Meta
        //================================================================================================

        protected BGCodeGenClass GetMetaBuilder(BGMTMeta meta)
        {
            var className = GetMetaClass(meta);
            var builder = new BGCodeGenClass(className) { IsPartial = true, IsStruct = true };
            builder.Add(new BGCodeGenClass.Property()
            {
                ProperyName = "Entity",
                VariableName = "e",
                Type = "BGMTEntity",
                IsReadOnly = true,
                Getter = b => b.AppendLine("return e;")
            });

            meta.ForEachField(field =>
            {
                if (type2builder.TryGetValue(field.GetType(), out var customBuilder)) customBuilder.Build(this, field, builder);
                else new FieldBuilderA().Build(this, field, builder);
            });

            builder.Add(new BGCodeGenClass.Constructor(new BGCodeGenClass.MethodArg("e", "BGMTEntity"))
            {
                Body = b =>
                {
                    b.AppendLine("this.e  = e;");
                }
            });

            builder.Add(new BGCodeGenClass.Method("Delete", "void", b =>
                {
                    b.AppendLine("e.Delete();");
                }
            ));


            builder.Add(new BGCodeGenClass.Method("ForEachEntity", "void", b =>
                {
                    b.AppendLine("var f = filter == null ? (Predicate<BGMTEntity>) null : e => filter(new $(e));", className);
                    b.AppendLine("var c = sort == null ? (Comparison<BGMTEntity>) null : (e1, e2) => sort(new $(e1), new $(e2));", className, className);
                    b.AppendLine("repo[$].ForEachEntity(e => action(new $(e)), f, c);", meta.Index, className);
                },
                new BGCodeGenClass.MethodArg("repo", "BGMTRepo"),
                new BGCodeGenClass.MethodArg("action", BGUtil.Format("Action<$>", className)),
                new BGCodeGenClass.MethodArg("filter", BGUtil.Format("Predicate<$>", className)) { DefaultValue = "null" },
                new BGCodeGenClass.MethodArg("sort", BGUtil.Format("Comparison<$>", className)) { DefaultValue = "null" }
            )
            {
                isStatic = true
            });

            builder.Add(new BGCodeGenClass.Method("FindEntity", BGUtil.Format("$?", className), b =>
                {
                    b.AppendLine("var f = (Predicate<BGMTEntity>) (e => filter(new $(e)));", className);
                    b.AppendLine("var result = repo[$].FindEntity(f);", meta.Index);
                    b.AppendLine("return result == null ? ($?) null : new $(result.Value);", className, className);
                },
                new BGCodeGenClass.MethodArg("repo", "BGMTRepo"),
                new BGCodeGenClass.MethodArg("filter", BGUtil.Format("Predicate<$>", className))
            )
            {
                isStatic = true
            });

            builder.Add(new BGCodeGenClass.Method("FindEntities", BGUtil.Format("List<$>", className), b =>
                {
                    b.AppendLine("var f = filter == null ? (Predicate<BGMTEntity>) null : e => filter(new $(e));", className);
                    b.AppendLine("var c = sort == null ? (Comparison<BGMTEntity>) null : (e1, e2) => sort(new $(e1), new $(e2));", className, className);
                    b.AppendLine("if (result == null) result = new List<$>();", className);
                    b.AppendLine("else result.Clear();");
                    b.AppendLine("var list = repo[$].FindEntities(f, null, c);", meta.Index);
                    b.AppendLine("for (var i = 0; i < list.Count; i++) result.Add(new $(list[i]));", className);
                    b.AppendLine("return result;");
                },
                new BGCodeGenClass.MethodArg("repo", "BGMTRepo"),
                new BGCodeGenClass.MethodArg("filter", BGUtil.Format("Predicate<$>", className)),
                new BGCodeGenClass.MethodArg("result", BGUtil.Format("List<$>", className)) { DefaultValue = "null" },
                new BGCodeGenClass.MethodArg("sort", BGUtil.Format("Comparison<$>", className)) { DefaultValue = "null" }
            )
            {
                isStatic = true
            });

            builder.Add(new BGCodeGenClass.Method("NewEntities", "int", b =>
                {
                    b.AppendLine("return repo[$].NewEntities(numberOfEntities);", meta.Index);
                },
                new BGCodeGenClass.MethodArg("repo", "BGMTRepo"),
                new BGCodeGenClass.MethodArg("numberOfEntities", "int") { DefaultValue = "1" }
            )
            {
                isStatic = true
            });


            builder.Add(new BGCodeGenClass.Method("GetEntity", BGUtil.Format("$?", className), b =>
                {
                    b.AppendLine("var result = repo[$][entityIndex];", meta.Index);
                    b.AppendLine("return result == null ? ($?) null : new $(result.Value);", className, className);
                },
                new BGCodeGenClass.MethodArg("repo", "BGMTRepo"),
                new BGCodeGenClass.MethodArg("entityIndex", "int")
            )
            {
                isStatic = true
            });

            builder.Add(new BGCodeGenClass.Method("GetEntity", BGUtil.Format("$?", className), b =>
                {
                    b.AppendLine("var result = repo[$][entityId];", meta.Index);
                    b.AppendLine("return result == null ? ($?) null : new $(result.Value);", className, className);
                },
                new BGCodeGenClass.MethodArg("repo", "BGMTRepo"),
                new BGCodeGenClass.MethodArg("entityId", "BGId")
            )
            {
                isStatic = true
            });


            return builder;
        }

        private class FieldBuilderA
        {
            public virtual void Build(BGMTGenerator generator, BGMTField field, BGCodeGenClass builder)
            {
                var valueType = GetValueType(field.ValueType);
                builder.Add(new BGCodeGenClass.Property
                {
                    IsPublic = true,
                    ProperyName = generator.GetFieldName(field),
                    Type = valueType,
                    Getter = b =>
                    {
                        b.AppendLine("return e.Get<$>($);", valueType, field.Index);
                    },
                    Setter = b =>
                    {
                        b.AppendLine("e.Set<$>($, value);", valueType, field.Index);
                    }
                });
            }
        }

        private class FBRelationSingle : FieldBuilderA
        {
            public override void Build(BGMTGenerator generator, BGMTField field, BGCodeGenClass builder)
            {
                var relationField = (BGMTFieldRelationSingle)field;
                var relatedMeta = relationField.Meta.Repo[relationField.RelatedMetaId];
                if (relatedMeta == null) Debug.Log("Field " + field.Meta.Name + "." + field.Name + " is skipped, cause related meta is not included into multi-threading environment.");
                else
                {
                    var relatedMetaClass = generator.GetMetaClass(relatedMeta);
                    builder.Add(new BGCodeGenClass.Property
                    {
                        IsPublic = true,
                        ProperyName = generator.GetFieldName(field),
                        Type = BGUtil.Format("$?", relatedMetaClass),
                        Getter = b =>
                        {
                            b.AppendLine("var result = e.Get<BGMTEntity?>($);", field.Index);
                            b.AppendLine("return result == null ? ($?) null : new $(result.Value);", relatedMetaClass, relatedMetaClass);
                        },
                        Setter = b =>
                        {
                            b.AppendLine("e.Set($, value == null ? (BGMTEntity?) null : value.Value.Entity);", field.Index);
                        }
                    });
                }
            }
        }

        private class FBRelationMultiple : FieldBuilderA
        {
            public override void Build(BGMTGenerator generator, BGMTField field, BGCodeGenClass builder)
            {
                var relationField = (BGMTFieldRelationMultiple)field;
                var relatedMeta = relationField.Meta.Repo[relationField.RelatedMetaId];
                if (relatedMeta == null) Debug.Log("Field " + field.Meta.Name + "." + field.Name + " is skipped, cause related meta is not included into multi-threading environment.");
                else
                {
                    var relatedMetaClass = generator.GetMetaClass(relatedMeta);
                    builder.Add(new BGCodeGenClass.Property
                    {
                        IsPublic = true,
                        ProperyName = generator.GetFieldName(field),
                        Type = BGUtil.Format("List<$>", relatedMetaClass),
                        Getter = b =>
                        {
                            b.AppendLine("var list = e.Get<List<BGMTEntity>>($);", field.Index);
                            b.AppendLine("if (list == null || list.Count == 0) return null;");
                            b.AppendLine("var result = new List<$>(list.Count);", relatedMetaClass);
                            b.AppendLine("for (var i = 0; i < list.Count; i++) result.Add(new $(list[i]));", relatedMetaClass);
                            b.AppendLine("return result;");
                        },
                        Setter = b =>
                        {
                            b.AppendLine("if (value == null || value.Count == 0) e.Set<List<BGMTEntity>>($, null);", field.Index);
                            b.AppendLine("else");
                            using (b.Braces)
                            {
                                b.AppendLine("var result = new List<BGMTEntity>(value.Count);");
                                b.AppendLine("for (var i = 0; i < value.Count; i++) result.Add(value[i].Entity);");
                                b.AppendLine("e.Set($, result);", field.Index);
                            }
                        }
                    });
                }
            }
        }

        private class FBNested : FieldBuilderA
        {
            public override void Build(BGMTGenerator generator, BGMTField field, BGCodeGenClass builder)
            {
                var relationField = (BGMTFieldNested)field;
                var relatedMeta = relationField.Meta.Repo[relationField.RelatedMetaId];
                if (relatedMeta == null) Debug.Log("Field " + field.Meta.Name + "." + field.Name + " is skipped, cause related meta is not included into multi-threading environment.");
                else
                {
                    var relatedMetaClass = generator.GetMetaClass(relatedMeta);
                    builder.Add(new BGCodeGenClass.Property
                    {
                        IsPublic = true,
                        ProperyName = generator.GetFieldName(field),
                        Type = BGUtil.Format("List<$>", relatedMetaClass),
                        Getter = b =>
                        {
                            b.AppendLine("var list = e.Get<List<BGMTEntity>>($);", field.Index);
                            b.AppendLine("if (list == null || list.Count == 0) return null;");
                            b.AppendLine("var result = new List<$>(list.Count);", relatedMetaClass);
                            b.AppendLine("for (var i = 0; i < list.Count; i++) result.Add(new $(list[i]));", relatedMetaClass);
                            b.AppendLine("return result;");
                        }
                    });
                }
            }
        }
    }
}